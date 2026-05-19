# Study AI Assistant - Comprehensive Documentation

> An AI-powered web application for personalized student learning, chat-based tutoring, and AI-generated quizzes using Google Gemini API.

## 📋 Table of Contents

1. [Project Overview](#project-overview)
2. [Features](#features)
3. [Technology Stack](#technology-stack)
4. [Architecture](#architecture)
5. [Database Schema](#database-schema)
6. [Authentication System](#authentication-system)
7. [Chat System](#chat-system)
8. [Quiz System](#quiz-system)
9. [Setup & Installation](#setup--installation)
10. [Configuration](#configuration)
11. [API Integration](#api-integration)
12. [Project Structure](#project-structure)
13. [Key Components](#key-components)
14. [Usage Guide](#usage-guide)

---

## 🎯 Project Overview

**Study AI Assistant** is a full-featured web application designed to help students learn effectively using AI-powered features. The platform provides:

- **User Authentication**: Secure login/registration system with password hashing
- **Student Profiles**: Personalized learning preferences and academic details
- **Chat Sessions**: Real-time AI tutoring powered by Google Gemini API
- **Quiz Generation**: AI-generated quizzes based on topics and difficulty levels
- **Learning History**: Track chat conversations and quiz attempts

### Key Objective
Provide students with an intelligent, personalized learning companion that adapts to their learning style and academic needs.

---

## ✨ Features

### 1. **Authentication System**
- User registration with email and password
- Secure login with hashed passwords (PBKDF2)
- Session management with HTTP cookies
- Password verification with salt-based hashing
- Logout functionality

### 2. **Student Onboarding**
- Comprehensive profile setup
- Academic field selection
- Year/Grade level selection
- Favorite and weak subject identification
- Learning style preference (Visual, Auditory, Reading/Writing, Kinesthetic)
- Answer style preference (Detailed, Concise, Examples, etc.)
- Profile completion tracking

### 3. **Chat System**
- **Real-time messaging** with Gemini AI
- **Session management**: Create new chats or continue existing ones
- **Conversation history**: All messages stored in database
- **Multi-session support**: User can have multiple concurrent conversations
- **Full-screen chat interface**: Sidebar with session history
- **Message formatting**: Support for code blocks and formatted text
- **Session organization**: View recent chats and switch between them

### 4. **Quiz System**
- **AI-Generated Quizzes**:
  - Select topic and difficulty level
  - Specify number of questions
  - Gemini API generates multiple-choice questions
  - Auto-formatted JSON responses

- **Quiz Taking**:
  - Full-screen immersive interface
  - Radio button selection for answers
  - Real-time validation

- **Quiz Evaluation**:
  - Automatic answer comparison
  - Score calculation
  - Percentage-based scoring

- **Quiz History**:
  - Track all quiz attempts
  - View scores and performance
  - Filter by topic

### 5. **Learning Analytics**
- Chat session history with timestamps
- Quiz attempt records with scores
- Session-based organization
- Performance tracking over time

---

## 🛠️ Technology Stack

| Component | Technology | Version |
|-----------|-----------|---------|
| **Framework** | ASP.NET Core | 10.0 |
| **Language** | C# | 12.0 |
| **Database** | MySQL | 8.0+ |
| **API Client** | HttpClient | Built-in |
| **Authentication** | Session-based | ASP.NET Core |
| **Frontend** | Razor Views | .NET Core |
| **Styling** | CSS3 | Modern |
| **JSON** | Newtonsoft.Json | Latest |
| **AI API** | Google Gemini | v1beta |
| **MySQL Driver** | MySql.Data | Latest |

---

## 🏗️ Architecture

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────┐
│                   Web Browser (UI)                      │
│              (Razor Views + JavaScript)                 │
└────────────────────┬────────────────────────────────────┘
					 │
					 ▼
┌─────────────────────────────────────────────────────────┐
│              ASP.NET Core Application                   │
├─────────────────────────────────────────────────────────┤
│  Controllers                                            │
│  ├─ AccountController (Auth)                           │
│  ├─ ChatController (Messaging)                         │
│  ├─ QuizController (Quiz Management)                   │
│  └─ HomeController (Routing)                           │
│                                                         │
│  Services                                              │
│  ├─ AuthenticationService (Password Hashing)          │
│  ├─ GeminiService (AI Integration)                    │
│  └─ DatabaseHelper (Data Access)                      │
│                                                         │
│  Models                                                │
│  ├─ User                                              │
│  ├─ Conversation                                      │
│  ├─ Session                                           │
│  ├─ StudentProfile                                    │
│  ├─ Quiz                                              │
│  └─ QuizAttempt                                       │
└────────────────────┬────────────────────────────────────┘
					 │
					 ▼
┌─────────────────────────────────────────────────────────┐
│                   MySQL Database                        │
│         (Tables: Users, Conversations, Sessions,       │
│          StudentProfile, QuizAttempts)                 │
└────────────────────┬────────────────────────────────────┘
					 │
					 ▼
┌─────────────────────────────────────────────────────────┐
│            Google Gemini API v1beta                    │
│    (AI Text Generation for Chat & Quiz)               │
└─────────────────────────────────────────────────────────┘
```

### Request Flow

```
User Input
	↓
Razor View (HTML/CSS/JS)
	↓
Controller Action
	↓
Service Layer (Business Logic)
	↓
DatabaseHelper (Data Access)
	↓
MySQL Database
	↓
(For AI Features) → GeminiService → Google Gemini API
	↓
Response → View → Browser
```

---

## 📊 Database Schema

### Database: `chatbot_db`

#### **1. Users Table**
Stores all user accounts and authentication data.

```sql
CREATE TABLE Users (
	Id INT AUTO_INCREMENT PRIMARY KEY,
	Email VARCHAR(100) NOT NULL UNIQUE,
	FullName VARCHAR(100) NOT NULL,
	PasswordHash LONGTEXT NOT NULL,
	PasswordSalt LONGTEXT NOT NULL,
	CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
)
```

| Column | Type | Purpose |
|--------|------|---------|
| `Id` | INT | Primary key |
| `Email` | VARCHAR(100) | Unique email identifier |
| `FullName` | VARCHAR(100) | User's full name |
| `PasswordHash` | LONGTEXT | PBKDF2 hashed password |
| `PasswordSalt` | LONGTEXT | Salt for password hashing |
| `CreatedAt` | DATETIME | Account creation timestamp |

#### **2. StudentProfile Table**
Stores personalized learning profile for each user.

```sql
CREATE TABLE StudentProfile (
	Id INT AUTO_INCREMENT PRIMARY KEY,
	UserId INT NOT NULL UNIQUE,
	Field VARCHAR(100),
	Year VARCHAR(50),
	FavSubject VARCHAR(100),
	WeakSubject VARCHAR(100),
	LearnStyle VARCHAR(50),
	AnswerStyle VARCHAR(50),
	IsProfileComplete TINYINT DEFAULT 0,
	CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
)
```

| Column | Type | Purpose |
|--------|------|---------|
| `Id` | INT | Primary key |
| `UserId` | INT | Foreign key to Users |
| `Field` | VARCHAR(100) | Academic field (CS, Biology, etc.) |
| `Year` | VARCHAR(50) | Year/Grade level |
| `FavSubject` | VARCHAR(100) | Favorite subject |
| `WeakSubject` | VARCHAR(100) | Subject needing improvement |
| `LearnStyle` | VARCHAR(50) | Preferred learning style |
| `AnswerStyle` | VARCHAR(50) | Preferred answer format |
| `IsProfileComplete` | TINYINT | Onboarding completion flag |
| `CreatedAt` | DATETIME | Profile creation timestamp |

#### **3. Conversations Table**
Stores all chat messages (user and AI).

```sql
CREATE TABLE Conversations (
	Id INT AUTO_INCREMENT PRIMARY KEY,
	UserId INT NOT NULL,
	Role VARCHAR(20) NOT NULL,
	Message LONGTEXT NOT NULL,
	SessionId VARCHAR(50) NOT NULL,
	CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
	INDEX idx_conversations_userid (UserId),
	INDEX idx_conversations_sessionid (SessionId)
)
```

| Column | Type | Purpose |
|--------|------|---------|
| `Id` | INT | Primary key |
| `UserId` | INT | Foreign key to Users |
| `Role` | VARCHAR(20) | "user" or "model" |
| `Message` | LONGTEXT | Message content |
| `SessionId` | VARCHAR(50) | Chat session identifier |
| `CreatedAt` | DATETIME | Message timestamp |

**Indices**:
- `idx_conversations_userid`: For fast user message retrieval
- `idx_conversations_sessionid`: For fast session message retrieval

#### **4. QuizAttempts Table**
Stores quiz attempt history and scores.

```sql
CREATE TABLE QuizAttempts (
	Id INT AUTO_INCREMENT PRIMARY KEY,
	UserId INT NOT NULL,
	SessionId VARCHAR(50) NOT NULL,
	Topic VARCHAR(200),
	TotalQ INT DEFAULT 0,
	Correct INT DEFAULT 0,
	Score DECIMAL(5,2),
	TakenAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
	INDEX idx_quiz_userid (UserId)
)
```

| Column | Type | Purpose |
|--------|------|---------|
| `Id` | INT | Primary key |
| `UserId` | INT | Foreign key to Users |
| `SessionId` | VARCHAR(50) | Unique quiz session ID |
| `Topic` | VARCHAR(200) | Quiz topic |
| `TotalQ` | INT | Total questions in quiz |
| `Correct` | INT | Number of correct answers |
| `Score` | DECIMAL(5,2) | Percentage score (0-100) |
| `TakenAt` | DATETIME | Quiz attempt timestamp |

**Indices**:
- `idx_quiz_userid`: For fast user quiz retrieval

---

## 🔐 Authentication System

### Overview
The authentication system uses secure password hashing with PBKDF2 algorithm combined with random salt generation.

### Flow Diagram
```
User Registration
	↓
Input: Email, Password, Full Name
	↓
Generate Random Salt
	↓
Hash Password with Salt (PBKDF2)
	↓
Store User in Database
	↓
User Login
	↓
Retrieve User by Email
	↓
Verify Password Hash
	↓
Create Session (HttpContext)
	↓
Check Profile Completion
	↓
Redirect to Onboarding or Chat
```

### Key Files
- **AuthenticationService.cs**: Password hashing/verification logic
- **AccountController.cs**: Login/Register/Logout actions
- **User.cs**: User model

### Implementation Details

#### Registration Process
```csharp
1. User provides email, password, full name
2. GenerateHash() creates PBKDF2 hash with random salt
3. User inserted into database with hashed credentials
4. Automatic redirect to onboarding
```

#### Login Process
```csharp
1. User provides email and password
2. GetUserByEmail() retrieves user record
3. VerifyPassword() compares provided password with stored hash
4. If valid:
   - Create session with UserId, UserEmail, UserName
   - Check StudentProfile completion
   - Redirect to onboarding or chat
5. If invalid:
   - Display error message
```

#### Password Hashing Algorithm
- **Algorithm**: PBKDF2 (Password-Based Key Derivation Function 2)
- **Iterations**: 10,000
- **Hash Size**: 256 bits
- **Salt**: Random, 16 bytes
- **Storage**: Base64 encoded for database storage

### Security Features
✅ **Salted Hashing**: Each password has unique salt  
✅ **PBKDF2 Algorithm**: Industry-standard key derivation  
✅ **Session-based**: Secure HTTP-only cookies  
✅ **Password Verification**: Time-constant comparison  
✅ **Email Uniqueness**: Prevents duplicate accounts  

---

## 💬 Chat System

### Overview
The chat system provides real-time AI-powered tutoring with persistent conversation history.

### Features
- **Multi-session Support**: Create multiple concurrent chat sessions
- **Conversation Persistence**: All messages saved to database
- **Session History**: View and continue previous conversations
- **AI Integration**: Google Gemini API for responses
- **Full-screen Interface**: Immersive chat experience
- **Message Organization**: Sessions organized by timestamp

### Flow Diagram
```
User Accesses Chat
	↓
Create/Load Session (Unique SessionId)
	↓
Display Previous Messages (from Conversations table)
	↓
User Inputs Message
	↓
Save User Message to Database
	↓
Build Conversation History (for context)
	↓
Call Gemini API with Message + History
	↓
Save AI Response to Database
	↓
Display Response in UI
	↓
Auto-scroll to Latest Message
	↓
Ready for Next Message
```

### Key Components

#### ChatController.cs
```csharp
public IActionResult Index(string sessionId)
{
	// Load/create session
	// Fetch conversation history
	// Display chat interface
}

[HttpPost]
public async Task<IActionResult> SendMessage(string sessionId, string message)
{
	// Save user message
	// Get conversation history
	// Call Gemini API
	// Save AI response
	// Return response to frontend
}
```

#### GeminiService.cs
Handles all Gemini API communications.

```csharp
public async Task<string> GetResponseAsync(string userMessage, 
	List<(string role, string message)> conversationHistory)
{
	// Build request with system instruction
	// Include conversation history for context
	// Call Gemini v1beta API
	// Parse and return response
}
```

### Chat Features

#### Session Management
- **New Chat**: Generate new unique SessionId
- **Session History**: View all sessions with timestamps
- **Switch Sessions**: Click on session to continue conversation
- **Message Count**: Track conversation length

#### Message Storage
```
User Message:
{
	UserId: 1,
	Role: "user",
	Message: "Explain photosynthesis",
	SessionId: "abc-123-def-456",
	CreatedAt: 2024-01-15 10:30:00
}

AI Response:
{
	UserId: 1,
	Role: "model",
	Message: "Photosynthesis is the process...",
	SessionId: "abc-123-def-456",
	CreatedAt: 2024-01-15 10:30:05
}
```

#### Conversation History
- Fetched from Conversations table for selected SessionId
- Ordered chronologically (oldest first)
- Used to provide context to Gemini API
- Allows multi-turn conversations

### Database Queries

#### Get Session Conversations
```sql
SELECT * FROM Conversations 
WHERE SessionId = @SessionId 
ORDER BY CreatedAt ASC
```

#### Get User Sessions
```sql
SELECT DISTINCT SessionId, COUNT(*) as MessageCount
FROM Conversations 
WHERE UserId = @UserId 
GROUP BY SessionId 
ORDER BY MAX(CreatedAt) DESC
```

#### Save Conversation
```sql
INSERT INTO Conversations (UserId, Role, Message, SessionId, CreatedAt)
VALUES (@UserId, @Role, @Message, @SessionId, @CreatedAt)
```

### Gemini API Integration

#### System Instruction
```
"You are an AI Study Assistant designed exclusively to help students 
with academic and educational topics.

Rules:
1. ONLY answer questions related to studying, academics, education
2. For non-academic questions, politely decline
3. Always be encouraging and supportive
4. Provide clear, well-structured answers with examples"
```

#### API Endpoint
- **URL**: `https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent`
- **Method**: POST
- **Authentication**: API key in query parameter

#### Request Structure
```json
{
  "systemInstruction": {
	"parts": [{ "text": "System prompt..." }]
  },
  "contents": [
	{
	  "role": "user",
	  "parts": [{ "text": "Previous user message" }]
	},
	{
	  "role": "model",
	  "parts": [{ "text": "Previous AI response" }]
	},
	{
	  "role": "user",
	  "parts": [{ "text": "Current user message" }]
	}
  ],
  "generationConfig": {
	"temperature": 0.7,
	"maxOutputTokens": 2048
  }
}
```

#### Response Structure
```json
{
  "candidates": [
	{
	  "content": {
		"parts": [
		  {
			"text": "AI response text..."
		  }
		]
	  }
	}
  ]
}
```

### UI Components

#### Chat Interface (Views/Chat/Index.cshtml)
- **Sidebar** (280px width):
  - Header: "Study AI"
  - Navigation: New Chat, Chat History, Quizzes, Logout
  - Recent Chats: List of previous sessions

- **Main Chat Area** (Flexible):
  - Header: Chat Session title
  - Messages: User (blue, right-aligned) and AI (white, left-aligned)
  - Input Area: Text input with Send button
  - Auto-scroll to latest message

#### Full-screen Layout
- `height: 100vh` - Full viewport height
- `width: 100%` - Full viewport width
- `display: flex` - Flexbox for layout
- Sidebar and chat area use remaining space

### Error Handling
- **API Timeout**: 60-second timeout with user-friendly message
- **Network Error**: Displays error in chat bubble
- **Empty Message**: Client-side validation prevents empty messages
- **Session Errors**: Graceful fallback with error messages

---

## 📝 Quiz System

### Overview
AI-powered quiz generation with automatic grading and score tracking.

### Features
- **AI Quiz Generation**: Gemini creates questions in JSON format
- **Multiple Difficulty Levels**: Beginner, Intermediate, Advanced
- **Customizable Topics**: Any academic subject
- **Variable Question Count**: 3-20 questions per quiz
- **Automatic Grading**: Instant score calculation
- **Quiz History**: Track all attempts with scores
- **Full-screen Interface**: Immersive quiz experience

### Flow Diagram
```
User Selects "Create Quiz"
	↓
Enter: Topic, Difficulty, Number of Questions
	↓
Call Gemini API with Prompt
	↓
Gemini Generates Quiz JSON
	↓
Parse and Validate JSON
	↓
Store in Session
	↓
Display Quiz Interface
	↓
User Answers All Questions
	↓
Submit Quiz
	↓
Compare with AnswerIndex
	↓
Calculate Score
	↓
Save QuizAttempt to Database
	↓
Display Results
	↓
Redirect to Quiz History
```

### Key Components

#### QuizController.cs
```csharp
[HttpPost]
public async Task<IActionResult> Create(string topic, string difficulty, int numQuestions)
{
	// Build Gemini prompt
	// Call Gemini API
	// Validate JSON response
	// Store in session
	// Redirect to Take
}

[HttpPost]
public IActionResult Submit(IFormCollection form)
{
	// Deserialize quiz from session
	// Compare user answers with AnswerIndex
	// Calculate score
	// Save QuizAttempt to database
	// Redirect to history
}
```

### Quiz Generation

#### Gemini Prompt Template
```
Create a multiple-choice quiz about '{topic}' 
with {numQuestions} questions at a {difficulty} difficulty level.

Format the response ONLY as a JSON array where each object has:
- "Question" (string)
- "Options" (array of exactly 4 strings)
- "AnswerIndex" (integer 0-3, correct answer index)

Do not include markdown blocks or any other text.
```

#### Example Generated Response
```json
[
  {
	"Question": "What is photosynthesis?",
	"Options": [
	  "Process of making food from sunlight",
	  "Process of cellular respiration",
	  "Process of fermentation",
	  "Process of decomposition"
	],
	"AnswerIndex": 0
  },
  {
	"Question": "What is the primary product of photosynthesis?",
	"Options": [
	  "Carbon dioxide",
	  "Glucose",
	  "Water",
	  "Nitrogen"
	],
	"AnswerIndex": 1
  }
]
```

### Quiz Data Flow

#### Question Data Model
```csharp
private class QuestionData
{
	public string Question { get; set; }
	public List<string> Options { get; set; }
	public int AnswerIndex { get; set; }  // Correct answer (0-3)
}
```

#### Quiz Attempt Model
```csharp
public class QuizAttempt
{
	public int Id { get; set; }
	public int UserId { get; set; }
	public string SessionId { get; set; }  // Unique quiz ID
	public string Topic { get; set; }       // Quiz topic
	public int TotalQ { get; set; }         // Total questions
	public int Correct { get; set; }        // Correct answers
	public decimal Score { get; set; }      // Percentage (0-100)
	public DateTime TakenAt { get; set; }   // Attempt timestamp
}
```

### Evaluation Process

#### Answer Comparison
```csharp
// User selects answer index (0-3)
// Compare with AnswerIndex from quiz JSON
if (userAnswerIndex == question.AnswerIndex)
{
	correctAnswers++;
}
```

#### Score Calculation
```csharp
decimal scorePercentage = (correctAnswers / totalQuestions) * 100;
// Example: 4/5 questions correct = 80%
```

#### Database Storage
```sql
INSERT INTO QuizAttempts 
(UserId, SessionId, Topic, TotalQ, Correct, Score, TakenAt)
VALUES 
(@UserId, @SessionId, @Topic, @TotalQ, @Correct, @Score, @TakenAt)
```

### UI Components

#### Quiz Create Page (Views/Quiz/Create.cshtml)
- **Form Fields**:
  - Topic input (text)
  - Difficulty select (Beginner, Intermediate, Advanced)
  - Number of Questions (3-20)
  - Generate button

- **Validation**:
  - Client-side: All fields required
  - Server-side: Input validation
  - JSON validation before displaying

#### Quiz Take Page (Views/Quiz/Take.cshtml)
- **Full-screen Layout**:
  - Back link at top
  - Quiz title
  - Scrollable questions area (centered, max-width 800px)
  - Each question as card with radio options
  - Submit button at bottom

- **Features**:
  - Question progress indicator (Question X of Y)
  - Radio button selection
  - Required field validation
  - Scrolling for long quizzes

#### Quiz History Page (Views/Quiz/Index.cshtml)
- Display all quiz attempts
- Show topic, date, score
- Filter/sort options
- Delete attempt option

### Error Handling

#### JSON Parsing Errors
```csharp
try
{
	var questions = JsonConvert.DeserializeObject<List<QuestionData>>(json);
	if (questions == null || questions.Count == 0)
	{
		ViewBag.Error = "No questions generated";
		return View();
	}
}
catch (JsonException ex)
{
	ViewBag.Error = $"Failed to parse quiz: {ex.Message}";
	return View();
}
```

#### API Errors
```csharp
if (aiResponse.StartsWith("Error"))
{
	ViewBag.Error = aiResponse;
	return View();
}
```

### Session-Based Storage
- Quiz JSON stored in `HttpContext.Session`
- Key: `CurrentQuizJson`
- Key: `CurrentQuizTopic`
- Cleared after submission

### Difficulty Levels

| Level | Description |
|-------|-------------|
| **Beginner** | Basic concepts and definitions |
| **Intermediate** | Understanding and application |
| **Advanced** | Analysis, synthesis, evaluation |

---

## 🚀 Setup & Installation

### Prerequisites
- **.NET 10.0 SDK** or higher
- **MySQL Server 8.0** or higher
- **Visual Studio 2022+** or VS Code
- **Git** (for version control)

### Step 1: Clone Repository
```bash
git clone <repository-url>
cd Final_ASPNet
```

### Step 2: Install Dependencies
```bash
dotnet restore
```

### Step 3: Update Database Configuration
Edit `Models/DatabaseHelper.cs`:
```csharp
private readonly string _connectionStringServerOnly = 
	"Server=YOUR_SERVER;Uid=YOUR_USERNAME;Pwd=YOUR_PASSWORD;";
private readonly string _connectionString = 
	"Server=YOUR_SERVER;Database=chatbot_db;Uid=YOUR_USERNAME;Pwd=YOUR_PASSWORD;";
```

### Step 4: Configure Gemini API Key
Edit `appsettings.Development.json`:
```json
{
  "GeminiApiKey": "YOUR_GEMINI_API_KEY"
}
```

### Step 5: Initialize Database
```bash
dotnet run
# Navigate to any login page to trigger InitializeDatabase()
```

### Step 6: Run Application
```bash
dotnet run
```

Visit: `https://localhost:7122` (or as configured)

---

## ⚙️ Configuration

### appsettings.json
```json
{
  "Logging": {
	"LogLevel": {
	  "Default": "Information",
	  "Microsoft.AspNetCore": "Warning"
	}
  },
  "AllowedHosts": "*",
  "GeminiApiKey": "YOUR_API_KEY_HERE"
}
```

### appsettings.Development.json
```json
{
  "Logging": {
	"LogLevel": {
	  "Default": "Information",
	  "Microsoft.AspNetCore": "Warning"
	}
  },
  "GeminiApiKey": "YOUR_API_KEY_HERE"
}
```

### Session Configuration (Program.cs)
```csharp
builder.Services.AddSession(options => {
	options.IdleTimeout = TimeSpan.FromMinutes(60);  // Session timeout
	options.Cookie.HttpOnly = true;                   // Secure cookies
	options.Cookie.IsEssential = true;               // Always enable
});
```

### Connection Strings
Located in `Models/DatabaseHelper.cs`:
- **Server-only**: For creating database
- **With database**: For normal operations

---

## 🔌 API Integration

### Google Gemini API

#### Obtaining API Key
1. Visit [Google AI Studio](https://ai.google.dev)
2. Click "Get API Key"
3. Create new API key
4. Copy key to `appsettings.Development.json`

#### API Details
- **Model**: `gemini-2.5-flash`
- **Endpoint**: `https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent`
- **Temperature**: 0.7 (balanced creativity)
- **Max Tokens**: 2048

#### Rate Limits
- Check Google AI documentation for current limits
- Recommended: Implement retry logic for robustness

#### Error Responses
```csharp
// API returns errors starting with "Error:"
if (response.StartsWith("Error"))
{
	// Handle error
	return error_view;
}
```

---

## 📂 Project Structure

```
Final_ASPNet/
├── Controllers/
│   ├── AccountController.cs      # Authentication
│   ├── ChatController.cs         # Chat messaging
│   ├── QuizController.cs         # Quiz management
│   └── HomeController.cs         # Routing
│
├── Services/
│   ├── AuthenticationService.cs  # Password hashing/verification
│   └── GeminiService.cs          # AI API integration
│
├── Models/
│   ├── User.cs                   # User entity
│   ├── Conversation.cs           # Chat message entity
│   ├── Session.cs                # Chat session entity
│   ├── StudentProfile.cs         # User preferences
│   ├── Quiz.cs                   # Quiz entity
│   ├── QuizAttempt.cs           # Quiz attempt entity
│   └── DatabaseHelper.cs         # Data access layer
│
├── Views/
│   ├── Account/
│   │   ├── Login.cshtml         # Login page
│   │   ├── Register.cshtml      # Registration page
│   │   └── Onboarding.cshtml    # Student profile setup
│   │
│   ├── Chat/
│   │   ├── Index.cshtml         # Chat interface
│   │   └── History.cshtml       # Session history
│   │
│   └── Quiz/
│       ├── Create.cshtml        # Quiz generation form
│       ├── Take.cshtml          # Quiz interface
│       └── Index.cshtml         # Quiz history
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/                      # Third-party libraries
│
├── Properties/
│   └── launchSettings.json       # Launch configuration
│
├── Program.cs                    # Application startup
├── appsettings.json             # Configuration
├── appsettings.Development.json # Dev configuration
├── Final_ASPNet.csproj          # Project file
└── .gitignore                    # Git ignore rules
```

---

## 🔑 Key Components

### Controllers

#### **AccountController.cs**
- `Login()` - User authentication
- `Register()` - New user registration
- `Onboarding()` - Student profile setup
- `Logout()` - Session termination

#### **ChatController.cs**
- `Index()` - Load/display chat interface
- `SendMessage()` - Process user message and get AI response
- `History()` - Show chat history

#### **QuizController.cs**
- `Create()` - Display quiz form
- `Create()` (POST) - Generate quiz using Gemini
- `Take()` - Display quiz interface
- `Submit()` - Grade and save quiz attempt

### Services

#### **AuthenticationService.cs**
- `GenerateHash()` - Create PBKDF2 password hash with salt
- `VerifyPassword()` - Compare passwords securely
- `Login()` - Authenticate user

#### **GeminiService.cs**
- `GetResponseAsync()` - Send request to Gemini API
- `BuildRequest()` - Construct API request
- `ParseResponse()` - Extract text from API response

### Models & Data Access

#### **DatabaseHelper.cs**
Key methods:
- `InitializeDatabase()` - Create tables
- `InsertUser()`, `GetUserByEmail()` - User management
- `InsertConversation()`, `GetSessionConversations()` - Chat data
- `InsertStudentProfile()`, `GetStudentProfile()` - Profile data
- `InsertQuizAttempt()`, `GetQuizAttemptsByUser()` - Quiz data

---

## 📖 Usage Guide

### 1. Registration & Login

#### Register
1. Navigate to `/Account/Register`
2. Enter email, full name, password
3. Click "Register"
4. Auto-redirect to onboarding

#### Login
1. Navigate to `/Account/Login`
2. Enter email and password
3. Click "Login"
4. If profile incomplete → Onboarding
5. If profile complete → Chat interface

### 2. Student Onboarding

1. **Academic Field**: Select your field of study
2. **Year/Level**: Choose current year or grade
3. **Favorite Subject**: Preferred subject
4. **Weak Subject**: Subject needing improvement
5. **Learning Style**: 
   - Visual (diagrams, charts)
   - Auditory (explanations, discussions)
   - Reading/Writing (text, documents)
   - Kinesthetic (hands-on, examples)
6. **Answer Style**:
   - Detailed (comprehensive explanations)
   - Concise (brief answers)
   - With Examples (practical examples)
   - Step-by-step (detailed steps)
7. Click "Complete Profile"

### 3. Chat Sessions

#### Start New Chat
1. Click "+ New Chat"
2. Type your question
3. Click "Send"
4. Wait for AI response
5. Continue conversation

#### Continue Old Chat
1. View "Recent Chats" in sidebar
2. Click on any previous chat
3. Continue the conversation
4. Full history is loaded

#### Chat Features
- **Code Support**: Send and receive code snippets
- **Formatting**: Supports markdown formatting
- **Multi-turn**: Full context from conversation history

### 4. Quiz Generation

#### Generate Quiz
1. Click "Quizzes"
2. Click "Generate a Quiz"
3. **Enter**:
   - Topic (e.g., "Photosynthesis")
   - Difficulty (Beginner/Intermediate/Advanced)
   - Number of Questions (3-20)
4. Click "Generate Quiz"
5. Wait for AI generation (~5 seconds)

#### Take Quiz
1. Read each question carefully
2. Select one answer per question
3. Progress shown as "Question X of Y"
4. Click "Submit Quiz" when done

#### View Results
1. Score displayed as percentage
2. Number of correct answers shown
3. Quiz saved to history

### 5. Quiz History

#### View History
1. Click "Quizzes"
2. See all quiz attempts
3. View topic, date, score
4. Click to see details
5. Option to retake or delete

---

## 🐛 Troubleshooting

### Issue: Database Connection Failed
```
Error: Cannot connect to MySQL
```
**Solution**: 
- Check MySQL server is running
- Verify connection string credentials
- Ensure database name is correct

### Issue: Gemini API Key Error
```
Error: API key is not configured
```
**Solution**:
- Verify API key in appsettings.Development.json
- Check API key is valid and active
- Ensure key has proper permissions

### Issue: Quiz Generation Returns No Questions
```
Error: Quiz generation returned no questions
```
**Solution**:
- Check internet connection
- Verify Gemini API is accessible
- Check API rate limits
- Retry quiz generation

### Issue: Session Timeout
```
Logged out unexpectedly
```
**Solution**:
- Session timeout: 60 minutes (configurable in Program.cs)
- Login again to continue
- Increase timeout in configuration if needed

---

## 📊 Analytics & Tracking

### Chat Analytics
- **Tracked**: Session count, message count, topics discussed
- **Stored**: Conversations table with timestamps
- **Query**: Group by SessionId to get session stats

### Quiz Analytics
- **Tracked**: Quiz attempts, scores, topic, difficulty
- **Stored**: QuizAttempts table
- **Query**: Filter by UserId and date range

### Example Queries

#### Top Performing Topics
```sql
SELECT Topic, AVG(Score) as AvgScore, COUNT(*) as Attempts
FROM QuizAttempts
WHERE UserId = 1
GROUP BY Topic
ORDER BY AvgScore DESC
```

#### Recent Activity
```sql
SELECT COUNT(*) as ChatMessages
FROM Conversations
WHERE UserId = 1 AND CreatedAt > DATE_SUB(NOW(), INTERVAL 7 DAY)
```

---

## 🔒 Security Best Practices

✅ **Password Security**
- PBKDF2 hashing with 10,000 iterations
- Random salt generation (16 bytes)
- Time-constant comparison

✅ **Session Security**
- HTTP-only cookies
- Session timeout (60 minutes)
- UserId validation on every request

✅ **Data Protection**
- Parameterized SQL queries (prevent injection)
- Input validation on all forms
- HTTPS in production

✅ **API Security**
- API key in configuration (not hardcoded)
- Environment-specific settings
- Rate limiting (configure as needed)

---

## 🚀 Deployment

### Development
```bash
dotnet run
# Runs on https://localhost:7122
```

### Production
```bash
dotnet publish -c Release
cd bin/Release/net10.0/publish
dotnet Final_ASPNet.dll
```

### Environment Variables
- Set `ASPNETCORE_ENVIRONMENT=Production`
- Update `appsettings.Production.json` with production values
- Use secure key management for API keys

---

## 📝 File Changes & Bug Fixes

### Recent Fixes (v1.0.1)
- ✅ Fixed quiz generation JSON validation
- ✅ Added error handling for Gemini API failures
- ✅ Implemented full-screen layout for chat and quiz
- ✅ Added debug logging for troubleshooting

### UI/UX Improvements
- ✅ Full-screen chat and quiz interfaces
- ✅ Responsive design for all devices
- ✅ Improved error messages
- ✅ Better session organization

---

## 📚 References

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core)
- [Google Generative AI Docs](https://ai.google.dev/docs)
- [MySQL Documentation](https://dev.mysql.com/doc/)
- [C# Best Practices](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals)

---

## 📄 License

This project is private and intended for educational purposes.

---

## 👥 Support

For issues, questions, or suggestions:
1. Check the Troubleshooting section
2. Review error messages and logs
3. Check database connection
4. Verify API credentials

---

## 🎉 Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0.1 | Jan 2024 | Bug fixes, full-screen layout |
| 1.0.0 | Jan 2024 | Initial release |

---

**Last Updated**: January 2024
**Status**: Production Ready ✅
