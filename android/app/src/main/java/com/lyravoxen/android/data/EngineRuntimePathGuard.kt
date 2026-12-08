package com.lyravoxen.android.data

import java.io.File

/**
 * Resolves a relative path strictly beneath the app-private runtime root.
 * Canonical/absolute equality rejects symlinked root or any symlink in the candidate path.
 */
object EngineRuntimePathGuard {
    fun resolve(
        root: File,
        relativePath: String,
        mustExist: Boolean = true,
        mustBeDirectory: Boolean? = null
    ): File? {
        if (!isSafeRelativePath(relativePath)) return null
        return try {
            if (!root.exists() || !root.isDirectory) return null
            val absoluteRoot = root.absoluteFile
            val canonicalRoot = root.canonicalFile
            if (absoluteRoot.path != canonicalRoot.path) return null

            val candidateAbsolute = File(canonicalRoot, relativePath).absoluteFile
            val candidateCanonical = candidateAbsolute.canonicalFile
            if (candidateAbsolute.path != candidateCanonical.path) return null

            val rootPrefix = canonicalRoot.path.trimEnd(File.separatorChar) + File.separator
            if (!candidateCanonical.path.startsWith(rootPrefix)) return null
            if (mustExist && !candidateCanonical.exists()) return null
            if (candidateCanonical.exists() && mustBeDirectory != null &&
                candidateCanonical.isDirectory != mustBeDirectory
            ) return null
            candidateCanonical
        } catch (_: Exception) {
            null
        }
    }

    fun isSafeRelativePath(path: String): Boolean {
        if (path.isBlank() || path.startsWith('/') || path.startsWith('\\') ||
            path.contains('\\') || path.contains('\u0000') ||
            Regex("^[A-Za-z]:").containsMatchIn(path)
        ) return false
        val segments = path.split('/')
        return segments.isNotEmpty() && segments.all { segment ->
            segment.isNotBlank() && segment != "." && segment != ".." &&
                !segment.contains(':') && !segment.contains('\u0000')
        }
    }
}
