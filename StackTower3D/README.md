# Stack Tower 3D - دليل الإعداد في Unity

## متطلبات اللعبة
- Unity 2019.4 أو أحدث
- TextMeshPro (للعناصر النصية)

## خطوات الإعداد

### 1. استيراد الملفات
انسخ مجلد `Assets` بالكامل إلى مشروع Unity الخاص بك.

### 2. إعداد الـ Prefab

#### إنشاء Block Prefab:
1. أنشئ Cube جديد (GameObject > 3D Object > Cube)
2. أضف مكون `Block` من مجلد Scripts
3. أضف مكون `Box Collider` (موجود افتراضياً)
4. أضف مكون `Mesh Renderer` (موجود افتراضياً)
5. احفظه كـ Prefab في مجلد Prefabs

إعدادات Block:
- Move Speed: 3
- Move Direction: (1, 0, 0) للحركة على المحور X
- Is Moving: true

### 3. إعداد المشهد (Scene)

#### A. إضافة GameController:
1. أنشئ GameObject فارغ وسمّه "GameController"
2. أضف مكون `StackGameController`
3. عيّن القيم التالية:
   - Block Prefab: اسحب Prefab الذي أنشأته
   - Spawn Point: أنشئ GameObject فارغ عند (0, 1, 0) واسحبه هنا
   - Block Height: 1
   - Initial Block Size: 2
   - Score Text: اسحب عنصر UI Text للنقاط
   - High Score Text: اسحب عنصر UI Text لأفضل نتيجة
   - Game Over Panel: اسحب لوحة Game Over
   - Final Score Text: اسحب عنصر UI Text للنقاط النهائية
   - Game Camera: اسحب الكاميرا الرئيسية

#### B. إعداد الكاميرا:
1. حدد الكاميرا الرئيسية
2. أضف مكون `CameraController`
3. عيّن Target إلى GameController أو كتلة فارغة عند مركز البرج
4. ضبط Offset: (0, 10, -10)
5. Rotation Speed: 2

### 4. إعداد واجهة المستخدم (UI)

#### إنشاء Canvas:
1. انقر بزر الماوس الأيمن في Hierarchy > UI > Canvas
2. غيّر Canvas Scaler إلى "Scale With Screen Size"
3. Set Reference Resolution إلى 1920x1080

#### إنشاء عناصر UI:

**A. شاشة البداية:**
- Panel (سمّه "StartPanel")
  - Text: "Stack Tower 3D" (عنوان)
  - Text: "اضغط للبدء" (تعليمات)
  - Button: "ابدأ اللعبة" (يربط بدالة StartGame)

**B. عرض النقاط:**
- Text (في أعلى الشاشة): "النقاط: 0"
- Text (في زاوية أخرى): "أفضل نتيجة: 0"

**C. لوحة Game Over:**
- Panel (سمّه "GameOverPanel"، مخفي افتراضياً)
  - Text: "انتهت اللعبة!"
  - Text: "النقاط النهائية: X"
  - Button: "إعادة اللعب" (يربط بدالة RestartGame)

### 5. إعداد الإضاءة والمواد

#### إضافة إضاءة:
1. أضف Directional Light (موجود افتراضياً)
2. عدّل الزوايا: (50, -30, 0)
3. Shadow Type: Soft Shadows

#### إنشاء مواد (Materials):
يمكنك إنشاء مواد ملونة مختلفة للكتل:
1. انقر بزر الماوس الأيمن في Project > Create > Material
2. غيّر اللون حسب الرغبة
3. الكود يغير الألوان تلقائياً، لكن يمكنك تخصيصها

### 6. إعداد الفيزياء

#### إعدادات Physics:
1. Edit > Project Settings > Physics
2. Gravity: (0, -9.81, 0)
3. تأكد من تفعيل Auto Simulation

### 7. إعداد Build Settings

1. File > Build Settings
2. أضف المشهد الحالي إلى Scenes In Build
3. اختر المنصة المطلوبة (PC, Mobile, etc.)
4. اضغط Build

## التحكم في اللعبة

### أثناء اللعب:
- **الماوس**: انقر لإيقاف الكتلة
- **المسافة (Space)**: إيقاف الكتلة
- **اللمس** (للهواتف): اضغط على الشاشة

### آلية اللعب:
1. تتحرك الكتلة ذهاباً وإياباً
2. اضغط لإيقافها فوق الكتلة السابقة
3. إذا تطابقت تماماً: تحصل على نقطة
4. إذا خرجت جزئياً: يُقطع الجزء الزائد
5. إذا لم يكن هناك تداخل: تنتهي اللعبة

## نصائح للتطوير

### تحسين الأداء:
- استخدم Object Pooling للكتل بدلاً من Instantiate/Destroy
- قلّل عدد الأضواء الديناميكية
- استخدم Lighting Baking للإضاءة الثابتة

### إضافة ميزات جديدة:
- أصوات عند وضع الكتل
- تأثيرات جزيئية عند القطع
- نظام Achievements
- Leaderboard عبر الإنترنت
- أوضاع لعب مختلفة (سرعة، دقة، إلخ)

### التوازن:
- عدّل سرعة الحركة لزيادة الصعوبة تدريجياً
- اضبط حجم الكتل الأولية
- غيّر نطاق الحركة

## حل المشاكل الشائعة

### المشكلة: الكتل لا تظهر
**الحل**: تأكد من تعيين Prefab بشكل صحيح في GameController

### المشكلة: UI لا يظهر
**الحل**: تحقق من أن Canvas Render Mode مناسب، وأن العناصر النصية معينة بشكل صحيح

### المشكلة: الكاميرا لا تتبع
**الحل**: تأكد من تعيين Target في CameraController

### المشكلة: الكتل تسقط بشكل غريب
**الحل**: تحقق من إعدادات الفيزياء والجاذبية

## ملفات المشروع

```
StackTower3D/
├── Assets/
│   ├── Scripts/
│   │   ├── Block.cs
│   │   ├── StackGameController.cs
│   │   ├── CameraController.cs
│   │   ├── UIManager.cs
│   │   └── ... (ملفات أخرى)
│   ├── Prefabs/
│   │   └── Block.prefab
│   ├── Materials/
│   ├── Scenes/
│   └── ...
└── README.md
```

## الترخيص

هذا المشروع مجاني للاستخدام الشخصي والتجاري.

---

**استمتع بتطوير لعبتك! 🎮**
