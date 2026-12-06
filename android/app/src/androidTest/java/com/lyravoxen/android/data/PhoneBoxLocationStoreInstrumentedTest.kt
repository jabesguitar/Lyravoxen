package com.lyravoxen.android.data

import android.content.Context
import android.net.Uri
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import org.junit.Assert.assertEquals
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class PhoneBoxLocationStoreInstrumentedTest {
    @Test
    fun rejectsDocumentUriWithoutPersistingItAsTree() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val store = PhoneBoxLocationStore(context)
        store.clear()

        val result = store.persistTree(
            Uri.parse("content://com.android.externalstorage.documents/document/primary%3ADownload")
        )

        assertEquals(PhoneBoxLocationStatus.PERMISSION_REVOKED, result.status)
        assertEquals(false, result.canRead)
        assertEquals(false, result.canWrite)
        assertEquals(PhoneBoxLocationStatus.INTERNAL_ONLY, store.current().status)
        assertEquals(null, store.selectedTreeUri())
    }

    @Test
    fun startsInInternalOnlyModeAndCanClearStoredProviderReference() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val store = PhoneBoxLocationStore(context)
        store.clear()
        assertEquals(PhoneBoxLocationStatus.INTERNAL_ONLY, store.current().status)
        assertEquals(null, store.selectedTreeUri())
        assertEquals(null, store.selectedTreeUriString())
    }
}
