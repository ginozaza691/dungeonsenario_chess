---
title: "[UI] Lobby และ Win Condition"
labels: feature, UI, low-priority
---

## 📋 Description
เพิ่ม **Lobby** และ **Win Condition** ตาม Figma Design Document

## 🎯 Expected Features

### Lobby
- หน้าจอก่อนเข้าด่าน
- เลือก floor/ชั้น
- ดูข้อมูลตัวละคร

### Win Condition
- **เงื่อนไขชนะ**: จัดการ Black (boss?)
- แสดงผลเมื่อชนะ/แพ้

## 📁 Files to Create/Modify
- `Assets/Script/UI/LobbyUI.cs` (new)
- `Assets/Script/Game/WinCondition.cs` (new)
- `Assets/Scenes/Lobby.unity` (new)
- `Assets/Script/UI/VictoryScreen.cs` (new)
- `Assets/Script/UI/DefeatScreen.cs` (new)

## ✅ Acceptance Criteria
- [ ] Lobby scene ทำงานได้
- [ ] เลือก floor ได้
- [ ] ตรวจจับ win condition ได้
- [ ] แสดง Victory/Defeat screen

## 🔗 Reference
- Design Document: `C:\งาน\figmadun\Group 1.pdf`
