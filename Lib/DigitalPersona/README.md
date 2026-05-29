# DigitalPersona SDK

Copy the DigitalPersona / HID U.are.U SDK files here to enable the real fingerprint reader.

Required:
- `DPUruNet.dll`

Also copy any native DLLs that come with the SDK in the same x86/x64 folder as `DPUruNet.dll`.

After copying the files:
1. Set `UseRealFingerprintReader = true` in `AppSettings.cs`.
2. Build the project.
3. Keep `PlatformTarget` consistent with the SDK DLLs you copy.

The current integration stores fingerprints as Base64 of the DigitalPersona FMD XML template.
