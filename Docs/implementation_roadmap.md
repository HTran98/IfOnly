# Implementation Roadmap

## Muc Tieu

Tao mot vertical slice 2D cho **Neu Nhu...** du de test cam xuc cot loi:

`Phong van -> Startup -> That nghiep -> Shipper -> Gap Linh -> Guc nga -> Ending`

Ban dau khong can full game. Can mot ban choi duoc, co nhac tam, art tam, dialogue tot va luu/load co ban.

## Nguyen Tac Scope

- Lam it canh nhung dung mood.
- Lam mot branch hoan chinh truoc khi mo branch 2.
- Khong lam IAP trong MVP.
- Khong lam Dijkstra day du trong MVP; dung route choice 2-3 option.
- Khong lam roaming tu do; moi tuong tac di qua dialogue/choice/popup.
- Khong cho art/audio chan tien do code: dung placeholder co dinh style.

## Phase 0 - Project Setup

Thoi luong: 1-2 ngay

Muc tieu:

- Khoa cau hinh Unity cho mobile portrait 2D.
- Tao folder structure.
- Tao scene flow rong: Bootstrap, MainMenu, Game.

Deliverables:

- `Assets/_Game/` structure.
- URP 2D active.
- Product name: `Neu Nhu...`
- Basic Git ignore / project hygiene neu chua co.

## Phase 1 - Narrative Prototype

Thoi luong: 1 tuan

Muc tieu:

- Cho game doc duoc 10-15 node dau tien.
- Co dialogue panel, choice panel, stat overlay don gian.
- Chua can save/load hoan chinh.

Noi dung:

- Content Advisory.
- Interview choice.
- Startup day 1-3.
- First OT decision.
- Quit decision.

Thanh cong khi:

- Nguoi choi tap qua dialogue muot.
- Lua chon thay doi Energy/Stress/Money.
- Tone chu viet dung: ngan, doi thuong, khong giang dao.

## Phase 2 - Branch 1 Vertical Slice

Thoi luong: 2-3 tuan

Muc tieu:

- Chay het Branch 1 voi 2 endings.

Noi dung:

- Startup collapse.
- Free fall/job hunting.
- Shipper loop don gian.
- Gap Ngan lan dau.
- Gap Linh 3 lan, Affection threshold.
- Collapse gate:
  - Affection >= 30 -> saved by Linh.
  - Affection < 30 -> hospital alone.

Thanh cong khi:

- Player co the dat ca 2 endings.
- Affection threshold cam thay tu nhien.
- Shipper loop khong qua dai, khong pha nhip narrative.

## Phase 3 - Art/Audio Mood Pass

Thoi luong: 1-2 tuan

Muc tieu:

- Thay placeholder bang asset tam nhung nhat quan.
- Khoa style guide truoc khi san xuat hang loat.

Can co:

- 5 backgrounds MVP:
  - `bg_interview_room`
  - `bg_startup_night`
  - `bg_street_night`
  - `bg_flower_shop_day`
  - `bg_hospital`
- 3 character base:
  - Minh
  - Linh
  - Ngan
- 5 audio loops:
  - main menu
  - startup
  - street/shipper
  - flower shop
  - hollow ending
- 5 ambience:
  - office AC
  - street night
  - light rain
  - flower shop
  - hospital

Thanh cong khi:

- Moi canh co mau va am thanh rieng.
- Dung nhin screenshot la phan biet duoc mood canh.
- Khong co asset nao lech style qua ro.

## Phase 4 - Save/Load + Mobile Polish

Thoi luong: 1 tuan

Muc tieu:

- Choi tren dien thoai duoc, thoat vao lai dung cho.

Noi dung:

- Save JSON.
- Autosave sau choice quan trong.
- Android Back -> Pause.
- Safe Area.
- Text speed setting.

Thanh cong khi:

- Force quit app, vao lai tiep tuc dung node.
- UI khong cat tren man hinh co notch.

## Phase 5 - Branch 2 Planning, Chua San Xuat Day Du

Thoi luong: sau vertical slice

Muc tieu:

- Chi bat dau Branch 2 khi Branch 1 da du chay va feedback tot.

Can lam truoc:

- Review safe messaging cho canh bo song.
- Chot cach hien content advisory.
- Chot viec co/khong co monetization lien quan Stress/Energy.

## MVP Definition

MVP thuc su gom:

- Branch 1 full.
- 2 endings.
- Dialogue + choices + stats.
- Shipper loop don gian.
- Linh affection.
- Save/load.
- 5-7 backgrounds tam.
- 3 character tam.
- Music/ambience placeholder nhat quan.

MVP khong gom:

- IAP.
- Ads.
- Gallery.
- Branch 2.
- Hidden ending.
- Dijkstra day du.
- Full asset list.
