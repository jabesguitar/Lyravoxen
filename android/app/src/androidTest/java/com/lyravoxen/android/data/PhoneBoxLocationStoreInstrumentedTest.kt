package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import org.junit.Assert.assertEquals
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class PhoneBoxLocationStoreInstrumentedTest {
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
