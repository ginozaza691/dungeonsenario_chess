@echo off
echo ========================================
echo   Create GitHub Issues from Design Doc
echo ========================================
echo.

REM Check if gh is logged in
"C:\Program Files\GitHub CLI\gh.exe" auth status >nul 2>&1
if errorlevel 1 (
    echo [!] GitHub CLI not logged in. Running: gh auth login
    "C:\Program Files\GitHub CLI\gh.exe" auth login
)

echo.
echo [*] Creating issues...
echo.

REM Issue 4: Bishop
echo [1/11] Creating: Bishop Abilities
"C:\Program Files\GitHub CLI\gh.exe" issue create ^
    --title "[Character] Bishop - เพิ่ม Abilities ตาม Design" ^
    --label "feature,character,medium-priority" ^
    --body-file ".github/issues/issue-04-bishop-abilities.md"

REM Issue 5: King
echo [2/11] Creating: King Abilities
"C:\Program Files\GitHub CLI\gh.exe" issue create ^
    --title "[Character] King - เพิ่ม Abilities ตาม Design" ^
    --label "feature,character,medium-priority" ^
    --body-file ".github/issues/issue-05-king-abilities.md"

REM Issue 6: Pawn
echo [3/11] Creating: Pawn Abilities
"C:\Program Files\GitHub CLI\gh.exe" issue create ^
    --title "[Character] Pawn - เพิ่ม Passive และ Skill ตาม Design" ^
    --label "feature,character,medium-priority" ^
    --body-file ".github/issues/issue-06-pawn-abilities.md"

REM Issue 7: Defense
echo [4/11] Creating: Defense Action
"C:\Program Files\GitHub CLI\gh.exe" issue create ^
    --title "[System] Defense Action - เพิ่มการป้องกัน" ^
    --label "feature,gameplay,medium-priority" ^
    --body-file ".github/issues/issue-07-defense-action.md"

REM Issue 8: Weapon Upgrade
echo [5/11] Creating: Weapon Upgrade
"C:\Program Files\GitHub CLI\gh.exe" issue create ^
    --title "[System] Weapon Upgrade - ระบบอัพเกรดอาวุธด้วย XP" ^
    --label "feature,progression,low-priority" ^
    --body-file ".github/issues/issue-08-weapon-upgrade.md"

REM Issue 9: Floor System
echo [6/11] Creating: Floor System
"C:\Program Files\GitHub CLI\gh.exe" issue create ^
    --title "[System] Floor/Dungeon System - ระบบด่าน" ^
    --label "feature,level-design,low-priority" ^
    --body-file ".github/issues/issue-09-floor-system.md"

REM Issue 10: Light/Shadow
echo [7/11] Creating: Light/Shadow
"C:\Program Files\GitHub CLI\gh.exe" issue create ^
    --title "[System] Light/Shadow Zone - ระบบแสง/เงา" ^
    --label "feature,environment,low-priority" ^
    --body-file ".github/issues/issue-10-light-shadow.md"

REM Issue 11: Knockback
echo [8/11] Creating: Knockback/Platformer
"C:\Program Files\GitHub CLI\gh.exe" issue create ^
    --title "[System] Knockback/Platformer Physics" ^
    --label "feature,physics,low-priority" ^
    --body-file ".github/issues/issue-11-knockback-platformer.md"

REM Issue 12: Lobby
echo [9/11] Creating: Lobby
"C:\Program Files\GitHub CLI\gh.exe" issue create ^
    --title "[UI] Lobby และ Win Condition" ^
    --label "feature,UI,low-priority" ^
    --body-file ".github/issues/issue-12-lobby-win-condition.md"

REM Issue 13: Fish
echo [10/11] Creating: Fish Unit
"C:\Program Files\GitHub CLI\gh.exe" issue create ^
    --title "[Character] Fish Unit - เพิ่มตัวละครปลา" ^
    --label "feature,character,low-priority" ^
    --body-file ".github/issues/issue-13-fish-unit.md"

REM Issue 14: Black
echo [11/11] Creating: Black Unit
"C:\Program Files\GitHub CLI\gh.exe" issue create ^
    --title "[Character] Black Unit - เพิ่มตัวละคร Black" ^
    --label "feature,character,low-priority" ^
    --body-file ".github/issues/issue-14-black-unit.md"

echo.
echo ========================================
echo   Done! All issues created.
echo ========================================
echo.
pause
