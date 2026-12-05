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
