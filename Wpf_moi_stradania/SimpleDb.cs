using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;

namespace Wpf_moi_stradania
{
    public class UserData
    {
        public string Nick { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public List<string> SavedItems { get; set; } = new List<string>();
    }

    public static class SimpleDb
    {
        private static string userDbPath = "database.json";
        private static string contentDbPath = "content.json";

        public class AstroContent
        {
            public string Name { get; set; }
            public string Description { get; set; }
        }

      

        public static void SaveAll(List<UserData> users)
        {
            try
            {
                string json = JsonConvert.SerializeObject(users, Formatting.Indented);
                File.WriteAllText(userDbPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd zapisu: {ex.Message}");
            }
        }

        public static List<UserData> LoadAll()
        {
            if (!File.Exists(userDbPath)) return new List<UserData>();
            try
            {
                string json = File.ReadAllText(userDbPath);
                return JsonConvert.DeserializeObject<List<UserData>>(json) ?? new List<UserData>();
            }
            catch
            {
                return new List<UserData>();
            }
        }

       

        public static List<AstroContent> LoadContent()
        {
            if (!File.Exists(contentDbPath))
            {
                MessageBox.Show("Plik content.json nie został znaleziony!");
                return new List<AstroContent>();
            }

            try
            {
                string json = File.ReadAllText(contentDbPath);
                return JsonConvert.DeserializeObject<List<AstroContent>>(json) ?? new List<AstroContent>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd odczytu bazy: {ex.Message}");
                return new List<AstroContent>();
            }
        }
    }
}