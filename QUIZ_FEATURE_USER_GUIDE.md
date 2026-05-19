# Quiz Feature - User Guide

## Quick Start

### 1. Generate a New Quiz

**Steps:**
1. In the ChatForm sidebar, click the **"➕ Generate Quiz"** button
2. A "Generate Quiz" dialog will appear
3. Enter a subject or topic (e.g., "Python Programming", "World History", "Chemistry: Thermodynamics")
4. Click **"Generate Quiz"**
5. Wait for Gemini to create 10 multiple-choice questions
6. Once done, you'll see a confirmation message

**What happens next:**
- Your quiz is saved automatically
- It appears in the "📝 Quizzes" dashboard with "Pending" status
- You can now take the quiz anytime

### 2. Take a Quiz

**Steps:**
1. Click **"📝 Quizzes"** in the sidebar
2. In the "Pending Quizzes" section, find your quiz
3. Click **"Take Quiz"** button
4. Read each question and select your answer (A, B, C, or D using radio buttons)
5. Click **"Next Question"** to go to the next question
6. After answering all 10 questions, click **"Submit Quiz"**

### 3. View Your Score and Feedback

**After submitting:**
- Gemini automatically grades your answers
- You'll see:
  - Your final score (e.g., "8/10")
  - Detailed feedback on your performance
  - Which areas to improve
- Your quiz moves to "🏆 Quiz History & Scores" section
- Score is permanently saved in your account

## Features

### Quiz Options
- **Radio Buttons**: Click to select answer A, B, C, or D
- **Progress Bar**: Shows how many questions you've completed
- **Question Counter**: Displays current question number out of total

### Subjects You Can Use
Any subject works! Examples:
- Academic: Biology, Chemistry, Physics, Mathematics
- Languages: English Grammar, Spanish Vocabulary, French Culture
- Professional: Business Law, Project Management, Data Science
- Hobbies: Music History, Art Appreciation, Cooking

### Example Quiz Generation

**Input:** "Machine Learning Basics"

**Generated Quiz Might Include:**
- Q1: What is the difference between supervised and unsupervised learning?
- Q2: What does overfitting mean?
- Q3: Which algorithm is best for classification?
- ... (7 more questions)

**Gemini Grading:**
If you score 7/10, feedback might say:
"Good understanding of supervised learning concepts. Focus more on regularization techniques to prevent overfitting."

## Tips & Tricks

### For Best Results:
1. **Be Specific with Topics**: Instead of "Math", try "Calculus: Derivatives and Integrals"
2. **Review Before Submitting**: Gemini evaluates actual understanding, not just pattern matching
3. **Take Multiple Attempts**: Try the same quiz multiple times to improve
4. **Check History**: See all your previous quizzes and scores in the history section

### Question Types:
- Multiple Choice (4 options A-D)
- Clear, concise questions
- Mix of easy and challenging questions
- Contextual and conceptual questions

## FAQ

**Q: Can I retake the same quiz?**
A: Not directly, but you can generate a new quiz on the same topic for different questions.

**Q: What if I don't understand a question?**
A: Read carefully. The questions are designed to test understanding, not memorization.

**Q: How accurate is Gemini grading?**
A: Gemini provides intelligent grading that understands context and conceptual correctness, not just exact answers.

**Q: Can I edit a generated quiz?**
A: Currently, quizzes are generated as-is. Generate a new one if you want different questions.

**Q: How long does quiz generation take?**
A: Usually 10-30 seconds depending on server load and subject complexity.

**Q: Where are my quiz scores stored?**
A: All scores and quiz history are saved in your personal account database.

## Subject Ideas

### Academic Subjects
- Computer Science (Data Structures, Algorithms, Web Development)
- Mathematics (Algebra, Geometry, Calculus, Statistics)
- Sciences (Physics, Chemistry, Biology, Ecology)
- History (Ancient Rome, Medieval Europe, World War II)
- Literature (Shakespeare, Modern Poetry, Novel Analysis)

### Professional Development
- Project Management
- Leadership Skills
- Business Ethics
- Communication
- Technical Writing

### Languages & Culture
- English Grammar
- Spanish Vocabulary
- French Culture
- German Pronunciation
- Japanese Kanji

### Technology & Skills
- Python Programming
- Web Development (HTML, CSS, JavaScript)
- Database Design (SQL)
- Cloud Computing (AWS, Azure)
- Cybersecurity Basics

## Screenshots of New Buttons

In the sidebar, you'll see:
```
┌─────────────────────┐
│   Student Copilot   │
│   [+ New chat]      │
│   Recent History    │
│   [...sessions...]  │
│                     │
│ [➕ Generate Quiz]   │ ← NEW BUTTON
│ [📝 Quizzes]       │ ← EXISTING
│ [Full History]      │
│ [Logout]            │
└─────────────────────┘
```

## Troubleshooting

**Problem:** "Could not load questions for this quiz"
- **Solution:** The quiz file might be corrupted. Try generating a new quiz.

**Problem:** Gemini API error
- **Solution:** Check your internet connection and API key configuration.

**Problem:** Quiz not saving
- **Solution:** Ensure your database connection is working. Check database logs.

**Problem:** Score not displaying
- **Solution:** Make sure all questions were answered before submitting.

---

**Enjoy learning with AI-powered quizzes!** 🎓
