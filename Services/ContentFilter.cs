using System;
using System.Collections.Generic;
using System.Linq;

namespace Final_project.Services
{
    public class ContentFilter
    {
        // BLOCKED TOPICS ONLY - Questions about these topics are not allowed
        private static readonly HashSet<string> BlockedTopics = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            // Entertainment
            "movie", "film", "series", "tv show", "netflix", "game", "gaming", "video game",
            "novel", "fiction", "joke", "funny", "meme", "comedy", "cartoon", "anime",

            // Sports and leisure
            "football", "soccer", "basketball", "cricket", "tennis", "golf", "baseball", "volleyball",
            "sports", "team", "player", "match", "tournament",
            "vacation", "travel", "trip", "tourism", "hotel", "restaurant",

            // Food and cooking
            "food", "cooking", "recipe", "restaurant", "cuisine", "dish", "meal", "breakfast", "lunch", "dinner",
            "cooking tips", "diet plan", "nutrition", "calories",

            // Relationship advice
            "relationship", "dating", "boyfriend", "girlfriend", "crush", "love", "marriage", "breakup",
            "dating advice", "relationship advice",

            // Personal life problems
            "my day", "my life", "my problem", "personal issue", "family problem", "life advice",
            "how to deal with", "i'm sad", "i'm stressed", "emotional support",

            // Current events and gossip
            "news", "current events", "celebrity", "gossip", "rumor", "scandal", "trending",
            "what's happening", "latest news",

            // Product recommendations
            "product review", "which phone", "best laptop", "best camera", "shopping", "buy",
            "recommend me", "best brand", "price comparison",

            // Health and medical advice
            "health advice", "medical advice", "disease", "symptom", "treatment", "medicine", "doctor",
            "health problem", "disease treatment", "sick", "illness", "pain relief", "injury treatment"
        };

        // Greeting keywords to detect when student is greeting
        private static readonly HashSet<string> GreetingKeywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "hi", "hello", "hey", "good morning", "good afternoon", "good evening", "greetings",
            "howdy", "what's up", "whats up", "sup", "how are you", "how r u", "hru", "how you doing",
            "nice to meet you", "pleased to meet you"
        };

        /// <summary>
        /// Checks if a message should be blocked (not allowed)
        /// Returns true if message is about blocked topics, false otherwise (allow)
        /// </summary>
        public static bool IsBlocked(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return false;

            string lowerMessage = message.ToLower();

            // Check if any blocked topic keywords are in the message
            foreach (var topic in BlockedTopics)
            {
                if (lowerMessage.Contains(topic))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Checks if a message is a greeting
        /// </summary>
        public static bool IsGreeting(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return false;

            string lowerMessage = message.ToLower().Trim();

            // Check if message is purely a greeting
            foreach (var greeting in GreetingKeywords)
            {
                if (lowerMessage == greeting || lowerMessage.StartsWith(greeting))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Gets the blocked topic reminder message
        /// </summary>
        public static string GetBlockedTopicMessage()
        {
            return "I appreciate your interest, but I am only made as a study assistant, so please ask only related to study.";
        }

        /// <summary>
        /// Gets a greeting response
        /// </summary>
        public static string GetGreetingResponse()
        {
            string[] greetings = new string[]
            {
                "Hello! 👋 Welcome to your AI Study Assistant. How can I help you with your studies today?",
                "Hi there! 😊 I'm here to help you learn and study. What would you like help with?",
                "Greetings! 📚 I'm ready to assist you with any academic topics. What shall we work on?",
                "Hey! 👋 Great to have you here. Do you have any study questions I can help with?"
            };

            Random random = new Random();
            return greetings[random.Next(greetings.Length)];
        }
    }
}
