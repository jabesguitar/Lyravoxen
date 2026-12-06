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

    @Test fun initialStateAcceptsOnlyAllowListedPreferredWorkspace() {
        assertEquals("Letras", DesktopTaskbarPolicy.initialState("Letras").activeSection)
        assertEquals("Ao vivo", DesktopTaskbarPolicy.initialState("third.party.app").activeSection)
    }

    @Test fun selectsKnownWorkspaceAndClosesOpenContextMenu() {
        val initial = DesktopTaskbarPolicy.initialState()
        val withMenu = DesktopTaskbarPolicy.openContextMenu(initial, "Ao vivo")!!
        val selected = DesktopTaskbarPolicy.select(withMenu, "Letras")!!
        assertEquals("Letras", selected.activeSection)
        assertEquals("Letras", selected.focusedSection)
        assertNull(selected.openMenuSection)
    }

    @Test fun rejectsUnknownWorkspaceAndSelectionWhenCollapsed() {
        val initial = DesktopTaskbarPolicy.initialState()
        assertNull(DesktopTaskbarPolicy.select(initial, "com.example.external"))
        assertNull(DesktopTaskbarPolicy.openContextMenu(initial, "third.party.app"))
        assertNull(DesktopTaskbarPolicy.select(DesktopTaskbarPolicy.setExpanded(initial, false), "Letras"))
    }

    @Test fun focusAndContextMenuAreBoundToAllowedActiveTaskbarItems() {
        val initial = DesktopTaskbarPolicy.initialState()
        assertNull(DesktopTaskbarPolicy.focus(initial, "com.thirdparty.app"))
        assertEquals("Bíblia", DesktopTaskbarPolicy.focus(initial, "Bíblia")?.focusedSection)
        assertEquals("Pedidos", DesktopTaskbarPolicy.openContextMenu(initial, "Pedidos")?.openMenuSection)
    }

    @Test fun collapseClosesMenusAndClearsFocusThenExpandPreservesActiveWorkspace() {
        val focused = DesktopTaskbarPolicy.focus(
            DesktopTaskbarPolicy.openContextMenu(DesktopTaskbarPolicy.initialState(), "Letras")!!,
            "Letras"
        )!!
        val collapsed = DesktopTaskbarPolicy.setExpanded(focused, false)
        assertFalse(collapsed.expanded)
        assertNull(collapsed.focusedSection)
        assertNull(collapsed.openMenuSection)
        assertEquals("Ao vivo", DesktopTaskbarPolicy.setExpanded(collapsed, true).activeSection)
    }

    @Test fun recreationDropsTransientFocusAndMenuAndRejectsRemovedWorkspace() {
        val transient = DesktopTaskbarPolicy.openContextMenu(
            DesktopTaskbarPolicy.initialState("Letras"),
            "Letras"
        )!!.copy(focusedSection = "Letras")
        val restored = DesktopTaskbarPolicy.restoreAfterRecreation(
            transient,
            setOf("Ao vivo", "Bíblia")
        )
        // The prior workspace was removed; fallback is the first remaining
        // allow-listed workspace in the stable registry order ("Ao vivo").
        assertEquals("Ao vivo", restored.activeSection)
        assertNull(restored.focusedSection)
        assertNull(restored.openMenuSection)
        assertTrue(restored.expanded)
    }

    @Test fun recreationFallsBackSafelyWhenNoWorkspaceRemains() {
        val restored = DesktopTaskbarPolicy.restoreAfterRecreation(
            DesktopTaskbarPolicy.initialState("Ajuda"),
            emptySet()
        )
        assertEquals("Ao vivo", restored.activeSection)
    }

    @Test fun recreationUsesRegistryOrderForFirstAvailableWorkspace() {
        val state = DesktopTaskbarPolicy.initialState("Letras")
        val restored = DesktopTaskbarPolicy.restoreAfterRecreation(
            state,
            setOf("Bíblia", "Ao vivo")
        )
        assertEquals("Ao vivo", restored.activeSection)
        assertNull(restored.focusedSection)
        assertNull(restored.openMenuSection)
    }

    @Test fun recreationKeepsCurrentWorkspaceWhenItRemainsAvailable() {
        val restored = DesktopTaskbarPolicy.restoreAfterRecreation(
            DesktopTaskbarPolicy.initialState("Bíblia"),
            setOf("Ao vivo", "Bíblia")
        )
        assertEquals("Bíblia", restored.activeSection)
    }
}
