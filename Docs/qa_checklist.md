# QA Checklist

Cap nhat sau khi `IfOnly/QA/Validate MVP Setup` va `IfOnly/QA/Run Core Self Tests` pass.

## Automated / Tool-Assisted

- [x] Node graph khong co missing next node.
- [x] Required MVP assets ton tai: 5 backgrounds, 10 character sprites, 14 audio WAV.
- [x] Bootstrap scene enabled trong Build Settings.
- [x] Product name la `Neu Nhu...`.
- [x] Android package id la `com.local.ifonly`.
- [x] Khong co Ads/IAP package trong `Packages/manifest.json`.
- [x] Core state clamp va save data roundtrip pass.
- [x] Affection threshold 30 + met_linh gate pass qua core self test.

## Manual Playtest

- [ ] Text khong tran box tren 1080x1920.
- [ ] Text khong tran box tren 720x1280.
- [ ] Back button/Escape mo pause.
- [ ] Save/load dung current node sau force quit hoac app pause.
- [ ] Affection threshold 30 dat duoc bang 3 lan gap Linh.
- [ ] Ending hospital xay ra khi bo qua Linh.
- [ ] Content advisory hien sau khi bam New Game va truoc gameplay tren install/save moi.
- [ ] Audio placeholder khong click/pop ro khi loop.
- [ ] Build Android chay gan 30 FPS tren may tam trung.

## Android Build

Development build helper:

1. Run `IfOnly/QA/Validate MVP Setup`.
2. Run `IfOnly/Build/Build Android Development APK`.
3. Output expected: `Builds/Android/IfOnly_MVP.apk`.

## Fast Debug Paths

Dung pause menu -> `Debug`:

- `Test Saved Ending Gate`: phai enable choice `Goi Linh`.
- `Test Hospital Ending`: choice `Goi Linh` phai disabled hoac khong chon duoc.
- `Jump: Shipper Popup`: route popup phai apply Money/Energy/Stress va vao node gap Ngan.
