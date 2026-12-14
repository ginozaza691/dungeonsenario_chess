---
title: "[System] Floor/Dungeon System - ระบบด่าน"
labels: feature, level-design, low-priority
---

## 📋 Description
เพิ่มระบบ **Floor/Dungeon** ตาม Figma Design Document

## 🎯 Expected Features

### Floors
- **floor1** - ด่านแรก (ง่าย)
- **floor2** - ด่านที่ 2
- **floor3** - ด่านที่ 3
- **floor4** - ด่านสุดท้าย (ยาก)

### Navigation
- ด่าน = **ลิฟต์** (elevator system)
- เลือกชั้นได้จาก Lobby

## 📁 Files to Create/Modify
- `Assets/Script/Floor/FloorManager.cs` (new)
- `Assets/Script/Floor/ElevatorSystem.cs` (new)
- `Assets/Scenes/Floor1.unity` - `Floor4.unity`
- `Assets/Script/UI/FloorSelectUI.cs` (new)

## ✅ Acceptance Criteria
- [ ] มี 4 floors
- [ ] แต่ละ floor มีความยากต่างกัน
- [ ] ระบบลิฟต์เลือกชั้นได้
- [ ] Progress บันทึกได้

## 🔗 Reference
- Design Document: `C:\งาน\figmadun\Group 1.pdf`
