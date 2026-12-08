package com.lyravoxen.android.data

import java.io.File

fun interface EngineRuntimeValidator {
    fun isValid(runtimeDirectory: File): Boolean
}

enum class RuntimePromotionStatus {
    PROMOTED,
    BLOCKED_BY_ACTIVE_LEASE,
    INVALID_PATH,
    INVALID_STAGING_RUNTIME,
    BACKUP_ALREADY_EXISTS,
    BACKUP_MOVE_FAILED,
    STAGING_MOVE_FAILED_NO_PREVIOUS_RUNTIME,
    STAGING_MOVE_FAILED_RESTORED,
    STAGING_MOVE_FAILED_BACKUP_PRESERVED,
    PROMOTED_RUNTIME_INVALID_NO_PREVIOUS_RUNTIME,
    PROMOTED_RUNTIME_INVALID_RESTORED,
    PROMOTED_RUNTIME_INVALID_BACKUP_PRESERVED,
    QUARANTINE_FAILED
}

data class RuntimePromotionResult(
    val status: RuntimePromotionStatus,
    val activeDirectory: String,
    val backupDirectory: String,
    val detail: String
) {
    val isSuccess: Boolean get() = status == RuntimePromotionStatus.PROMOTED
}

enum class RuntimeRecoveryStatus {
    ACTIVE_RUNTIME_VALID,
    BACKUP_RESTORED,
    BLOCKED_BY_ACTIVE_LEASE,
    INVALID_PATH,
    NO_VALID_RUNTIME,
    QUARANTINE_FAILED,
    BACKUP_RESTORE_FAILED
}

data class RuntimeRecoveryResult(
    val status: RuntimeRecoveryStatus,
    val activeDirectory: String,
    val backupDirectory: String,
    val preservedInvalidDirectory: String? = null
)

/**
 * Same-filesystem directory promotion with rollback preservation.
 * Existing backups are never overwritten or deleted; incomplete backups remain available for
 * diagnosis/recovery rather than being silently discarded.
 */
class AtomicEngineRuntimePromotion(
    private val root: File,
    private val leaseRegistry: EngineRuntimeLeaseRegistry
) {
    fun promote(
        runtimeId: String,
        stagingRelativePath: String,
        activeRelativePath: String,
        backupRelativePath: String,
        validator: EngineRuntimeValidator
    ): RuntimePromotionResult {
        val staging = EngineRuntimePathGuard.resolve(root, stagingRelativePath, true, true)
        val active = EngineRuntimePathGuard.resolve(root, activeRelativePath, false, true)
        val backup = EngineRuntimePathGuard.resolve(root, backupRelativePath, false, true)
        if (staging == null || active == null || backup == null ||
            staging == active || staging == backup || active == backup ||
            staging.parentFile?.isDirectory != true ||
            active.parentFile?.isDirectory != true ||
            backup.parentFile?.isDirectory != true
        ) return promotionFailure(RuntimePromotionStatus.INVALID_PATH, activeRelativePath, backupRelativePath,
            "Runtime paths must be distinct, confined directories with existing parent directories.")

        if (!validator.isValid(staging)) {
            return promotionFailure(RuntimePromotionStatus.INVALID_STAGING_RUNTIME, activeRelativePath,
                backupRelativePath, "Staging runtime failed validation; active runtime was not touched.")
        }

        val result = leaseRegistry.withExclusiveMutation(runtimeId) {
            if (backup.exists()) {
                return@withExclusiveMutation promotionFailure(
                    RuntimePromotionStatus.BACKUP_ALREADY_EXISTS, activeRelativePath, backupRelativePath,
                    "Existing backup was preserved; promotion will not overwrite it."
                )
            }

            val hadActiveRuntime = active.exists()
            if (hadActiveRuntime && !active.renameTo(backup)) {
                return@withExclusiveMutation promotionFailure(
                    RuntimePromotionStatus.BACKUP_MOVE_FAILED, activeRelativePath, backupRelativePath,
                    "Could not move active runtime to backup; no files were deleted."
                )
            }

            if (!staging.renameTo(active)) {
                if (!hadActiveRuntime) {
                    return@withExclusiveMutation promotionFailure(
                        RuntimePromotionStatus.STAGING_MOVE_FAILED_NO_PREVIOUS_RUNTIME, activeRelativePath,
                        backupRelativePath, "Staging promotion failed; no previous active runtime existed and no directory was deleted."
                    )
                }
                if (backup.renameTo(active)) {
                    return@withExclusiveMutation promotionFailure(
                        RuntimePromotionStatus.STAGING_MOVE_FAILED_RESTORED, activeRelativePath,
                        backupRelativePath, "Staging promotion failed; previous runtime was restored."
                    )
                }
                return@withExclusiveMutation promotionFailure(
                    RuntimePromotionStatus.STAGING_MOVE_FAILED_BACKUP_PRESERVED, activeRelativePath,
                    backupRelativePath, "Staging promotion failed and rollback rename failed; backup remains preserved."
                )
            }

            if (!validator.isValid(active)) {
                val quarantine = uniqueQuarantine(active)
                if (!active.renameTo(quarantine)) {
                    return@withExclusiveMutation promotionFailure(
                        RuntimePromotionStatus.QUARANTINE_FAILED, activeRelativePath, backupRelativePath,
                        "Promoted runtime failed validation; it remains in place and backup is preserved."
                    )
                }
                if (!hadActiveRuntime) {
                    return@withExclusiveMutation promotionFailure(
                        RuntimePromotionStatus.PROMOTED_RUNTIME_INVALID_NO_PREVIOUS_RUNTIME, activeRelativePath,
                        backupRelativePath, "Promoted runtime failed validation; invalid directory was quarantined and no previous runtime existed."
                    )
                }
                if (backup.renameTo(active)) {
                    return@withExclusiveMutation promotionFailure(
                        RuntimePromotionStatus.PROMOTED_RUNTIME_INVALID_RESTORED, activeRelativePath,
                        backupRelativePath, "Promoted runtime failed validation; invalid directory was quarantined and previous runtime restored."
                    )
                }
                return@withExclusiveMutation promotionFailure(
                    RuntimePromotionStatus.PROMOTED_RUNTIME_INVALID_BACKUP_PRESERVED, activeRelativePath,
                    backupRelativePath, "Promoted runtime failed validation; invalid directory and rollback backup were both preserved."
                )
            }

            RuntimePromotionResult(
                RuntimePromotionStatus.PROMOTED,
                active.absolutePath,
                if (hadActiveRuntime) backup.absolutePath else "",
                "Runtime promoted successfully. Previous backup, if present, was retained."
            )
        }

        return result ?: promotionFailure(
            RuntimePromotionStatus.BLOCKED_BY_ACTIVE_LEASE, activeRelativePath, backupRelativePath,
            "Runtime is in use; promotion was blocked without changing directories."
        )
    }

    fun recover(
        runtimeId: String,
        activeRelativePath: String,
        backupRelativePath: String,
        validator: EngineRuntimeValidator
    ): RuntimeRecoveryResult {
        val active = EngineRuntimePathGuard.resolve(root, activeRelativePath, false, true)
        val backup = EngineRuntimePathGuard.resolve(root, backupRelativePath, false, true)
        if (active == null || backup == null || active == backup ||
            active.parentFile?.isDirectory != true || backup.parentFile?.isDirectory != true
        ) return RuntimeRecoveryResult(
            RuntimeRecoveryStatus.INVALID_PATH, activeRelativePath, backupRelativePath
        )

        val result = leaseRegistry.withExclusiveMutation(runtimeId) {
            if (active.exists() && validator.isValid(active)) {
                return@withExclusiveMutation RuntimeRecoveryResult(
                    RuntimeRecoveryStatus.ACTIVE_RUNTIME_VALID, active.absolutePath,
                    if (backup.exists()) backup.absolutePath else ""
                )
            }
            if (!backup.exists() || !validator.isValid(backup)) {
                return@withExclusiveMutation RuntimeRecoveryResult(
                    RuntimeRecoveryStatus.NO_VALID_RUNTIME, active.absolutePath,
                    if (backup.exists()) backup.absolutePath else ""
                )
            }

            var quarantinedPath: String? = null
            if (active.exists()) {
                val quarantine = uniqueQuarantine(active)
                if (!active.renameTo(quarantine)) {
                    return@withExclusiveMutation RuntimeRecoveryResult(
                        RuntimeRecoveryStatus.QUARANTINE_FAILED, active.absolutePath, backup.absolutePath
                    )
                }
                quarantinedPath = quarantine.absolutePath
            }

            if (!backup.renameTo(active)) {
                if (quarantinedPath != null) File(quarantinedPath).renameTo(active)
                return@withExclusiveMutation RuntimeRecoveryResult(
                    RuntimeRecoveryStatus.BACKUP_RESTORE_FAILED, active.absolutePath, backup.absolutePath,
                    quarantinedPath
                )
            }

            RuntimeRecoveryResult(
                if (validator.isValid(active)) RuntimeRecoveryStatus.BACKUP_RESTORED
                else RuntimeRecoveryStatus.BACKUP_RESTORE_FAILED,
                active.absolutePath,
                backup.absolutePath,
                quarantinedPath
            )
        }

        return result ?: RuntimeRecoveryResult(
            RuntimeRecoveryStatus.BLOCKED_BY_ACTIVE_LEASE, active.absolutePath, backup.absolutePath
        )
    }

    private fun uniqueQuarantine(active: File): File =
        File(active.parentFile, "${active.name}.invalid-${System.currentTimeMillis()}-${System.nanoTime()}")

    private fun promotionFailure(
        status: RuntimePromotionStatus,
        active: String,
        backup: String,
        detail: String
    ) = RuntimePromotionResult(status, active, backup, detail)
}
