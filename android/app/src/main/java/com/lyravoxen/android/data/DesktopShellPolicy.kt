package com.lyravoxen.android.data

/** Stable, app-owned destinations exposed by the external desktop shell. */
data class DesktopShellSection(
    val section: String,
    val symbol: String,
    val label: String
)

/**
 * Single allow-listed navigation registry shared by the desktop shell and its tests.
 * It describes Lyravoxen workspaces only; it is not an Android task/window manager.
 */
object DesktopShellPolicy {
    val sections: List<DesktopShellSection> = listOf(
        DesktopShellSection("Ao vivo", "◉", "Palco"),
        DesktopShellSection("Letras", "♫", "Letras"),
        DesktopShellSection("Próxima", "▷", "Músicas"),
        DesktopShellSection("Bíblia", "✧", "Bíblia"),
        DesktopShellSection("Pedidos", "⌁", "Pedidos"),
        DesktopShellSection("Biblioteca Offline", "▤", "Offline"),
        DesktopShellSection("Ajuda", "?", "Ajuda")
    )

    fun resolve(section: String): DesktopShellSection? =
        sections.firstOrNull { it.section == section }

    fun filter(query: String): List<DesktopShellSection> {
        val normalized = query.trim()
        if (normalized.isBlank()) return sections
        return sections.filter {
            it.section.contains(normalized, ignoreCase = true) ||
                it.label.contains(normalized, ignoreCase = true)
        }
    }
}

/** Focus and presentation state for the in-app taskbar, independent of Android's window manager. */
data class DesktopTaskbarState(
    val activeSection: String = DesktopShellPolicy.sections.first().section,
    val focusedSection: String? = null,
    val expanded: Boolean = true,
    val openMenuSection: String? = null
)

/** Fail-closed state transitions shared by touch, mouse and hardware keyboard input. */
object DesktopTaskbarPolicy {
    fun initialState(preferredSection: String? = null, expanded: Boolean = true): DesktopTaskbarState {
        val active = preferredSection?.takeIf { DesktopShellPolicy.resolve(it) != null }
            ?: DesktopShellPolicy.sections.first().section
        return DesktopTaskbarState(activeSection = active, expanded = expanded)
    }

    fun select(state: DesktopTaskbarState, section: String): DesktopTaskbarState? {
        if (!state.expanded || DesktopShellPolicy.resolve(section) == null) return null
        return state.copy(activeSection = section, focusedSection = section, openMenuSection = null)
    }

    fun focus(state: DesktopTaskbarState, section: String?): DesktopTaskbarState? {
        if (section != null && (!state.expanded || DesktopShellPolicy.resolve(section) == null)) return null
        return state.copy(focusedSection = section)
    }

    fun setExpanded(state: DesktopTaskbarState, expanded: Boolean): DesktopTaskbarState =
        state.copy(
            expanded = expanded,
            focusedSection = if (expanded) state.focusedSection else null,
            openMenuSection = null
        )

    fun openContextMenu(state: DesktopTaskbarState, section: String): DesktopTaskbarState? {
        if (!state.expanded || DesktopShellPolicy.resolve(section) == null) return null
        return state.copy(focusedSection = section, openMenuSection = section)
    }

    fun closeContextMenu(state: DesktopTaskbarState): DesktopTaskbarState =
        state.copy(openMenuSection = null)

    /** Restore only allow-listed workspaces; discard transient focus/menu after host recreation. */
    fun restoreAfterRecreation(
        state: DesktopTaskbarState,
        availableSections: Set<String> = DesktopShellPolicy.sections.map { it.section }.toSet()
    ): DesktopTaskbarState {
        val valid = DesktopShellPolicy.sections.map { it.section }
            .filter { it in availableSections }
            .toSet()
        val active = state.activeSection.takeIf { it in valid }
            ?: DesktopShellPolicy.sections.firstOrNull { it.section in valid }?.section
            ?: DesktopShellPolicy.sections.first().section
        return DesktopTaskbarState(activeSection = active, expanded = state.expanded)
    }
}
