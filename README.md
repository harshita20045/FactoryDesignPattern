🏭 FACTORY DESIGN PATTERN – COMPLETE FLOW
[ Client / Controller ]
            │
            │  (type = "email", message)
            ▼
[ NotificationService ]
            │
            │ calls
            ▼
[ INotificationFactory (Interface) ]
            │
            │ implemented by
            ▼
[ NotificationFactory ]
            │
            │ (dictionary lookup)
            ▼
   ┌───────────────────────────────┐
   │   "email" → EmailNotification │
   │   "sms"   → SmsNotification   │
   │   "push"  → PushNotification  │
   └───────────────────────────────┘
            │
            │ returns correct object
            ▼
[ Concrete Notification Class ]
 (Email / SMS / Push)
            │
            │ calls
            ▼
[ Send(message) method executes ]
🔁 STEP-BY-STEP FLOW (VERY SIMPLE)
1️⃣ Request comes in
type = "email"
message = "Hello"
2️⃣ Controller → Service
_notificationService.Send("email", "Hello");
3️⃣ Service → Factory
var notification = _factory.Create("email");
4️⃣ Factory logic
Looks inside dictionary
Finds:
"email" → EmailNotification
Returns that object
5️⃣ Back to Service
notification.Send("Hello");
6️⃣ Actual class runs
EmailNotification.Send("Hello");

👉 Email gets sent

🧠 KEY IDEA (IMPORTANT)
Client → doesn’t know which class is used
Factory → decides which object to create
🔥 WHY THIS IS CALLED FACTORY

Because:

Like a real factory, it produces objects based on input

Input: "email" → Output: EmailNotification
Input: "sms"   → Output: SmsNotification
💡 CLEAN ARCHITECTURE FLOW
Controller (API Layer)
        ↓
Service (Application Layer)
        ↓
Factory (Infrastructure Logic)
        ↓
Concrete Classes (Infrastructure)

✔ No direct dependency on concrete classes
✔ Everything depends on interfaces

🏁 FINAL ONE-LINE SUMMARY

The Factory Pattern creates the correct object at runtime and hides the creation logic from the rest of the application.