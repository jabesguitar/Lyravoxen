# DEX-AUDIO-1A — Android media output inventory

- Adds lifecycle-bound AudioManager.getDevices(GET_DEVICES_OUTPUTS) inventory and AudioDeviceCallback.
- Classifies internal, wired, Bluetooth, USB, HDMI/display and unknown outputs using public AudioDeviceInfo types.
- Does not expose device addresses/serials and does not infer selected route from inventory.
- Help screen shows available outputs and links to Android sound settings for system-controlled route selection.
- No call to setCommunicationDevice for music, no hidden routing APIs, no second player/session. Existing single Media3 LocalAudioService remains canonical.
- Actual output selection and route reconnection behavior must be tested with physical wired/Bluetooth/USB/HDMI devices; emulator inventory is not hardware certification.


CI checkpoint: audio inventory is intentionally read-only. The route list is a set of Android-reported outputs, not proof of the currently selected route. Keep this distinction in UI, tests and release notes.


The phone-input base now includes the MainPanel parameter forwarding fix and removal of the unavailable pointer consume import. Re-run the full APK workflow on this stacked head before accepting the audio lot.
