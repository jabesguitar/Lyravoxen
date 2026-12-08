package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test
import java.io.File
import kotlinx.coroutines.CoroutineStart
import kotlinx.coroutines.async
import kotlinx.coroutines.cancelAndJoin
import kotlinx.coroutines.runBlocking
import java.nio.file.Files

class EngineRuntimeSafetyTest {
    private fun tempRoot(): File = Files.createTempDirectory("lyravoxen-engine-runtime").toFile()

    private fun writeRuntime(directory: File, marker: String) {
        assertTrue(directory.mkdirs() || directory.isDirectory)
        File(directory, "runtime.marker").writeText(marker)
    }

    private val markerValidator = EngineRuntimeValidator { directory ->
        File(directory, "runtime.marker").takeIf { it.isFile }?.readText() == "valid"
    }

    @Test
    fun leaseBlocksPromotionAndDoubleCloseIsSafe() = runBlocking {
        val root = tempRoot()
        try {
            writeRuntime(File(root, "staging"), "valid")
            writeRuntime(File(root, "active"), "valid")
            val registry = EngineRuntimeLeaseRegistry()
            val promotion = AtomicEngineRuntimePromotion(root, registry)
            val lease = registry.acquire("whisper-cpu")
            assertEquals(1, registry.activeLeaseCount("whisper-cpu"))

            val blocked = promotion.promote("whisper-cpu", "staging", "active", "backup", markerValidator)
            assertEquals(RuntimePromotionStatus.BLOCKED_BY_ACTIVE_LEASE, blocked.status)
            assertEquals("valid", File(root, "active/runtime.marker").readText())
            assertFalse(File(root, "backup").exists())

            lease.close()
            lease.close()
            assertEquals(0, registry.activeLeaseCount("whisper-cpu"))
            val promoted = promotion.promote("whisper-cpu", "staging", "active", "backup", markerValidator)
            assertTrue(promoted.isSuccess)
            assertEquals("valid", File(root, "active/runtime.marker").readText())
            assertEquals("valid", File(root, "backup/runtime.marker").readText())
        } finally {
            root.deleteRecursively()
        }
    }


    @Test
    fun cancellationWhileWaitingDoesNotReleaseAnotherOperationsLease() = runBlocking {
        val registry = EngineRuntimeLeaseRegistry()
        val active = registry.acquire("runtime")
        val waiting = async(start = CoroutineStart.UNDISPATCHED) {
            registry.acquire("runtime")
        }

        waiting.cancelAndJoin()
        assertEquals(1, registry.activeLeaseCount("runtime"))
        assertTrue(registry.isLeased("runtime"))

        active.close()
        assertEquals(0, registry.activeLeaseCount("runtime"))
        val mutation = registry.tryAcquireForMutation("runtime")
        assertNotNull(mutation)
        mutation!!.close()
        assertEquals(0, registry.activeLeaseCount("runtime"))
    }

    @Test
    fun refusesToOverwriteExistingBackupAndPreservesAllDirectories() {
        val root = tempRoot()
        try {
            writeRuntime(File(root, "staging"), "valid")
            writeRuntime(File(root, "active"), "old")
            writeRuntime(File(root, "backup"), "incomplete")
            val result = AtomicEngineRuntimePromotion(root, EngineRuntimeLeaseRegistry())
                .promote("engine", "staging", "active", "backup", markerValidator)

            assertEquals(RuntimePromotionStatus.BACKUP_ALREADY_EXISTS, result.status)
            assertEquals("old", File(root, "active/runtime.marker").readText())
            assertEquals("incomplete", File(root, "backup/runtime.marker").readText())
            assertEquals("valid", File(root, "staging/runtime.marker").readText())
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun rejectsTraversalAndSymlinkedPaths() {
        val root = tempRoot()
        val outside = tempRoot()
        try {
            assertNull(EngineRuntimePathGuard.resolve(root, "../outside", false))
            assertNull(EngineRuntimePathGuard.resolve(root, "/outside", false))
            assertFalse(EngineRuntimePathGuard.isSafeRelativePath("a/../b"))
            assertFalse(EngineRuntimePathGuard.isSafeRelativePath("C:/outside"))
            val link = File(root, "linked")
            Files.createSymbolicLink(link.toPath(), outside.toPath())
            assertNull(EngineRuntimePathGuard.resolve(root, "linked/child", false))
        } finally {
            root.deleteRecursively()
            outside.deleteRecursively()
        }
    }

    @Test
    fun recoveryQuarantinesInvalidActiveAndRestoresValidBackup() {
        val root = tempRoot()
        try {
            writeRuntime(File(root, "active"), "broken")
            writeRuntime(File(root, "backup"), "valid")
            val result = AtomicEngineRuntimePromotion(root, EngineRuntimeLeaseRegistry())
                .recover("engine", "active", "backup", markerValidator)

            assertEquals(RuntimeRecoveryStatus.BACKUP_RESTORED, result.status)
            assertEquals("valid", File(root, "active/runtime.marker").readText())
            assertNotNull(result.preservedInvalidDirectory)
            assertTrue(File(result.preservedInvalidDirectory!!, "runtime.marker").exists())
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun keepsExistingBackupWhenActiveRuntimeIsAlreadyValid() {
        val root = tempRoot()
        try {
            writeRuntime(File(root, "active"), "valid")
            writeRuntime(File(root, "backup"), "incomplete")
            val result = AtomicEngineRuntimePromotion(root, EngineRuntimeLeaseRegistry())
                .recover("engine", "active", "backup", markerValidator)

            assertEquals(RuntimeRecoveryStatus.ACTIVE_RUNTIME_VALID, result.status)
            assertEquals("incomplete", File(root, "backup/runtime.marker").readText())
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun neverDeletesInvalidActiveOrIncompleteBackupWhenNeitherIsValid() {
        val root = tempRoot()
        try {
            writeRuntime(File(root, "active"), "broken")
            writeRuntime(File(root, "backup"), "incomplete")
            val result = AtomicEngineRuntimePromotion(root, EngineRuntimeLeaseRegistry())
                .recover("engine", "active", "backup", markerValidator)

            assertEquals(RuntimeRecoveryStatus.NO_VALID_RUNTIME, result.status)
            assertEquals("broken", File(root, "active/runtime.marker").readText())
            assertEquals("incomplete", File(root, "backup/runtime.marker").readText())
        } finally {
            root.deleteRecursively()
        }
    }


    @Test
    fun failedPromotionWithoutPreviousRuntimeDoesNotClaimRollback() {
        val root = tempRoot()
        try {
            writeRuntime(File(root, "staging"), "valid")
            val movingValidator = EngineRuntimeValidator { directory ->
                directory.renameTo(File(root, "staging-moved"))
            }
            val result = AtomicEngineRuntimePromotion(root, EngineRuntimeLeaseRegistry())
                .promote("engine", "staging", "active", "backup", movingValidator)

            assertEquals(RuntimePromotionStatus.STAGING_MOVE_FAILED_NO_PREVIOUS_RUNTIME, result.status)
            assertFalse(File(root, "active").exists())
            assertTrue(File(root, "staging-moved").isDirectory)
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun invalidPromotedRuntimeWithoutPreviousRuntimeIsQuarantined() {
        val root = tempRoot()
        try {
            writeRuntime(File(root, "staging"), "valid")
            var validationCount = 0
            val validator = EngineRuntimeValidator {
                validationCount++
                validationCount == 1
            }
            val result = AtomicEngineRuntimePromotion(root, EngineRuntimeLeaseRegistry())
                .promote("engine", "staging", "active", "backup", validator)

            assertEquals(RuntimePromotionStatus.PROMOTED_RUNTIME_INVALID_NO_PREVIOUS_RUNTIME, result.status)
            assertFalse(File(root, "active").exists())
            assertTrue(root.listFiles().orEmpty().any { it.name.startsWith("active.invalid-") })
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun rejectsInvalidStagingWithoutTouchingActiveRuntime() {
        val root = tempRoot()
        try {
            writeRuntime(File(root, "staging"), "broken")
            writeRuntime(File(root, "active"), "valid")
            val result = AtomicEngineRuntimePromotion(root, EngineRuntimeLeaseRegistry())
                .promote("engine", "staging", "active", "backup", markerValidator)

            assertEquals(RuntimePromotionStatus.INVALID_STAGING_RUNTIME, result.status)
            assertEquals("valid", File(root, "active/runtime.marker").readText())
            assertFalse(File(root, "backup").exists())
        } finally {
            root.deleteRecursively()
        }
    }
}
