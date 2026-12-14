---
title: "[System] Weapon Upgrade - ระบบอัพเกรดอาวุธด้วย XP"
labels: feature, progression, low-priority
---

## 📋 Description
เพิ่มระบบ **Weapon Upgrade** ตาม Figma Design Document

## 🎯 Expected Features

### Upgrade Levels
- อาวุธ 1, 2, 3 มี upgrade ได้ 3 ระดับ (up 1, up 2, up 3)
- Upgrade ใช้ **XP points**

### ตัวอย่างอาวุธ 1
| Level | Effect |
|-------|--------|
| Up 1 (s1) | หากในทีมมีพื้นที่ว่างจะถูกเติมเต็มด้วยเบี้ย |
| Up 1 (s2) | เลือก 2 เป้าหมายในระยะ 1 ช่องรอบตัวเพื่อโจมตี |
| Up 2 | (ยังไม่ระบุใน design) |
| Up 3 | (ยังไม่ระบุใน design) |

## 📁 Files to Create/Modify
- `Assets/Script/Inventory/WeaponUpgradeSystem.cs` (new)
- `Assets/Script/Inventory/XPManager.cs` (new)
- `Assets/Database SO/Weapons/` (ScriptableObjects)
- `Assets/Script/UI/WeaponUpgradeUI.cs` (new)

## ✅ Acceptance Criteria
- [ ] สามารถเก็บ XP ได้
- [ ] สามารถใช้ XP upgrade อาวุธได้
- [ ] อาวุธมี 3 ระดับ upgrade
- [ ] แต่ละระดับมี effect ต่างกัน
- [ ] UI แสดงสถานะ upgrade

## 🔗 Reference
- Design Document: `C:\งาน\figmadun\Group 1.pdf`
