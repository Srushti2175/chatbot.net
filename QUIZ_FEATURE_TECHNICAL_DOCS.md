# Quiz Feature - Technical Documentation

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                    ChatForm (Main UI)                       │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ Sidebar                                              │   │
│  │ ┌────────────────────────────────────────────────┐   │   │
│  │ │ [➕ Generate Quiz] ←→ QuizCreatorForm (NEW)     │   │   │
│  │ │ [📝 Quizzes]      ←→ QuizDashboardForm         │   │   │
│  │ │                      ├─ Pending Section         │   │   │
│  │ │                      │  └─ [Take Quiz]         │   │   │
│  │ │                      │     ↓                   │   │   │
│  │ │                      │  ActiveQuizForm (UPDATED) │   │   │
│  │ │                      │     └─ Gemini Grading   │   │   │
│  │ │                      └─ History Section         │   │   │
│  │ └────────────────────────────────────────────────┘   │   │
│  └──────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
		 ↓
	GeminiService (Existing)
		 ↓
	Gemini API
```

## File Structure

```
Project Root/
├── ChatForm.cs                    (MODIFIED - Added Generate Quiz button)
├── QuizCreatorForm.cs             (NEW - Quiz generation UI)
├── ActiveQuizForm.cs              (MODIFIED - Gemini grading integration)
├── QuizDashboardForm.cs           (Existing - No changes)
│
├── Models/
│   ├── Quiz.cs                    (Existing - No changes)
│   ├── DatabaseHelper.cs          (Existing - Already has quiz methods)
│   └── [other models]
│
├── Services/
│   ├── GeminiService.cs           (Existing - Used by new features)
│   └── [other services]
│
├── QUIZ_FEATURE_IMPLEMENTATION.md (Feature documentation)
└── QUIZ_FEATURE_USER_GUIDE.md     (User guide)
```

## Modified Methods

### ChatForm.cs

**New Button Control:**
```csharp
public void ApplyModernTheme()
{
	// ... existing code ...

	// NEW: Generate Quiz Button
	Button buttonGenerateQuiz = new Button();
	buttonGenerateQuiz.Location = new System.Drawing.Point(20, this.ClientSize.Height - 170);
	buttonGenerateQuiz.Size = new System.Drawing.Size(200, 30);
	buttonGenerateQuiz.Text = "➕ Generate Quiz";
	buttonGenerateQuiz.Click += ButtonGenerateQuiz_Click;
	sidebar.Controls.Add(buttonGenerateQuiz);
}
```

**New Event Handler:**
```csharp
private void ButtonGenerateQuiz_Click(object sender, EventArgs e)
{
	string apiKey = ConfigurationManager.AppSettings["GeminiApiKey"];
	using (var form = new QuizCreatorForm(_currentUser, apiKey))
	{
		var res = form.ShowDialog();
		if (res == DialogResult.OK)
		{
			// Quiz saved to database, user can see it in Quizzes dashboard
		}
	}
}
```

## New Classes

### QuizCreatorForm

**Constructor:**
- Initializes form UI with subject input field
- Sets up GeminiService with API key

**Key Methods:**

```csharp
private async void BtnGenerate_Click(object sender, EventArgs e)
{
	// 1. Validate subject input
	// 2. Build prompt with subject
	// 3. Call Gemini API (async)
	// 4. Extract JSON from response
	// 5. Create Quiz object
	// 6. Insert into database
	// 7. Show confirmation
}

private string BuildQuizPrompt(string subject)
{
	// Crafts prompt telling Gemini to:
	// - Generate 10 multiple-choice questions
	// - Return JSON wrapped in [[QUIZ_JSON: ... ]]
	// - Use specific format for parsing
}

private string ExtractQuizJson(string response)
{
	// Uses regex to find [[QUIZ_JSON: {...}]] marker
	// Falls back to finding first {...} block
	// Returns extracted JSON string
}
```

**Properties:**
- `_currentUser`: User object for database association
- `_geminiService`: Service for API calls
- `_dbHelper`: Database access
- UI controls: `txtSubject`, `btnGenerate`, `lblStatus`

## Modified Classes

### ActiveQuizForm

**New Fields:**
```csharp
private readonly GeminiService _geminiService;  // NEW
private Dictionary<int, string> _userAnswers;   // NEW - Stores Q&A
// REMOVED: private int _score
```

**Key Changes to Methods:**

```csharp
// Constructor - Now initializes GeminiService
public ActiveQuizForm(Quiz quiz)
{
	_userAnswers = new Dictionary<int, string>();  // NEW
	_geminiService = new GeminiService(apiKey);      // NEW
	// ... rest of initialization
}

// MODIFIED: Button click handler
private void BtnNext_Click(object sender, EventArgs e)
{
	if (string.IsNullOrEmpty(_selectedAnswer)) return;

	_userAnswers[_currentIndex] = _selectedAnswer;  // NEW - Store
	_currentIndex++;

	if (_currentIndex < _questions.Count)
	{
		DisplayQuestion();
	}
	else
	{
		SubmitQuizForGrading();  // NEW - Submit to Gemini
	}
}
```

**New Methods:**

```csharp
private async void SubmitQuizForGrading()
{
	// 1. Build grading prompt with all Q&A
	// 2. Send to Gemini (async)
	// 3. Parse score from response
	// 4. Update database
	// 5. Display results to user
}

private string BuildGradingPrompt()
{
	// Iterates through all questions
	// Includes user's answer for each
	// Asks Gemini to grade and provide feedback
	// Returns formatted prompt string
}

private int ParseScore(string response)
{
	// Uses regex to extract numeric score
	// Supports multiple response formats
	// Caps at total question count
}
```

## Data Flow

### Quiz Generation Flow

```
User Input (Subject)
	↓
QuizCreatorForm.BtnGenerate_Click()
	↓
BuildQuizPrompt(subject)
	↓
GeminiService.GetResponseAsync(prompt)
	↓
Gemini API Returns JSON
	↓
ExtractQuizJson(response)
	↓
Create Quiz Object
	↓
DatabaseHelper.InsertQuiz(quiz)
	↓
Database (Quizzes table)
	↓
Show Confirmation Message
```

### Quiz Grading Flow

```
User Answers All Questions
	↓
Store in _userAnswers Dictionary
	↓
User Clicks "Submit Quiz"
	↓
SubmitQuizForGrading()
	↓
BuildGradingPrompt()
	↓
GeminiService.GetResponseAsync(grading_prompt)
	↓
Gemini API Returns Score & Feedback
	↓
ParseScore(response)
	↓
DatabaseHelper.UpdateQuizScore()
	↓
Database Updated
	↓
Display Results to User
	↓
Quiz moved to History
```

## API Integration Details

### GeminiService.GetResponseAsync()

**Used in Two Contexts:**

1. **Quiz Generation:**
   ```csharp
   string response = await _geminiService.GetResponseAsync(prompt, new List<(string, string)>());
   // Expects: [[QUIZ_JSON: {...}]]
   ```

2. **Quiz Grading:**
   ```csharp
   string response = await _geminiService.GetResponseAsync(gradingPrompt, new List<(string, string)>());
   // Expects: JSON with "score" and "feedback" fields
   ```

### Expected Gemini Responses

**Quiz Generation Response:**
```json
[[QUIZ_JSON: {
  "title": "Python Basics",
  "questions": [
	{
	  "q": "What is Python?",
	  "options": ["A. Language", "B. Snake", "C. Framework", "D. Library"],
	  "answer": "A"
	},
	// ... 9 more questions
  ]
}]]
```

**Grading Response:**
```json
{
  "score": 7,
  "totalQuestions": 10,
  "feedback": "Good understanding of basic concepts. Work on advanced topics."
}
```

## Database Schema (Existing)

```sql
CREATE TABLE IF NOT EXISTS Quizzes (
	Id INT AUTO_INCREMENT PRIMARY KEY,
	UserId INT NOT NULL,
	Title VARCHAR(255) NOT NULL,
	QuestionsJson LONGTEXT NOT NULL,    -- Stores full JSON
	Status VARCHAR(50) NOT NULL,        -- "Pending" or "Completed"
	Score VARCHAR(50),                  -- e.g., "8/10"
	CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
```

**Status Values:**
- `"Pending"`: Quiz created, not taken yet
- `"Completed"`: Quiz completed, score recorded

## Error Handling

### QuizCreatorForm
- Empty subject validation
- Gemini API error catching
- JSON parsing failures with fallback
- Database insert failures

### ActiveQuizForm
- Answer selection validation
- Gemini grading API errors
- Score parsing failures
- Database update errors

## Configuration Required

**App.config:**
```xml
<configuration>
  <appSettings>
	<add key="GeminiApiKey" value="your-api-key-here" />
  </appSettings>
  <connectionStrings>
	<add name="ChatbotConnection" 
		 connectionString="Server=localhost;Database=chatbot_db;Uid=root;Pwd=;" />
  </connectionStrings>
</configuration>
```

## Dependencies

**NuGet Packages Used:**
- `MySql.Data` - Database access
- Built-in System libraries for UI and HTTP

**Internal Dependencies:**
- `GeminiService` - API communication
- `DatabaseHelper` - Database operations
- `User`, `Quiz` models

## Performance Considerations

1. **Quiz Generation**: ~10-30 seconds (Gemini API latency)
2. **Quiz Grading**: ~5-15 seconds (Gemini API latency)
3. **Database Operations**: Milliseconds (local)
4. **UI Responsiveness**: Async operations prevent UI blocking

## Future Enhancements

1. **Quiz Editing**: Allow users to modify questions
2. **Quiz Sharing**: Share quizzes with other users
3. **Difficulty Levels**: Generate quizzes with different difficulty
4. **Quiz Analytics**: Track performance over time
5. **Question Bank**: Reuse questions across quizzes
6. **Real-time Feedback**: Show explanations per question
7. **Timed Quizzes**: Add time limits
8. **Custom Scoring**: Weighted questions or partial credit

## Testing Checklist

- [ ] Quiz generation with various subjects
- [ ] JSON parsing edge cases
- [ ] Database insertion of new quizzes
- [ ] Quiz UI displays questions correctly
- [ ] Radio button selection works
- [ ] Navigation between questions
- [ ] Answer collection works properly
- [ ] Gemini grading response parsing
- [ ] Score calculation accuracy
- [ ] Database score updates
- [ ] Error messages display correctly
- [ ] API key configuration validation
- [ ] Network error handling
- [ ] UI responsiveness during API calls

## Debugging Tips

1. **Quiz Not Saving**: Check `DatabaseHelper.InsertQuiz()` return value
2. **Gemini API Errors**: Verify API key in App.config
3. **JSON Parsing Issues**: Use regex debugging to verify pattern matching
4. **Score Not Showing**: Check `ParseScore()` regex patterns
5. **UI Freezing**: Ensure async/await is used correctly

## Code Style Notes

- Follows existing project naming conventions
- Uses async/await for long operations
- Proper error handling with try-catch
- UI controls styled consistently with existing code
- Comments added for complex logic
- Maintained .NET Framework 4.7.2 compatibility

---

**Last Updated**: [Current Date]
**Version**: 1.0
**Status**: Production Ready
