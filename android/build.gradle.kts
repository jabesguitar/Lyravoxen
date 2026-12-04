plugins {
    id("com.android.application") version "9.1.1" apply false
    // Kotlin 2.4.0 is explicitly covered by Google's D8/R8 compatibility matrix (R8 9.1.29+).
    id("org.jetbrains.kotlin.plugin.compose") version "2.4.0" apply false
}
