# Quiz System - Visual Architecture & Flowcharts

## 1. System Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                          STUDENT COPILOT                        │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  ┌──────────────────┐        ┌──────────────────┐             │
│  │   ChatForm       │        │    Sidebar       │             │
│  │                  │        ├──────────────────┤             │
│  │  Main Chat UI    │        │ ➕ Generate Quiz │ ────────┐  │
│  │                  │        │ 📝 Quizzes      │         │  │
│  │                  │        │ Full History    │         │  │
│  │                  │        │ Logout          │         │  │
│  └──────────────────┘        └──────────────────┘         │  │
│                                                             │  │
└─────────────────────────────────────────────────────────────│──┘
															  │
															  ▼
						  ┌─────────────────────┐
						  │ QuizCreatorForm     │
						  ├─────────────────────┤
						  │ Input: Subject      │
						  │ Button: Generate    │
						  │ Status: Progress    │
						  └──────────┬──────────┘
									 │
									 ▼
						  ┌─────────────────────┐
						  │ GeminiService       │
						  │ (Generate Quiz)     │
						  └──────────┬──────────┘
									 │
					┌────────────────┴────────────────┐
					│   Gemini API (Cloud)           │
					│   Generate 10 MCQs             │
					└────────────────┬────────────────┘
									 │
									 ▼
						  ┌─────────────────────┐
						  │ Extract JSON        │
						  │ Create Quiz Object  │
						  └──────────┬──────────┘
									 │
									 ▼
						  ┌─────────────────────┐
						  │   DatabaseHelper    │
						  │ INSERT Quiz         │
						  └──────────┬──────────┘
									 │
									 ▼
						  ┌─────────────────────┐
						  │  MySQL Database     │
						  │  Quizzes Table      │
						  │  Status: "Pending"  │
						  └─────────────────────┘
									 △
									 │
						  ┌──────────┴──────────┐
						  │                     │
					┌─────────────────┐  ┌─────────────────┐
					│QuizDashboardForm│  │ ActiveQuizForm  │
					│                 │  │                 │
					│Pending Quizzes: │  │ Display Q       │
					│├─Quiz 1 [Take]  │  │ Radio Options   │
					│├─Quiz 2 [Take]  │  │ Next Button     │
					│                 │  │                 │
					│History & Scores:│  │ Collect Answer  │
					│├─Quiz 3 [8/10]  │  │                 │
					│├─Quiz 4 [9/10]  │  └────────┬────────┘
					└─────────────────┘           │
												  │ (After all Q answered)
												  ▼
									┌─────────────────────────┐
									│ Send to Gemini:         │
									│ All Q&A Pairs           │
									│ Request: Grade & Score  │
									└────────────┬────────────┘
												 │
												 ▼
									┌─────────────────────────┐
									│ Gemini Grading Logic    │
									│ Evaluate Answers        │
									│ Calculate Score         │
									│ Generate Feedback       │
									└────────────┬────────────┘
												 │
												 ▼
									┌─────────────────────────┐
									│ Parse Response:         │
									│ Extract Score           │
									│ Extract Feedback        │
									└────────────┬────────────┘
												 │
												 ▼
									┌─────────────────────────┐
									│ DatabaseHelper          │
									│ UPDATE Quiz Score       │
									│ Status: "Completed"     │
									└────────────┬────────────┘
												 │
												 ▼
									┌─────────────────────────┐
									│ Display Results:        │
									│ Score: 8/10             │
									│ Feedback from Gemini    │
									└─────────────────────────┘
```

---

## 2. Quiz Generation Flow

```
START
  │
  ▼
┌─────────────────────────┐
│ User clicks             │
│ "➕ Generate Quiz"      │
└────────┬────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ QuizCreatorForm Opens   │
│ Display dialog          │
└────────┬────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ User enters subject:    │
│ e.g. "Python"         │
└────────┬────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ User clicks             │
│ "Generate Quiz"         │
└────────┬────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ Validate Input          │
│ Subject not empty?      │
└────────┬────────┬───────┘
		 │        │
		YES       NO (empty)
		 │        │
		 ▼        ▼
		OK    ┌──────────────┐
			 │ Show Error   │
			 │ "Enter Subject"
			 │ Return       │
			 └──────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ Build Gemini Prompt     │
│ "Generate 10 MCQs      │
│  on Python..."          │
└────────┬────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ API Call to Gemini      │
│ (Async, 10-30 seconds) │
└────────┬────────┬───────┘
		 │        │
	  SUCCESS    FAILURE
		 │        │
		 ▼        ▼
	  JSON    ┌──────────────┐
		   │ Show Error:   │
		   │ "API Error"   │
		   │ Return        │
		   └──────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ Extract JSON from       │
│ Response using Regex    │
└────────┬────────┬───────┘
		 │        │
	SUCCESS    FAILURE
		 │        │
		 ▼        ▼
	   JSON  ┌──────────────┐
		   │ Show Error:   │
		   │ "Parse Failed"│
		   │ Return        │
		   └──────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ Create Quiz Object:     │
│ {                       │
│   UserId, Title,        │
│   QuestionsJson, etc    │
│ }                       │
└────────┬────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ Insert into Database    │
│ Quizzes table           │
└────────┬────────┬───────┘
		 │        │
	  SUCCESS    FAILURE
		 │        │
		 ▼        ▼
	   SAVED  ┌──────────────┐
		   │ Show Error:   │
		   │ "DB Error"    │
		   │ Return        │
		   └──────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ Show Confirmation:      │
│ "Quiz Created!          │
│  Go to Quizzes to play" │
└────────┬────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ Close Dialog            │
│ Return to ChatForm      │
└────────┬────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ Quiz visible in         │
│ "📝 Quizzes"            │
│ Status: "Pending"       │
└────────┬────────────────┘
		 │
		 ▼
	   END
```

---

## 3. Quiz Taking & Grading Flow

```
START (User clicks "Take Quiz")
  │
  ▼
┌─────────────────────────┐
│ ActiveQuizForm Opens    │
│ Load quiz from DB       │
│ Parse questions JSON    │
└────────┬────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ Display Question 1      │
│ Show 4 radio buttons    │
│ A, B, C, D options      │
└────────┬────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ User selects answer     │
│ Click radio button      │
└────────┬────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ Click "Next Question"   │
└────────┬────────┬───────┘
		 │        │
	ANSWER?   NO ANSWER
		 │        │
		 ▼        ▼
	STORE   ┌────────────────┐
		   │ Show Error:    │
		   │ "Select Option"│
		   │ Stay on Q1     │
		   └────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ Store Answer in Dict:   │
│ _userAnswers[0]         │
│ = "A. Option text"      │
└────────┬────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ Increment Index         │
│ currentIndex = 1        │
└────────┬────────────────┘
		 │
		 ▼
┌─────────────────────────┐
│ More Questions?         │
│ currentIndex < 10?      │
└────────┬────────┬───────┘
		 │        │
		YES       NO (All done)
		 │        │
		 ▼        └─────────────┐
	Display              │
	Question 2           │
	(Repeat)             │
	│                    │
	└────────────────────┤
			  ...         │
		 Display Q10      │
		 Button says:     │
		 "Submit Quiz"    │
		 User answers     │
		 User clicks      │
		 "Submit Quiz"    │
						  │
						  ▼
			   ┌──────────────────────┐
			   │ Collect All Answers  │
			   │ from _userAnswers    │
			   │ Dictionary           │
			   └────────┬─────────────┘
						│
						▼
			   ┌──────────────────────┐
			   │ Build Grading Prompt:│
			   │ Q1 + Answer1         │
			   │ Q2 + Answer2         │
			   │ ...                  │
			   │ Q10 + Answer10       │
			   │ "Please grade this"  │
			   └────────┬─────────────┘
						│
						▼
			   ┌──────────────────────┐
			   │ Send to Gemini API   │
			   │ (Async, 5-15 sec)    │
			   └────────┬──────┬──────┘
						│      │
					 SUCCESS  FAILURE
						│      │
						▼      ▼
					 RESPONSE ERROR
								│
						┌───────┴────────┐
						│ Show Error:    │
						│ "Grading Error"│
						│ Return         │
						└────────────────┘
						│
						▼
			   ┌──────────────────────┐
			   │ Parse Response:      │
			   │ Extract Score        │
			   │ Extract Feedback     │
			   └────────┬──────┬──────┘
						│      │
					 SUCCESS  FAILURE
						│      │
						▼      ▼
					 SCORE   DEFAULT
					 /FEEDBACK to 0
						│
						▼
			   ┌──────────────────────┐
			   │ Update Database:     │
			   │ Score: "8/10"        │
			   │ Status: "Completed"  │
			   └────────┬─────────────┘
						│
						▼
			   ┌──────────────────────┐
			   │ Display Results:     │
			   │ "Your Score: 8/10"   │
			   │ "Feedback from AI"   │
			   │ [Detailed feedback]  │
			   └────────┬─────────────┘
						│
						▼
			   ┌──────────────────────┐
			   │ User clicks OK       │
			   │ Close ActiveQuizForm │
			   └────────┬─────────────┘
						│
						▼
			   ┌──────────────────────┐
			   │ Return to Dashboard  │
			   │ Quiz now shows in:   │
			   │ "History & Scores"   │
			   │ Badge: "8/10"        │
			   └────────┬─────────────┘
						│
						▼
					  END
```

---

## 4. Data Structure Diagram

```
┌─────────────────────────────────────────────────┐
│  MySQL Database: Quizzes Table                  │
├─────────────────────────────────────────────────┤
│ ID   │ UserID │ Title       │ Status    │ Score │
├──────┼────────┼─────────────┼───────────┼───────┤
│ 1    │ 5      │ Python MCQs │ Completed │ 8/10  │
│ 2    │ 5      │ Math Quiz   │ Pending   │ NULL  │
│ 3    │ 6      │ History 101 │ Completed │ 9/10  │
└─────────────────────────────────────────────────┘
		  │
		  │ QuestionsJson (LONGTEXT)
		  │
		  ▼
┌─────────────────────────────────────────────────┐
│  JSON Structure                                 │
├─────────────────────────────────────────────────┤
│ {                                               │
│   "title": "Python MCQs",                       │
│   "questions": [                                │
│     {                                           │
│       "q": "What is a list?",                   │
│       "options": [                              │
│         "A. Ordered collection",                │
│         "B. Dictionary",                        │
│         "C. Set",                               │
│         "D. Tuple"                              │
│       ],                                        │
│       "answer": "A"                             │
│     },                                          │
│     ... (9 more questions)                      │
│   ]                                             │
│ }                                               │
└─────────────────────────────────────────────────┘
```

---

## 5. Component Interaction Diagram

```
┌──────────────────┐
│   ChatForm       │
└────────┬─────────┘
		 │ user clicks button
		 ▼
┌────────────────────────────┐
│  QuizCreatorForm Dialog    │
├────────────────────────────┤
│ [Subject input field]      │
│ [Generate Button]          │
└────────┬─────────────────────────┐
		 │                         │
	user submits              calls API
		 │                         │
		 ▼                         ▼
	GeminiService ◄───────► Gemini API
	(Generate)               (Cloud)
		 │
		 │ returns JSON
		 ▼
	DatabaseHelper
	(Insert Quiz)
		 │
		 ▼
	MySQL Database
	(Saves Quiz)
		 │
		 └──────────────┐
						│
						▼
			  QuizDashboardForm
			  (Shows pending/completed)
						│
					user takes quiz
						│
						▼
			  ActiveQuizForm
			  (Displays questions)
						│
				user answers all
						│
						▼
			  GeminiService ◄───────► Gemini API
			  (Grading)               (Cloud)
						│
						│ returns score & feedback
						▼
			  DatabaseHelper
			  (Update Score)
						│
						▼
			  Display Results
			  (Score & Feedback)
```

---

## 6. State Machine - Quiz Status

```
┌─────────────┐
│   CREATED   │  ← Quiz just generated
└──────┬──────┘
	   │
	   │ User takes quiz
	   │
	   ▼
┌─────────────┐
│  IN_PROGRESS│ ← User answering questions
└──────┬──────┘
	   │
	   │ User clicks "Submit Quiz"
	   │
	   ▼
┌─────────────┐
│  SUBMITTED  │ ← Sent to Gemini for grading
└──────┬──────┘
	   │
	   │ Gemini returns score
	   │
	   ▼
┌─────────────┐
│ COMPLETED   │ ← Quiz graded, score recorded
└─────────────┘

Status Values in Database:
- "Pending"   → CREATED state (not taken yet)
- "Completed" → COMPLETED state (graded)
```

---

## 7. Error Handling Flow

```
┌─────────────────────────┐
│ Operation Starts        │
└────────┬────────────────┘
		 │
		 ▼
	┌────────┐
	│TRY     │
	└───┬────┘
		│
	┌───┴────────────────────┐
	│                        │
	▼                        ▼
┌─────────────────┐  ┌─────────────────┐
│ Execution OK    │  │ Exception Thrown│
└────────┬────────┘  └────────┬────────┘
		 │                    │
		 ▼                    ▼
	Continue      ┌───────────────────┐
	Normal Flow   │ CATCH Block       │
				  ├───────────────────┤
				  │ Log error         │
				  │ Show user message │
				  │ Cleanup resources │
				  └────────┬──────────┘
						   │
						   ▼
				  ┌──────────────────┐
				  │ Return gracefully│
				  │ Allow retry      │
				  └──────────────────┘

Examples:
- Invalid subject: Show "Enter subject"
- API Error: Show "Check connection"
- DB Error: Show "Database error"
- JSON Error: Show "Parse failed"
- No internet: Show "Network error"
```

---

## 8. User Experience Timeline

```
T=0s    User clicks "Generate Quiz"
  │
  ▼
T=0.2s  Dialog opens, focus on subject field
  │
  ▼
T=5s    User types "Python Programming"
  │
  ▼
T=5.5s  User clicks "Generate Quiz"
  │
  ▼ (waiting...)
  │
T=25s   Gemini returns 10 questions
  │
  ▼
T=25.2s Dialog shows confirmation
  │
  ▼
T=26s   User clicks OK, dialog closes
  │
  ▼
T=26.5s Quiz visible in "Quizzes" dashboard
  │
  ├─ Pending Quizzes section
  │ └─ "Python Programming Quiz" [Take Quiz]
  │
  ▼ (User decides to take quiz)
T=60s   User clicks "Take Quiz"
  │
  ▼
T=60.5s ActiveQuizForm opens with Q1
  │
  ├─ Question 1/10 displayed
  │ └─ [A] Option 1
  │    [B] Option 2
  │    [C] Option 3
  │    [D] Option 4
  │
  ▼ (User reads and answers)
T=120s  User answers Q1, clicks "Next"
  │
  ├─ Q2 displayed
  │ ...
  └─ Repeat until Q10
T=300s  User answers Q10, clicks "Submit Quiz"
  │
  ▼ (waiting for Gemini grading...)
  │
T=315s  Gemini returns score & feedback
  │
  ▼
T=315.5s Results displayed
  │
  ├─ "Your Score: 8/10"
  │ └─ Detailed feedback from Gemini
  │
  ▼
T=320s  User clicks OK
  │
  ▼
T=320.5s Quiz moved to "History & Scores"
  │
  └─ Score badge: "8/10" displayed
```

---

## 9. Class Hierarchy

```
Form (Windows.Forms)
 │
 ├─ ChatForm
 │   │
 │   ├─ Properties:
 │   │  ├─ _currentUser: User
 │   │  ├─ _geminiService: GeminiService
 │   │  └─ _conversationHistory: List<>
 │   │
 │   └─ Methods:
 │      ├─ ButtonGenerateQuiz_Click() ◄─── NEW
 │      └─ [existing methods]
 │
 ├─ QuizCreatorForm ◄─── NEW CLASS
 │   │
 │   ├─ Properties:
 │   │  ├─ _currentUser: User
 │   │  ├─ _geminiService: GeminiService
 │   │  ├─ _dbHelper: DatabaseHelper
 │   │  ├─ txtSubject: TextBox
 │   │  ├─ btnGenerate: Button
 │   │  └─ lblStatus: Label
 │   │
 │   └─ Methods:
 │      ├─ BtnGenerate_Click()
 │      ├─ BuildQuizPrompt()
 │      └─ ExtractQuizJson()
 │
 └─ ActiveQuizForm
	 │
	 ├─ Properties:
	 │  ├─ _geminiService: GeminiService ◄─── NEW
	 │  ├─ _userAnswers: Dictionary<> ◄─── NEW
	 │  └─ [existing properties]
	 │
	 └─ Methods:
		├─ SubmitQuizForGrading() ◄─── NEW
		├─ BuildGradingPrompt() ◄─── NEW
		├─ ParseScore() ◄─── NEW
		├─ BtnNext_Click() [MODIFIED]
		└─ [other methods]
```

---

*Diagrams show the complete architecture, flows, and interactions of the quiz system.*
