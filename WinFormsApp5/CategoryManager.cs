using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace TaskPlannerSystem
{
    public class CategoryManager
    {
        private List<string> categories;
        private readonly string categoriesFilePath = "categories.json";

        public CategoryManager()
        {
            LoadCategories();
        }

        private void LoadCategories()
        {
            try
            {
                if (File.Exists(categoriesFilePath))
                {
                    string json = File.ReadAllText(categoriesFilePath);
                    categories = JsonSerializer.Deserialize<List<string>>(json) ?? GetDefaultCategories();
                }
                else
                {
                    categories = GetDefaultCategories();
                    SaveCategories();
                }
            }
            catch
            {
                categories = GetDefaultCategories();
            }
        }

        private List<string> GetDefaultCategories()
        {
            return new List<string>
            {
                "Навчання",
                "Робота",
                "Дом",
                "Здоров'я",
                "Спорт",
                "Особисте",
                "Інше"
            };
        }

        private void SaveCategories()
        {
            try
            {
                string json = JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(categoriesFilePath, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка збереження категорій: {ex.Message}");
            }
        }

        public List<string> GetAllCategories()
        {
            return new List<string>(categories);
        }

        public bool AddCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                return false;

            string trimmedName = categoryName.Trim();

            if (categories.Any(c => c.Equals(trimmedName, StringComparison.OrdinalIgnoreCase)))
                return false;

            categories.Add(trimmedName);
            SaveCategories();
            return true;
        }

        public bool RemoveCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                return false;

            if (categoryName.Equals("Інше", StringComparison.OrdinalIgnoreCase))
                return false;

            bool removed = categories.Remove(categoryName);
            if (removed)
            {
                SaveCategories();
            }
            return removed;
        }

        public bool CategoryExists(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                return false;

            return categories.Any(c => c.Equals(categoryName.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public bool RenameCategory(string oldName, string newName)
        {
            if (string.IsNullOrWhiteSpace(oldName) || string.IsNullOrWhiteSpace(newName))
                return false;

            if (oldName.Equals("Інше", StringComparison.OrdinalIgnoreCase))
                return false;

            string trimmedNewName = newName.Trim();

            if (categories.Any(c => c.Equals(trimmedNewName, StringComparison.OrdinalIgnoreCase)))
                return false;

            int index = categories.FindIndex(c => c.Equals(oldName, StringComparison.OrdinalIgnoreCase));
            if (index >= 0)
            {
                categories[index] = trimmedNewName;
                SaveCategories();
                return true;
            }
            return false;
        }
    }
}