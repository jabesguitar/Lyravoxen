plugins {
    id("com.android.application") version "9.1.1" apply false
    // Kotlin 2.4.10 is a published stable Compose compiler plugin; AGP 9.1.1 bundles compatible D8/R8.
    id("org.jetbrains.kotlin.plugin.compose") version "2.4.10" apply false
}
