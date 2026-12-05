package com.lyravoxen.android.data

/**
 * Interprets Android thermal headroom without assuming a universal OEM threshold.
 *
 * API 35+ may expose per-device thresholds. When no usable threshold map is available,
 * retain Android's documented 1.0 severe-throttling boundary as a conservative fallback.
 */
internal object ThermalHeadroomPolicy {
    const val THERMAL_STATUS_LIGHT = 1
    const val THERMAL_STATUS_MODERATE = 2
    const val THERMAL_STATUS_SEVERE = 3
    const val THERMAL_STATUS_SHUTDOWN = 6
    const val DEFAULT_SEVERE_HEADROOM = 1.0f

    fun classify(headroom: Float?, thresholds: Map<Int, Float>): Int? {
        if (headroom == null || !headroom.isFinite() || headroom < 0f) return null
        val validThresholds = thresholds.filter { (status, threshold) ->
            status in THERMAL_STATUS_LIGHT..THERMAL_STATUS_SHUTDOWN &&
                threshold.isFinite() && threshold >= 0f
        }
        if (validThresholds.keys.none { it >= THERMAL_STATUS_SEVERE }) {
            // Some OEMs expose only a subset of status thresholds. Keep the documented
            // severe boundary as a fallback without replacing manufacturer-provided values.
            return (validThresholds + (THERMAL_STATUS_SEVERE to DEFAULT_SEVERE_HEADROOM))
                .entries.asSequence()
                .filter { (_, threshold) -> headroom >= threshold }
                .maxByOrNull { (status, _) -> status }
                ?.key
        }
        return validThresholds.entries.asSequence()
            .filter { (_, threshold) -> headroom >= threshold }
            .maxByOrNull { (status, _) -> status }
            ?.key
    }
}
