package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopShellPolicyTest {
    @Test fun exposesEveryExistingWorkspaceExactlyOnce() {
        val names = DesktopShellPolicy.sections.map { it.section }
        assertEquals(
            listOf("Ao vivo", "Letras", "Próxima", "Bíblia", "Pedidos", "Biblioteca Offline", "Ajuda"),
            names
        )
        assertEquals(names.size, names.toSet().size)
        assertTrue(DesktopShellPolicy.sections.all { it.symbol.isNotBlank() && it.label.isNotBlank() })
    }

    @Test fun resolvesOnlyKnownLyravoxenSections() {
        assertEquals("Letras", DesktopShellPolicy.resolve("Letras")?.section)
        assertEquals("Biblioteca Offline", DesktopShellPolicy.resolve("Biblioteca Offline")?.section)
        assertNull(DesktopShellPolicy.resolve("com.thirdparty.app"))
    }

    @Test fun filtersByWorkspaceNameOrShortLabelAndKeepsFullListForBlankQuery() {
        assertEquals(7, DesktopShellPolicy.filter(" ").size)
        assertEquals(listOf("Bíblia"), DesktopShellPolicy.filter("bíblia").map { it.section })
        assertEquals(listOf("Próxima"), DesktopShellPolicy.filter("Músicas").map { it.section })
        assertFalse(DesktopShellPolicy.filter("not-a-workspace").isNotEmpty())
    }
}
