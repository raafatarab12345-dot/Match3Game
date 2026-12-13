# Kado 3 Puzzle — Match 3 Game (Unity)

## هيكل المشروع
```
Assets/
├── Scripts/
│   ├── Core/
│   │   ├── PieceType.cs
│   │   ├── Piece.cs
│   │   ├── GridManager.cs
│   │   ├── MatchDetector.cs
│   │   └── HintSystem.cs
│   ├── Levels/
│   │   ├── LevelData.cs
│   │   ├── LevelDataAsset.cs
│   │   └── LevelManager.cs
│   ├── UI/
│   │   ├── GameHUD.cs
│   │   ├── WinLosePanel.cs
│   │   ├── MainMenuUI.cs
│   │   ├── LevelSelectUI.cs
│   │   └── RewardedOptionsPanel.cs
│   ├── Save/
│   │   └── SaveManager.cs
│   ├── Effects/
│   │   ├── ParticleEffects.cs
│   │   └── ScreenShake.cs
│   └── Ads/
│       └── AdMobManager.cs
├── Prefabs/
├── Scenes/
├── Resources/
│   └── Levels/ (20 JSON files)
└── StoreAssets/
```

## إعداد المشروع في Unity

### 1. فتح المشروع
- افتح Unity Hub → Open Project → اختر مجلد `Match3Game_UnityProject`
- أو أنشئ مشروع جديد 2D Core (URP) Unity 2022.3 LTS واسحب محتويات `Assets` إليه

### 2. تثبيت AdMob
Package Manager → + → Add package by name: `com.google.admob`

### 3. إعدادات Android
Project Settings → Player → Android:
- Package Name: `com.raafat.match3game`
- Version: 1.0.0 / Version Code: 1
- Minimum API: 23 / Target API: 34
- Scripting Backend: IL2CPP
- Target Architectures: ARM64 ✓, ARMv7 ✓
- Build App Bundle: ✓

### 4. إنشاء Prefab القطعة
GameObject → 2D Object → Sprite → Add Piece + BoxCollider2D (Is Trigger)
→ Save as `Assets/Prefabs/Piece.prefab`

### 5. إنشاء المشاهد
- **MainMenu.unity**: Canvas + MainMenuUI + أزرار Play/Settings/Quit
- **GameScene.unity**: GridManager + Canvas (GameHUD, WinLosePanel) + AdMobManager
- File → Build Settings: أضف المشهدين (MainMenu أولاً)

### 6. بناء AAB
File → Build Settings → Android → Build App Bundle → Build → `Match3Game.aab`

## Publishing — Google Play
- Package: `com.raafat.match3game`
- Developer: kado games (raafat)
- Privacy Policy: https://raafatarab12345-dot.github.io/-match3-privacy/privacy.html
- Support: raafat.arab.12345@gmail.com
