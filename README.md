# 🎓 Student Personalized AI Copilot (Study Assistant)

A modern, high-performance desktop application written in **C# Windows Forms** utilizing **.NET** and integrated with **Google's Gemini 2.5 API**. It acts as a strict study-only companion designed to personalize its tutoring style according to each student's unique academic discipline, learning style, and specific curricular needs.

---

## 🚀 Key Features & Capabilities

### 🛡️ Secure Authentication & Onboarding
- **PBKDF2 Password Security:** Uses secure password hashing with cryptographic salt matching industry best practices.
- **Dynamic Onboarding Questionnaire:** On first signup, students are presented with a premium questionnaire card that captures:
  - Domain / Field of Study (Engineering, Medical, Commerce, Arts, Science)
  - Current Academic Year or Semester
  - Favorite Academic Subject
  - Challenge Subject (most difficult)
  - Preferred Learning Style (Explanation, Examples, or Step-by-Step guide)
  - Preferred Answer Length (Short or Detailed)
- **Automatic Personalization:** The chatbot dynamically appends onboarding metrics as underlying system instructions, instantly reshaping how answers are formatted to fit the student's unique profile.

### 💬 Modern Chat Canvas
- **Dynamic Chat Bubble Engine:** Features customized user (Blue/Right-aligned) and assistant (Light-Gray/Left-aligned) speech bubbles with smooth rendering, custom paint avatars, and auto-adjusted margins.
- **DPI-Responsive Fullscreen Mode:** Upgraded to open maximized by default. The cards and layouts center dynamically using intelligent WinForms anchors (`AnchorStyles.None`), adapting cleanly to any display size.
- **Scroll Cutoff Prevention:** Chat panes use mathematically aligned boundaries instead of unpredictable layout docks, ensuring longer texts never clip behind the lower input panel.
- **Clean Welcome Canvas:** Displays a welcoming visual assistant cue on new chat sessions that fades gracefully the moment the interaction begins.

### 🎯 Structured Study Filtering
- **Strict Academic Integrity:** Backed by a content filtering service that blocks recreational or non-study topics.
- **Standardized Rejection Messaging:** Explicitly responds with: *"I appreciate your interest, but I am only made as a study assistant, so please ask only related to study."* whenever non-educational topics are discussed.

### 📝 Auto-Generated Quiz System
- **Real-Time Assessment:** If a student requests a quiz or practice exam (e.g., *"give me a test on vectors"*), the Gemini AI model automatically compiles a structured MCQ test behind the scenes.
- **Automatic Interception:** The application catches the quiz data before it renders on the chat pane, parses it, registers the test under **Pending Quizzes**, and displays an elegant link inside the conversation.
- **Interactive Quiz Engine:** A beautiful exam dashboard showcasing:
  - **Pending Quizzes:** Quizzes generated but not yet taken.
  - **Completed Quizzes:** Full test history displaying a green-badge score (e.g., `Score: 8/10`).
  - **Exam Mode:** Takes the quiz dynamically within the client, displaying progress indicators, real-time grading, and updating database history.

---

## 🛠️ Tech Stack & Prerequisites

1. **MySQL Server** installed and running
   - Download: https://dev.mysql.com/downloads/mysql/
   - Default port: 3306
2. **.NET Framework 4.7.2**
   - Included in Visual Studio 2026 (or earlier versions)
3. **Visual Studio 2026 / 2022 Community**
   - Download: https://visualstudio.microsoft.com/vs/community/
4. **Google Gemini API Key**
   - Get it from: https://ai.google.dev/
   - Sign up and create an API key

---

## 📦 Installation Steps

### 1. Install NuGet Packages
Open the Package Manager Console in Visual Studio and run:
```powershell
Install-Package EntityFramework -Version 6.4.4
Install-Package MySql.Data -Version 8.0.33
Install-Package MySql.Data.EntityFramework -Version 8.0.33
Install-Package Newtonsoft.Json -Version 13.0.3
```

### 2. Set Up MySQL Database
The database helper is programmed to automatically handle table and schema initialization during startup if the schema already exists, but you can manually setup the baseline:

**Option A: Using MySQL Workbench**
1. Open MySQL Workbench
2. Create a new connection
3. Open the `Database\setup_database.sql` file
4. Execute the script

**Option B: Using Command Line**
```bash
mysql -u root -p < Database\setup_database.sql
```

### 3. Configure Connection String
Edit your `App.config` file to specify the correct credentials:
```xml
<connectionStrings>
    <add name="ChatbotConnection" 
         connectionString="Server=localhost;Database=chatbot_db;Uid=root;Pwd=YOUR_PASSWORD;" 
         providerName="MySql.Data.MySqlClient" />
</connectionStrings>
```
*Replace `YOUR_PASSWORD` with your actual MySQL root password.*

### 4. Configure Gemini API Key

**Option A: Environment Variable (Recommended)**
Configure this globally in your user environment:
```powershell
# Windows PowerShell
$env:GEMINI_API_KEY = "your_api_key_here"
```
Or set it permanently:
1. Windows Search → "Environment Variables"
2. Click "Edit the system environment variables"
3. Under "User variables", click "New"
4. Variable name: `GEMINI_API_KEY`
5. Variable value: `your_api_key_here`

**Option B: App.config (Alternative)**
Ensure the key is present in the `appSettings` of your configuration:
```xml
<appSettings>
    <add key="GeminiApiKey" value="your_api_key_here" />
</appSettings>
```

### 5. Build & Run
1. In Visual Studio, select `Build` → `Rebuild Solution`
2. Press `F5` or click `Start` to launch the application.

---

## 📘 Usage Guide

1. **Sign Up:** Create a new user. The system will immediately request your academic preferences (learning style, study domain).
2. **Login:** Log in with your secure email and password. The interface will open fully maximized.
3. **Study Chat:** Ask academic questions. If you ask a non-study related question, the bot's strict filtering will gently remind you to focus on educational content.
4. **Take Quizzes:** Ask the assistant to *"create a quiz on [topic]"*. Check the **Quizzes** tab in the sidebar, click **Take Quiz**, complete the MCQs, and track your history!

---

## 🗄️ Database Schema

The system uses a relational database model (MySQL) to safely persist users, sessions, chats, and customized evaluations.

### 1. `Users` Table
Stores basic credentials, hashing parameters, and personalized onboarding preferences.

| Column | Type | Nullable | Description |
| :--- | :--- | :--- | :--- |
| `Id` | `INT AUTO_INCREMENT` (PK) | No | Unique ID for the student |
| `Email` | `VARCHAR(100)` | No | Unique email identifier |
| `FullName` | `VARCHAR(100)` | No | Display name |
| `PasswordHash` | `LONGTEXT` | No | Cryptographically hashed password |
| `PasswordSalt` | `LONGTEXT` | No | Salt used for hashing verification |
| `Preferences` | `LONGTEXT` | Yes | Serialized JSON string of study preferences |
| `CreatedAt` | `DATETIME` | No | Timestamp of registration |

### 2. `Sessions` Table
Manages active conversation logs so students can switch between multiple chats.

| Column | Type | Nullable | Description |
| :--- | :--- | :--- | :--- |
| `Id` | `INT AUTO_INCREMENT` (PK) | No | Session index |
| `UserId` | `INT` (FK) | No | Reference to `Users.Id` |
| `SessionId` | `VARCHAR(50)` | No | GUID representation of the session |
| `Title` | `VARCHAR(255)` | No | Dynamic title of the conversation |
| `CreatedAt` | `DATETIME` | No | Session generation timestamp |
| `LastMessageAt` | `DATETIME` | No | Tracks last message active status |
| `MessageCount` | `INT` | Yes | Number of messages exchanged in this session |

### 3. `Conversations` Table
Persists individual chat logs exchanged between the student and the assistant.

| Column | Type | Nullable | Description |
| :--- | :--- | :--- | :--- |
| `Id` | `INT AUTO_INCREMENT` (PK) | No | Log ID |
| `UserId` | `INT` (FK) | No | Reference to `Users.Id` |
| `Role` | `VARCHAR(20)` | No | Identifies sender (`user` or `assistant`) |
| `Message` | `LONGTEXT` | No | Text exchange payload |
| `SessionId` | `VARCHAR(50)` | No | Reference to `Sessions.SessionId` |
| `CreatedAt` | `DATETIME` | No | Message timestamp |

### 4. `Quizzes` Table
Tracks AI-generated assessments, including pending items and scores.

| Column | Type | Nullable | Description |
| :--- | :--- | :--- | :--- |
| `Id` | `INT AUTO_INCREMENT` (PK) | No | Quiz ID |
| `UserId` | `INT` (FK) | No | Reference to `Users.Id` |
| `Title` | `VARCHAR(255)` | No | Title / Subject matter of the test |
| `QuestionsJson` | `LONGTEXT` | No | Extracted JSON payload containing MCQs, options, and keys |
| `Status` | `VARCHAR(50)` | No | Current status (`Pending` or `Completed`) |
| `Score` | `VARCHAR(50)` | Yes | Score outcome string (e.g., `4/5`) |
| `CreatedAt` | `DATETIME` | No | Timestamp of creation |

---

## 📂 Project Structure

```
Final_project/
├── Models/
│   ├── User.cs                 (User entity)
│   ├── Conversation.cs         (Conversation entity)
│   ├── Session.cs              (Session entity)
│   ├── Quiz.cs                 (Quiz entity)
│   └── DatabaseHelper.cs       (Database schema & operations)
├── Services/
│   ├── PasswordHasher.cs       (Password hashing engine)
│   ├── AuthenticationService.cs(Authentication engine)
│   ├── ContentFilter.cs        (Study content filter rules)
│   └── GeminiService.cs        (Gemini API handler with preferences)
├── Database/
│   └── setup_database.sql      (MySQL setup script)
├── LoginForm.cs                (Fullscreen Login UI)
├── SignUpForm.cs               (Fullscreen Registration UI)
├── OnboardingForm.cs           (Personalization Questionnaire)
├── ChatForm.cs                 (Maximized Chat Hub & Sidebar Navigation)
├── QuizDashboardForm.cs        (Active & Past assessments Hub)
├── ActiveQuizForm.cs           (Quiz interactive exam view)
├── ChatHistoryForm.cs          (Full session history manager)
├── Program.cs                  (Entry point)
├── App.config                  (Configuration file)
└── Final_project.csproj        (Visual Studio C# Project configuration)
```

---

## 🔧 Troubleshooting

### "Connection string 'ChatbotConnection' could not be found"
- Check that `App.config` contains the connection string block.
- Verify MySQL is active.

### "Database 'chatbot_db' doesn't exist"
- Run the `setup_database.sql` script.
- Ensure the database user has correct privileges to initialize tables.

### "Invalid API Key for Gemini"
- Confirm that the `GeminiApiKey` value in environment variables or configuration is valid.

---

## 🔒 Security Notes

1. **Passwords:** Stored securely using PBKDF2 with 10,000 iterations.
2. **API Keys:** Never commit API keys to version control. Prefer System Environment Variables.
3. **SQL Parameters:** All operations use parameterized SQL commands to prevent SQL Injection attacks.
