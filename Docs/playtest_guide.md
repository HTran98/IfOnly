# Playtest Guide

Dung guide nay sau khi Unity compile thanh cong va da chay:

1. `IfOnly/Setup/Create Test Nodes`
2. `IfOnly/Setup/Create Bootstrap Scene`
3. `IfOnly/QA/Validate MVP Setup`
4. `IfOnly/QA/Run Core Self Tests`

## Smoke Test

1. Mo `Assets/_Game/Scenes/Bootstrap.unity`.
2. Bam Play.
3. Main Menu phai hien truoc, co `Bat dau moi`, `Tiep tuc`, `Cai dat`.
4. Neu chua co save, `Tiep tuc` phai bi disabled.
5. Bam `Bat dau moi`.
6. Content advisory phai hien neu chua tung accept.
7. Bam `Toi da hieu`.
8. Tap qua `meta_interview_start`.
9. Chon mot choice o `meta_interview_choice`.
10. Xac nhan stats header doi khi choice co effect.

## Branch 1 Fast Test

1. Bam pause.
2. Bam `Debug`.
3. Bam `Jump: Shipper Popup`.
4. Chon mot route giao hang.
5. Xac nhan Money/Energy/Stress thay doi va node tiep theo la gap Ngan.

## Saved Ending Gate

1. Bam pause.
2. Bam `Debug`.
3. Bam `Test Saved Ending Gate`.
4. O node collapse, choice `Goi Linh` phai enabled.
5. Chon `Goi Linh`.
6. Game phai di den `b1_collapse_saved` roi `b1_ending_rise`.

## Hospital Ending

1. Bam pause.
2. Bam `Debug`.
3. Bam `Test Hospital Ending`.
4. O node collapse, choice `Goi Linh` phai disabled hoac khong chon duoc.
5. Chon `Khong goi ai`.
6. Game phai di den `b1_collapse_hospital` roi `b1_ending_alone`.

## Save / Load

1. Choi den bat ky node sau `b1_intro`.
2. Bam pause -> `Luu`.
3. Bam pause -> `Tai lai`.
4. Game phai quay ve node vua luu.
5. Thoat Play roi Play lai.
6. Main Menu phai hien va `Tiep tuc` phai enabled neu save con ton tai.
7. Bam `Tiep tuc`, game phai quay ve node vua luu.

## Mobile UI Quick Check

Trong Game view, test it nhat:

- `1080x1920`
- `720x1280`

Can quan sat:

- Text khong tran dialogue box.
- Choice buttons khong chong len nhau.
- Pause/debug popup khong bi cat.
- Dialogue box khong che mat character.
