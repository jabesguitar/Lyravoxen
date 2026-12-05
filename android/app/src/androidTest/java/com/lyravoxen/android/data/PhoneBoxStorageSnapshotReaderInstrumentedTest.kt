package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class PhoneBoxStorageSnapshotReaderInstrumentedTest {
    @Test
    fun readsInternalVolumeWithoutRequestingBroadStoragePermission() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val snapshot = PhoneBoxStorageSnapshotReader(context).read()
        assertTrue(snapshot.totalBytes > 0L)
        assertTrue(snapshot.availableBytes >= 0L)
        assertTrue(snapshot.availableBytes <= snapshot.totalBytes)
        assertTrue(snapshot.recommendation.recommendedQuotaBytes >= 0L)
        assertTrue(snapshot.recommendation.recommendedQuotaBytes <= snapshot.recommendation.maximumSafeQuotaBytes)
    }
}
