using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

namespace Final_project.Models
{
    public class DatabaseHelper
    {
        private readonly string _connectionStringServerOnly;
        private readonly string _connectionString;

        public DatabaseHelper()
        {
            _connectionStringServerOnly = "Server=localhost;Uid=root;Pwd=Srushti#2005;";
            _connectionString = "Server=localhost;Database=chatbot_db;Uid=root;Pwd=Srushti#2005;";
        }

        public void InitializeDatabase()
        {
            try
            {
                // Create database if not exists
                using (var connection = new MySqlConnection(_connectionStringServerOnly))
                {
                    connection.Open();
                    ExecuteNonQuery(connection, "CREATE DATABASE IF NOT EXISTS chatbot_db;");
                }

                // Create tables
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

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

                    try { ExecuteNonQuery(connection, "CREATE INDEX idx_conversations_userid ON Conversations(UserId)"); } catch { }
                    try { ExecuteNonQuery(connection, "CREATE INDEX idx_conversations_sessionid ON Conversations(SessionId)"); } catch { }

                    string createStudentProfileTable = @"
                        CREATE TABLE IF NOT EXISTS StudentProfile (
                            Id                INT AUTO_INCREMENT PRIMARY KEY,
                            UserId            INT NOT NULL UNIQUE,
                            Field             VARCHAR(100),
                            Year              VARCHAR(50),
                            FavSubject        VARCHAR(100),
                            WeakSubject       VARCHAR(100),
                            LearnStyle        VARCHAR(50),
                            AnswerStyle       VARCHAR(50),
                            IsProfileComplete TINYINT DEFAULT 0,
                            CreatedAt         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                            FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
                        )";
                    ExecuteNonQuery(connection, createStudentProfileTable);

                    string createQuizAttemptsTable = @"
                        CREATE TABLE IF NOT EXISTS QuizAttempts (
                            Id          INT AUTO_INCREMENT PRIMARY KEY,
                            UserId      INT NOT NULL,
                            SessionId   VARCHAR(50) NOT NULL,
                            Topic       VARCHAR(200),
                            TotalQ      INT DEFAULT 0,
                            Correct     INT DEFAULT 0,
                            Score       DECIMAL(5,2),
                            TakenAt     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                            FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
                        )";
                    ExecuteNonQuery(connection, createQuizAttemptsTable);

                    try { ExecuteNonQuery(connection, "CREATE INDEX idx_quiz_userid ON QuizAttempts(UserId)"); } catch { }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to initialize database: " + ex.Message);
            }
        }

        public User GetUserByEmail(string email)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT Id, Email, FullName, PasswordHash, PasswordSalt, CreatedAt FROM Users WHERE Email = @Email";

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
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool InsertUser(User user)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO Users (Email, FullName, PasswordHash, PasswordSalt, CreatedAt) 
                                 VALUES (@Email, @FullName, @PasswordHash, @PasswordSalt, @CreatedAt)";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@FullName", user.FullName);
                    command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                    command.Parameters.AddWithValue("@PasswordSalt", user.PasswordSalt);
                    command.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);

                    int result = command.ExecuteNonQuery();
                    return result > 0;
                }
            }
        }

        public bool InsertStudentProfile(StudentProfile profile)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO StudentProfile (UserId, Field, Year, FavSubject, WeakSubject, LearnStyle, AnswerStyle, IsProfileComplete, CreatedAt) 
                                 VALUES (@UserId, @Field, @Year, @FavSubject, @WeakSubject, @LearnStyle, @AnswerStyle, @IsProfileComplete, @CreatedAt)
                                 ON DUPLICATE KEY UPDATE 
                                 Field=@Field, Year=@Year, FavSubject=@FavSubject, WeakSubject=@WeakSubject, LearnStyle=@LearnStyle, AnswerStyle=@AnswerStyle, IsProfileComplete=@IsProfileComplete";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", profile.UserId);
                    command.Parameters.AddWithValue("@Field", profile.Field ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Year", profile.Year ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@FavSubject", profile.FavSubject ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@WeakSubject", profile.WeakSubject ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@LearnStyle", profile.LearnStyle ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@AnswerStyle", profile.AnswerStyle ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@IsProfileComplete", profile.IsProfileComplete);
                    command.Parameters.AddWithValue("@CreatedAt", profile.CreatedAt == default ? DateTime.Now : profile.CreatedAt);

                    int result = command.ExecuteNonQuery();
                    return result > 0;
                }
            }
        }

        public StudentProfile GetStudentProfile(int userId)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM StudentProfile WHERE UserId = @UserId";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new StudentProfile
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                UserId = Convert.ToInt32(reader["UserId"]),
                                Field = reader["Field"] == DBNull.Value ? null : reader["Field"].ToString(),
                                Year = reader["Year"] == DBNull.Value ? null : reader["Year"].ToString(),
                                FavSubject = reader["FavSubject"] == DBNull.Value ? null : reader["FavSubject"].ToString(),
                                WeakSubject = reader["WeakSubject"] == DBNull.Value ? null : reader["WeakSubject"].ToString(),
                                LearnStyle = reader["LearnStyle"] == DBNull.Value ? null : reader["LearnStyle"].ToString(),
                                AnswerStyle = reader["AnswerStyle"] == DBNull.Value ? null : reader["AnswerStyle"].ToString(),
                                IsProfileComplete = Convert.ToInt32(reader["IsProfileComplete"]),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool InsertConversation(Conversation conversation)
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

        public List<Session> GetUserSessions(int userId)
        {
            var sessions = new List<Session>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = @"SELECT SessionId, MAX(CreatedAt) as LastMessageAt, COUNT(Id) as MessageCount 
                                 FROM Conversations 
                                 WHERE UserId = @UserId 
                                 GROUP BY SessionId 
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
                                UserId = userId,
                                SessionId = reader["SessionId"].ToString(),
                                Title = "Chat Session",
                                LastMessageAt = Convert.ToDateTime(reader["LastMessageAt"]),
                                MessageCount = Convert.ToInt32(reader["MessageCount"])
                            });
                        }
                    }
                }
            }
            return sessions;
        }

        public List<Conversation> GetSessionConversations(string sessionId)
        {
            var conversations = new List<Conversation>();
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
            return conversations;
        }

        public void DeleteSession(string sessionId)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string deleteConversationsQuery = "DELETE FROM Conversations WHERE SessionId = @SessionId";
                using (var command = new MySqlCommand(deleteConversationsQuery, connection))
                {
                    command.Parameters.AddWithValue("@SessionId", sessionId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public bool InsertQuizAttempt(QuizAttempt attempt)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO QuizAttempts (UserId, SessionId, Topic, TotalQ, Correct, Score, TakenAt) 
                                 VALUES (@UserId, @SessionId, @Topic, @TotalQ, @Correct, @Score, @TakenAt)";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", attempt.UserId);
                    command.Parameters.AddWithValue("@SessionId", attempt.SessionId);
                    command.Parameters.AddWithValue("@Topic", attempt.Topic ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@TotalQ", attempt.TotalQ);
                    command.Parameters.AddWithValue("@Correct", attempt.Correct);
                    command.Parameters.AddWithValue("@Score", attempt.Score);
                    command.Parameters.AddWithValue("@TakenAt", attempt.TakenAt == default ? DateTime.Now : attempt.TakenAt);

                    int result = command.ExecuteNonQuery();
                    return result > 0;
                }
            }
        }

        public List<QuizAttempt> GetQuizAttemptsByUser(int userId)
        {
            var attempts = new List<QuizAttempt>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM QuizAttempts WHERE UserId = @UserId ORDER BY TakenAt DESC";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            attempts.Add(new QuizAttempt
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                UserId = Convert.ToInt32(reader["UserId"]),
                                SessionId = reader["SessionId"].ToString(),
                                Topic = reader["Topic"] == DBNull.Value ? null : reader["Topic"].ToString(),
                                TotalQ = Convert.ToInt32(reader["TotalQ"]),
                                Correct = Convert.ToInt32(reader["Correct"]),
                                Score = Convert.ToDecimal(reader["Score"]),
                                TakenAt = Convert.ToDateTime(reader["TakenAt"])
                            });
                        }
                    }
                }
            }
            return attempts;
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
