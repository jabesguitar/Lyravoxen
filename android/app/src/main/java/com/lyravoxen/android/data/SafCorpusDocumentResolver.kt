package com.lyravoxen.android.data

import android.content.ContentResolver
import android.net.Uri
import android.provider.DocumentsContract

/**
 * Resolves only descendants of a user-selected SAF tree. Each path segment is looked up as one
 * child document, never concatenated into a provider filesystem path.
 */
class SafCorpusDocumentResolver(
    private val contentResolver: ContentResolver,
    private val treeUri: Uri
) : CorpusDocumentResolver {

    override val isLocalOnly: Boolean
        get() = treeUri.scheme == "content" &&
            treeUri.authority == "com.android.externalstorage.documents"

    override fun resolve(relativePath: String): CorpusDocument? {
        if (!isLocalOnly || !isSafeRelativePath(relativePath)) return null
        return try {
            var parentId = DocumentsContract.getTreeDocumentId(treeUri)
            var parentUri = DocumentsContract.buildDocumentUriUsingTree(treeUri, parentId)
            val segments = relativePath.split('/')

            segments.forEachIndexed { index, segment ->
                val childrenUri = DocumentsContract.buildChildDocumentsUriUsingTree(treeUri, parentId)
                var match: Pair<String, String>? = null
                contentResolver.query(
                    childrenUri,
                    arrayOf(
                        DocumentsContract.Document.COLUMN_DOCUMENT_ID,
                        DocumentsContract.Document.COLUMN_DISPLAY_NAME,
                        DocumentsContract.Document.COLUMN_MIME_TYPE
                    ),
                    null,
                    null,
                    null
                )?.use { cursor ->
                    while (cursor.moveToNext()) {
                        val name = cursor.getString(
                            cursor.getColumnIndexOrThrow(DocumentsContract.Document.COLUMN_DISPLAY_NAME)
                        )
                        if (name == segment) {
                            val documentId = cursor.getString(
                                cursor.getColumnIndexOrThrow(DocumentsContract.Document.COLUMN_DOCUMENT_ID)
                            )
                            val mimeType = cursor.getString(
                                cursor.getColumnIndexOrThrow(DocumentsContract.Document.COLUMN_MIME_TYPE)
                            ) ?: ""
                            if (match != null) return null
                            match = documentId to mimeType
                        }
                    }
                } ?: return null

                val resolved = match ?: return null
                val childUri = DocumentsContract.buildDocumentUriUsingTree(treeUri, resolved.first)
                if (!DocumentsContract.isChildDocument(contentResolver, parentUri, childUri)) return null

                val isDirectory = resolved.second == DocumentsContract.Document.MIME_TYPE_DIR
                val isLast = index == segments.lastIndex
                if (isLast && isDirectory) return null
                if (!isLast && !isDirectory) return null

                parentId = resolved.first
                parentUri = childUri
            }

            val finalUri = DocumentsContract.buildDocumentUriUsingTree(treeUri, parentId)
            CorpusDocument(
                identity = finalUri.toString(),
                displayName = segments.last(),
                isDirectory = false
            )
        } catch (_: SecurityException) {
            null
        } catch (_: IllegalArgumentException) {
            null
        } catch (_: UnsupportedOperationException) {
            null
        }
    }

    override fun openInputStream(document: CorpusDocument): java.io.InputStream? =
        contentResolver.openInputStream(Uri.parse(document.identity))

    private fun isSafeRelativePath(path: String): Boolean {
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
