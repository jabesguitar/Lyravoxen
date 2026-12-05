package com.lyravoxen.android

import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.focus.onFocusChanged
import androidx.compose.ui.platform.testTag
import com.lyravoxen.android.data.DesktopWorkspaceFieldInputPolicy
import com.lyravoxen.android.data.DesktopWorkspaceTextField

/**
 * Reusable focus-gated field for Lyravoxen-owned workspace data.
 * The caller decides whether its workspace is active; no third-party app input is supported.
 */
@Composable
internal fun DesktopWorkspaceGuardedTextField(
    value: String,
    onValueChange: (String) -> Unit,
    field: DesktopWorkspaceTextField,
    workspaceActive: Boolean,
    label: String,
    testTag: String,
    modifier: Modifier = Modifier,
    singleLine: Boolean = false
) {
    var fieldFocused by remember { mutableStateOf(false) }
    OutlinedTextField(
        value = value,
        onValueChange = { candidate ->
            if (DesktopWorkspaceFieldInputPolicy.accepts(field, workspaceActive, fieldFocused, candidate)) {
                onValueChange(candidate)
            }
        },
        modifier = modifier
            .onFocusChanged { fieldFocused = it.isFocused }
            .testTag(testTag),
        label = { Text(label) },
        singleLine = singleLine
    )
}
