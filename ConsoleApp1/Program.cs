using System;
using System.Linq;
using LogisticsInventorySystem.Repositories;
using LogisticsInventorySystem.Models;

namespace LogisticsInventorySystem
{
    class Program
    {
        private static readonly InventoryRepository _repository = new InventoryRepository();
        private static string _lang = "ru"; // Язык по умолчанию

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // Выбор языка при старте системы
            Console.Clear();
            Console.WriteLine("Select Language / Выберите язык:");
            Console.WriteLine("1. Español");
            Console.WriteLine("2. Русский");
            Console.Write(">>> ");
            string langChoice = Console.ReadLine() ?? "";
            _lang = (langChoice == "1") ? "es" : "ru";

            bool running = true;
            while (running)
            {
                try
                {
                    Console.Clear();
                    PrintMenu();

                    string choice = Console.ReadLine() ?? "";
                    switch (choice)
                    {
                        case "1": ShowInventory(); break;
                        case "2": CreateProduct(); break;
                        case "3": ModifyStock(); break;
                        case "4": CheckReplenishments(); break;
                        case "5": running = false; break;
                        default: 
                            Console.WriteLine(_lang == "es" ? "Opción inválida. Presione una tecla..." : "Неверный пункт меню. Нажмите клавишу...");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(_lang == "es" ? $"\n[ERROR CRÍTICO]: {ex.Message}" : $"\n[КРИТИЧЕСКАЯ ОШИБКА]: {ex.Message}");
                    Console.ResetColor();
                    Console.WriteLine(_lang == "es" ? "Presione cualquier tecla для продолжения..." : "Нажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }

        private static void PrintMenu()
        {
            if (_lang == "es")
            {
                Console.WriteLine("=== SISTEMA DE GESTIÓN DE ALMACÉN ===");
                Console.WriteLine("1. Mostrar todo el inventario");
                Console.WriteLine("2. Añadir nuevo producto");
                Console.WriteLine("3. Modificar stock de un producto");
                Console.WriteLine("4. Comprobar productos que necesitan reposición");
                Console.WriteLine("5. Salir");
                Console.Write("\nSeleccione una opción (1-5): ");
            }
            else
            {
                Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ СКЛАДОМ (КОНСОЛЬ) ===");
                Console.WriteLine("1. Вывести весь инвентарь");
                Console.WriteLine("2. Добавить новый продукт");
                Console.WriteLine("3. Изменить количество товара на складе");
                Console.WriteLine("4. Проверить позиции, требующие пополнения");
                Console.WriteLine("5. Выход");
                Console.Write("\nВыберите действие (1-5): ");
            }
        }

        private static void ShowInventory()
        {
            Console.Clear();
            Console.WriteLine(_lang == "es" ? "--- INVENTARIO ACTUAL ---" : "--- ТЕКУЩИЙ ИНВЕНТАРЬ ---");
            var products = _repository.GetAllProducts();
            
            foreach (var product in products)
            {
                Console.WriteLine(product.ToLocalizedstring(_lang));
            }

            Console.WriteLine(_lang == "es" ? "\nPresione una tecla para volver..." : "\nНажмите любую клавишу для возврата...");
            Console.ReadKey();
        }

        private static void CreateProduct()
        {
            Console.Clear();
            Console.WriteLine(_lang == "es" ? "--- AÑADIR NUEVO PRODUCTO ---" : "--- ДОБАВЛЕНИЕ НОВОГО ПРОДУКТА ---");

            string name;
            while (true)
            {
                Console.Write(_lang == "es" ? "Nombre del producto: " : "Введите название продукта: ");
                name = Console.ReadLine() ?? "";
                if (LogisticsInventorySystem.Services.Validator.ValidateText(name, out string error)) break;
                Console.WriteLine($"[ERROR]: {error}");
            }

            int stock;
            while (true)
            {
                Console.Write(_lang == "es" ? "Cantidad en stock: " : "Введите количество на складе: ");
                string input = Console.ReadLine() ?? "";
                if (LogisticsInventorySystem.Services.Validator.ValidateNumber(input, 0, out stock, out string error)) break;
                Console.WriteLine($"[ERROR]: {error}");
            }

            int minStock;
            while (true)
            {
                Console.Write(_lang == "es" ? "Límite mínimo permitido: " : "Введите минимальный лимит: ");
                string input = Console.ReadLine() ?? "";
                if (LogisticsInventorySystem.Services.Validator.ValidateNumber(input, 0, out minStock, out string error)) break;
                Console.WriteLine($"[ERROR]: {error}");
            }

            _repository.AddProduct(name, stock, minStock);
            Console.WriteLine(_lang == "es" ? "\n¡Producto añadido con éxito!" : "\nПродукт успешно добавлен!");
            Console.ReadKey();
        }

        private static void ModifyStock()
        {
            Console.Clear();
            Console.WriteLine(_lang == "es" ? "--- MODIFICAR STOCK ---" : "--- ОБНОВЛЕНИЕ ОСТАТКОВ ---");

            int id;
            while (true)
            {
                Console.Write(_lang == "es" ? "ID del producto: " : "Введите ID продукта: ");
                string input = Console.ReadLine() ?? "";
                if (LogisticsInventorySystem.Services.Validator.ValidateNumber(input, 1, out id, out string error)) break;
                Console.WriteLine($"[ERROR]: {error}");
            }

            Product? product = _repository.GetProductById(id);
            if (product == null)
            {
                Console.WriteLine(_lang == "es" ? "[ERROR]: Producto no encontrado." : "[ОШИБКА]: Продукт не найден.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine(_lang == "es" ? $"Seleccionado: {product.Name} (Stock actual: {product.Stock})" : $"Выбран: {product.Name} (Остаток: {product.Stock})");

            int newStock;
            while (true)
            {
                Console.Write(_lang == "es" ? "Nuevo stock: " : "Введите новое количество: ");
                string input = Console.ReadLine() ?? "";
                if (LogisticsInventorySystem.Services.Validator.ValidateNumber(input, 0, out newStock, out string error)) break;
                Console.WriteLine($"[ERROR]: {error}");
            }

            product.UpdateStock(newStock); 
            Console.WriteLine(_lang == "es" ? "\n¡Stock actualizado!" : "\nЗапасы успешно обновлены!");
            Console.ReadKey();
        }

        private static void CheckReplenishments()
        {
            Console.Clear();
            Console.WriteLine(_lang == "es" ? "--- PRODUCTOS QUE NECESITAN REPOSICIÓN ---" : "--- ТРЕБУЕТСЯ ПОПОЛНЕНИЕ ---");
            
            var lowStockProducts = _repository.GetAllProducts().Where(p => p.NeedsReplenishment()).ToList();

            if (lowStockProducts.Count == 0)
            {
                Console.WriteLine(_lang == "es" ? "El nivel de stock es suficiente para todos los productos." : "Всех товаров на складе достаточно.");
            }
            else
            {
                foreach (var product in lowStockProducts)
                {
                    if (_lang == "es")
                        Console.WriteLine($"⚠ ALERTA -> ID: {product.Id} | {product.Name} (Stock: {product.Stock} de {product.MinRequiredStock} requeridos)");
                    else
                        Console.WriteLine($"⚠ ВНИМАНИЕ -> ID: {product.Id} | {product.Name} (Остаток: {product.Stock} из {product.MinRequiredStock} необходимых)");
                }
            }

            Console.WriteLine(_lang == "es" ? "\nPresione una tecla для возврата..." : "\nНажмите клавишу для возврата...");
            Console.ReadKey();
        }
    }
}