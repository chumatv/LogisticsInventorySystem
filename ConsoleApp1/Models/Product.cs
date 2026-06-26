using System;

namespace LogisticsInventorySystem.Models
{
    /// <summary>
    /// Представляет товар на складе логистической компании.
    /// </summary>
    public class Product
    {
        public int Id { get; }
        public string Name { get; }
        public int Stock { get; private set; }
        public int MinRequiredStock { get; }

        public Product(int id, string name, int stock, int minRequiredStock)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre/Название не может быть пустым.");

            if (stock < 0 || minRequiredStock < 0)
                throw new ArgumentException("El stock/Количество не может быть отрицательным.");

            Id = id;
            Name = name;
            Stock = stock;
            MinRequiredStock = minRequiredStock;
        }

        public bool NeedsReplenishment()
        {
            return Stock < MinRequiredStock;
        }

        public void UpdateStock(int newStock)
        {
            if (newStock < 0)
                throw new ArgumentException("El stock/Количество не может быть отрицательным.");

            Stock = newStock;
        }

        /// <summary>
        /// Вывод информации о товаре на выбранном языке (es - испанский, ru - русский)
        /// </summary>
        public string ToLocalizedstring(string lang)
        {
            if (lang == "es")
            {
                string status = NeedsReplenishment() ? "[REPOSICIÓN REQUERIDA]" : "[OK]";
                // Увеличили отступы до -45 для имени и -25 для статуса, чтобы всё влезло на Mac
                return $"ID: {Id} | Producto: {Name,-45} | Stock: {Stock,-5} | Mínimo: {MinRequiredStock,-5} | Estado: {status,-25}";
            }
            else
            {
                string status = NeedsReplenishment() ? "[ТРЕБУЕТСЯ ПОПОЛНЕНИЕ]" : "[OK]";
                return $"ID: {Id} | Товар: {Name,-45} | Запас: {Stock,-5} | Минимум: {MinRequiredStock,-5} | Статус: {status,-25}";
            }
        }
    }
}