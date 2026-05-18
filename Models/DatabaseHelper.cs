using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace Final_project.Models
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper()
        {
            try
            {
                _connectionString = ConfigurationManager.ConnectionStrings["ChatbotConnection"]?.ConnectionString 
                    ?? "Server=localhost;Database=chatbot_db;Uid=root;Pwd=;";
            }
            catch
            {
                _connectionString = "Server=localhost;Database=chatbot_db;Uid=root;Pwd=;";
            }
        }

        public void InitializeDatabase()
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    // Create Users table
                    string createUsersTable = @"
                        CREATE TABLE IF NOT EXISTS Users (
                            Id INT AUTO_INCREMENT PRIMARY KEY,
                            Email VARCHAR(100) NOT NULL UNIQUE,
                            FullName VARCHAR(100) NOT NULL,
                            PasswordHash LONGTEXT NOT NULL,
                            PasswordSalt LONGTEXT NOT NULL,
                            CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                        )";

                    ExecuteNonQuery(connection, createUsersTable);

                    try
                    {
                        string addPrefColumn = "ALTER TABLE Users ADD COLUMN Preferences LONGTEXT";
                        ExecuteNonQuery(connection, addPrefColumn);
                    }
                    catch { /* Column might already exist */ }

                    // Create Sessions table
                    string createSessionsTable = @"
                        CREATE TABLE IF NOT EXISTS Sessions (
                            Id INT AUTO_INCREMENT PRIMARY KEY,
                            UserId INT NOT NULL,
                            SessionId VARCHAR(50) NOT NULL UNIQUE,
                            Title VARCHAR(255) NOT NULL,
                            CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                            LastMessageAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                            MessageCount INT DEFAULT 0,
                            FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
                        )";

                    ExecuteNonQuery(connection, createSessionsTable);

                    // Create Conversations table
                    string createConversationsTable = @"
                        CREATE TABLE IF NOT EXISTS Conversations (
                            Id INT AUTO_INCREMENT PRIMARY KEY,
                            UserId INT NOT NULL,
                            Role VARCHAR(20) NOT NULL,
                            Message LONGTEXT NOT NULL,
                            SessionId VARCHAR(50) NOT NULL,
                            CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                            FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
                        )";

                    ExecuteNonQuery(connection, createConversationsTable);

                    // Create indexes - execute separately
                    try
                    {
                        string createIndex1 = "CREATE INDEX IF NOT EXISTS idx_conversations_userid ON Conversations(UserId)";
                        ExecuteNonQuery(connection, createIndex1);
                    }
                    catch { /* Index might already exist */ }

                    try
                    {
                        string createIndex2 = "CREATE INDEX IF NOT EXISTS idx_conversations_sessionid ON Conversations(SessionId)";
                        ExecuteNonQuery(connection, createIndex2);
                    }
                    catch { /* Index might already exist */ }

                    try
                    {
                        string createIndex3 = "CREATE INDEX IF NOT EXISTS idx_sessions_userid ON Sessions(UserId)";
                        ExecuteNonQuery(connection, createIndex3);
                    }
                    catch { /* Index might already exist */ }

                    // Create Quizzes table
                    string createQuizzesTable = @"
                        CREATE TABLE IF NOT EXISTS Quizzes (
                            Id INT AUTO_INCREMENT PRIMARY KEY,
                            UserId INT NOT NULL,
                            Title VARCHAR(255) NOT NULL,
                            QuestionsJson LONGTEXT NOT NULL,
                            Status VARCHAR(50) NOT NULL,
                            Score VARCHAR(50),
                            CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                            FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
                        )";
                    ExecuteNonQuery(connection, createQuizzesTable);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to initialize database: " + ex.Message);
            }
        }

        public User GetUserByEmail(string email)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT Id, Email, FullName, PasswordHash, PasswordSalt, Preferences, CreatedAt FROM Users WHERE Email = @Email";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Email = reader["Email"].ToString(),
                                    FullName = reader["FullName"].ToString(),
                                    PasswordHash = reader["PasswordHash"].ToString(),
                                    PasswordSalt = reader["PasswordSalt"].ToString(),
                                    Preferences = reader["Preferences"] == DBNull.Value ? "" : reader["Preferences"].ToString(),
                                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving user: " + ex.Message);
            }

            return null;
        }

        public bool InsertUser(User user)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Users (Email, FullName, PasswordHash, PasswordSalt, Preferences, CreatedAt) 
                                     VALUES (@Email, @FullName, @PasswordHash, @PasswordSalt, @Preferences, @CreatedAt)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", user.Email);
                        command.Parameters.AddWithValue("@FullName", user.FullName);
                        command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                        command.Parameters.AddWithValue("@PasswordSalt", user.PasswordSalt);
                        command.Parameters.AddWithValue("@Preferences", user.Preferences ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting user: " + ex.Message);
            }
        }

        public bool InsertConversation(Conversation conversation)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Conversations (UserId, Role, Message, SessionId, CreatedAt) 
                                     VALUES (@UserId, @Role, @Message, @SessionId, @CreatedAt)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", conversation.UserId);
                        command.Parameters.AddWithValue("@Role", conversation.Role);
                        command.Parameters.AddWithValue("@Message", conversation.Message);
                        command.Parameters.AddWithValue("@SessionId", conversation.SessionId);
                        command.Parameters.AddWithValue("@CreatedAt", conversation.CreatedAt);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting conversation: " + ex.Message);
            }
        }

        public bool InsertSession(Session session)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Sessions (UserId, SessionId, Title, CreatedAt, LastMessageAt, MessageCount) 
                                     VALUES (@UserId, @SessionId, @Title, @CreatedAt, @LastMessageAt, @MessageCount)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", session.UserId);
                        command.Parameters.AddWithValue("@SessionId", session.SessionId);
                        command.Parameters.AddWithValue("@Title", session.Title);
                        command.Parameters.AddWithValue("@CreatedAt", session.CreatedAt);
                        command.Parameters.AddWithValue("@LastMessageAt", session.LastMessageAt);
                        command.Parameters.AddWithValue("@MessageCount", session.MessageCount);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting session: " + ex.Message);
            }
        }

        public List<Session> GetUserSessions(int userId)
        {
            var sessions = new List<Session>();
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"SELECT Id, UserId, SessionId, Title, CreatedAt, LastMessageAt, MessageCount 
                                     FROM Sessions 
                                     WHERE UserId = @UserId 
                                     ORDER BY LastMessageAt DESC";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                sessions.Add(new Session
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    UserId = Convert.ToInt32(reader["UserId"]),
                                    SessionId = reader["SessionId"].ToString(),
                                    Title = reader["Title"].ToString(),
                                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                                    LastMessageAt = Convert.ToDateTime(reader["LastMessageAt"]),
                                    MessageCount = Convert.ToInt32(reader["MessageCount"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving user sessions: " + ex.Message);
            }

            return sessions;
        }

        public List<Conversation> GetSessionConversations(string sessionId)
        {
            var conversations = new List<Conversation>();
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"SELECT Id, UserId, Role, Message, SessionId, CreatedAt 
                                     FROM Conversations 
                                     WHERE SessionId = @SessionId 
                                     ORDER BY CreatedAt ASC";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SessionId", sessionId);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                conversations.Add(new Conversation
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    UserId = Convert.ToInt32(reader["UserId"]),
                                    Role = reader["Role"].ToString(),
                                    Message = reader["Message"].ToString(),
                                    SessionId = reader["SessionId"].ToString(),
                                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving session conversations: " + ex.Message);
            }

            return conversations;
        }

        public void UpdateSessionMetadata(string sessionId, DateTime lastMessageAt, int messageCount)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Sessions 
                                     SET LastMessageAt = @LastMessageAt, MessageCount = @MessageCount 
                                     WHERE SessionId = @SessionId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SessionId", sessionId);
                        command.Parameters.AddWithValue("@LastMessageAt", lastMessageAt);
                        command.Parameters.AddWithValue("@MessageCount", messageCount);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating session metadata: " + ex.Message);
            }
        }

        public void DeleteSession(string sessionId)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    // Delete conversations first
                    string deleteConversationsQuery = "DELETE FROM Conversations WHERE SessionId = @SessionId";
                    using (var command = new MySqlCommand(deleteConversationsQuery, connection))
                    {
                        command.Parameters.AddWithValue("@SessionId", sessionId);
                        command.ExecuteNonQuery();
                    }

                    // Delete session
                    string deleteSessionQuery = "DELETE FROM Sessions WHERE SessionId = @SessionId";
                    using (var command = new MySqlCommand(deleteSessionQuery, connection))
                    {
                        command.Parameters.AddWithValue("@SessionId", sessionId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting session: " + ex.Message);
            }
        }

        public bool InsertQuiz(Quiz quiz)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Quizzes (UserId, Title, QuestionsJson, Status, Score, CreatedAt) 
                                     VALUES (@UserId, @Title, @QuestionsJson, @Status, @Score, @CreatedAt)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", quiz.UserId);
                        command.Parameters.AddWithValue("@Title", quiz.Title);
                        command.Parameters.AddWithValue("@QuestionsJson", quiz.QuestionsJson);
                        command.Parameters.AddWithValue("@Status", quiz.Status ?? "Pending");
                        command.Parameters.AddWithValue("@Score", quiz.Score ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@CreatedAt", quiz.CreatedAt == default ? DateTime.Now : quiz.CreatedAt);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting quiz: " + ex.Message);
            }
        }

        public void UpdateQuizScore(int quizId, string score, string status = "Completed")
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "UPDATE Quizzes SET Score = @Score, Status = @Status WHERE Id = @Id";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", quizId);
                        command.Parameters.AddWithValue("@Score", score);
                        command.Parameters.AddWithValue("@Status", status);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating quiz score: " + ex.Message);
            }
        }

        public List<Quiz> GetQuizzesByUser(int userId)
        {
            var quizzes = new List<Quiz>();
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT Id, UserId, Title, QuestionsJson, Status, Score, CreatedAt FROM Quizzes WHERE UserId = @UserId ORDER BY CreatedAt DESC";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                quizzes.Add(new Quiz
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    UserId = Convert.ToInt32(reader["UserId"]),
                                    Title = reader["Title"].ToString(),
                                    QuestionsJson = reader["QuestionsJson"].ToString(),
                                    Status = reader["Status"].ToString(),
                                    Score = reader["Score"] == DBNull.Value ? null : reader["Score"].ToString(),
                                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving user quizzes: " + ex.Message);
            }

            return quizzes;
        }

        private void ExecuteNonQuery(MySqlConnection connection, string query)
        {
            using (var command = new MySqlCommand(query, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}
