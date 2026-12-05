package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import org.junit.Assert.assertEquals
import org.junit.Test

class DesktopInputModeStoreInstrumentedTest {
    @Test fun selectedModePersistsAcrossStoreInstances() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        context.getSharedPreferences("desktop_input_mode", Context.MODE_PRIVATE).edit().clear().commit()
        DesktopInputModeStore(context).write(DesktopInputMode.MIXED)
        assertEquals(DesktopInputMode.MIXED, DesktopInputModeStore(context).read())
        DesktopInputModeStore(context).write(DesktopInputMode.AUTO)
        assertEquals(DesktopInputMode.AUTO, DesktopInputModeStore(context).read())
        context.getSharedPreferences("desktop_input_mode", Context.MODE_PRIVATE).edit().clear().commit()
    }
}
