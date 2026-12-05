package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Test

class DesktopWindowingCapabilityPolicyTest {
    @Test fun reportsApiAndOemWindowingBoundariesWithoutInventingFreeform() {
        assertEquals("Janela: Android sem multi-janela pública",
            DesktopWindowingCapabilityPolicy.summary(23, false, false, false, false, true, false))
        assertEquals("Janela: multi-janela ativa (controle do Android)",
            DesktopWindowingCapabilityPolicy.summary(35, true, true, true, false, true, true))
        assertEquals("Tela externa: Activity em tela própria; janela livre depende do OEM",
            DesktopWindowingCapabilityPolicy.summary(35, true, true, false, false, true, false))
        assertEquals("Tela externa: Activity não redimensionável; sem janela livre garantida",
            DesktopWindowingCapabilityPolicy.summary(35, true, true, false, false, false, false))
    }

    @Test fun pipAndNonExternalStatusAreReportedSeparately() {
        assertEquals("Janela: Picture-in-Picture ativo (controle do Android)",
            DesktopWindowingCapabilityPolicy.summary(35, false, true, false, true, true, true))
        assertEquals("Janela: gerenciamento de tamanho e foco pertence ao Android",
            DesktopWindowingCapabilityPolicy.summary(35, false, true, false, false, true, false))
    }
}
