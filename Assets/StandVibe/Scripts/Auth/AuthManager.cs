using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace StandVibe.Auth
{
    [Serializable] public class UserRecord
    {
        public string username;
        public string passwordHash;
        public string role;
    }

    [Serializable] public class UserDatabase
    {
        public List<UserRecord> users = new List<UserRecord>();
    }

    public class AuthManager : MonoBehaviour
    {
        public static AuthManager Instance { get; private set; }
        private UserDatabase database = new UserDatabase();
        private string DatabasePath => Path.Combine(Application.persistentDataPath, "standvibe_users.json");

        public string CurrentUsername { get; private set; }
        public string CurrentRole { get; private set; }
        public bool IsLoggedIn => !string.IsNullOrEmpty(CurrentUsername);

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadDatabase();
            EnsureOwner("unity");
            EnsureOwner("coder");
            SaveDatabase();
        }

        public bool Register(string username, string password, out string message)
        {
            username = (username ?? "").Trim();
            if (username.Length < 3 || username.Length > 16)
            { message = "Ник должен содержать от 3 до 16 символов."; return false; }
            if (password == null || password.Length < 6)
            { message = "Пароль должен содержать минимум 6 символов."; return false; }

            var existing = database.users.Find(u => string.Equals(u.username, username, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                if (existing.role == "Owner" && string.IsNullOrEmpty(existing.passwordHash))
                {
                    existing.passwordHash = Hash(password);
                    SaveDatabase();
                    message = "Пароль владельца задан. Теперь войди.";
                    return true;
                }
                message = "Такой аккаунт уже существует.";
                return false;
            }

            database.users.Add(new UserRecord { username = username, passwordHash = Hash(password), role = "Player" });
            SaveDatabase();
            message = "Аккаунт создан. Теперь войди.";
            return true;
        }

        public bool Login(string username, string password, out string message)
        {
            var user = database.users.Find(u => string.Equals(u.username, (username ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
            if (user == null || user.passwordHash != Hash(password ?? ""))
            { message = "Неверный логин или пароль."; return false; }
            CurrentUsername = user.username;
            CurrentRole = user.role;
            message = "Вход выполнен.";
            return true;
        }

        public void Logout() { CurrentUsername = null; CurrentRole = null; }

        private void EnsureOwner(string username)
        {
            var user = database.users.Find(u => string.Equals(u.username, username, StringComparison.OrdinalIgnoreCase));
            if (user == null)
                database.users.Add(new UserRecord { username = username, passwordHash = "", role = "Owner" });
            else
                user.role = "Owner";
        }

        private void LoadDatabase()
        {
            try
            {
                if (File.Exists(DatabasePath))
                    database = JsonUtility.FromJson<UserDatabase>(File.ReadAllText(DatabasePath)) ?? new UserDatabase();
            }
            catch (Exception e) { Debug.LogWarning("StandVibe database load: " + e.Message); }
            if (database.users == null) database.users = new List<UserRecord>();
        }

        private void SaveDatabase()
        {
            try { File.WriteAllText(DatabasePath, JsonUtility.ToJson(database, true)); }
            catch (Exception e) { Debug.LogError("StandVibe database save: " + e.Message); }
        }

        private static string Hash(string value)
        {
            using (var sha = SHA256.Create())
                return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(value)));
        }
    }
}
