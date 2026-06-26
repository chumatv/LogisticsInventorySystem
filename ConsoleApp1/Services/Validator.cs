using System;

namespace LogisticsInventorySystem.Services
{
    /// <summary>
    /// Сервис для проверки корректности данных, вводимых пользователем.
    /// </summary>
    public static class Validator
    {
        public static bool ValidateText(string text, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                errorMessage = "Название не может быть пустым.";
                return false;
            }
            errorMessage = "";
            return true;
        }

        public static bool ValidateNumber(string input, int minValue, out int result, out string errorMessage)
        {
            if (!int.TryParse(input, out result))
            {
                errorMessage = "Ошибка ввода. Пожалуйста, введите целое число.";
                return false;
            }
            if (result < minValue)
            {
                errorMessage = $"Число не должно быть меньше {minValue}.";
                return false;
            }
            errorMessage = "";
            return true;
        }
    }
}