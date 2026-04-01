// ПР1_Махмудов_ООП_МДК0101

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ExportSystem
{
    #region Интерфейсы
    public interface IExportable
    {
        void Export(string data);
        string GetExportType();
    }

    public interface ICompressible
    {
        void Compress();
        string GetCompressionInfo();
    }

    public interface IValidatable
    {
        bool Validate(string data);
        string GetValidationError();
    }

    public interface IFormattable
    {
        string Format(string data);
        string GetFormatName();
    }

    public interface IAsyncOperation
    {
        Task ExecuteAsync(string data);
        bool IsAsyncSupported { get; }
    }
    #endregion

    #region Базовый класс экспорта
    public abstract class BaseExport : IExportable, IValidatable, IFormattable
    {
        public string ExportType { get; protected set; }
        protected List<string> errors = new List<string>();

        public abstract void Export(string data);
        public string GetExportType() => ExportType;

        public virtual bool Validate(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
            {
                errors.Add("Данные не могут быть пустыми");
                return false;
            }
            return true;
        }

        public string GetValidationError() 
        {
            return errors.Count > 0 ? string.Join(", ", errors) : "Ошибок нет";
        }

        public abstract string Format(string data);
        public abstract string GetFormatName();
    }
    #endregion

    #region Конкретные экспортеры
    public class PdfExport : BaseExport, ICompressible, IAsyncOperation
    {
        public PdfExport()
        {
            ExportType = "PDF";
        }

        public override void Export(string data)
        {
            if (!Validate(data)) return;
            
            string formatted = Format(data);
            Console.WriteLine($"📄 [PDF-ЭКСПОРТ] Создан PDF документ:");
            Console.WriteLine($"   Содержимое: {formatted}");
            Console.WriteLine($"   Размер: {data.Length * 2} байт");
            Console.WriteLine($"   Страниц: {data.Length / 50 + 1}");
        }

        public override string Format(string data)
        {
            return $"PDF стиль: {data.ToUpper()}";
        }

        public override string GetFormatName() => "PDF формат (заглавные буквы)";

        public void Compress()
        {
            Console.WriteLine($"🗜️ [PDF] Сжатие данных... Размер уменьшен на 30%");
        }

        public string GetCompressionInfo() => "Сжатие PDF: 30% экономии";

        public async Task ExecuteAsync(string data)
        {
            Console.WriteLine("⏳ Асинхронный PDF экспорт...");
            await Task.Delay(1000);
            Export(data);
            Console.WriteLine("✅ PDF экспорт завершен асинхронно");
        }

        public bool IsAsyncSupported => true;
    }

    public class ExcelExport : BaseExport, ICompressible
    {
        public ExcelExport()
        {
            ExportType = "Excel";
        }

        public override void Export(string data)
        {
            if (!Validate(data)) return;
            
            string formatted = Format(data);
            Console.WriteLine($"📊 [EXCEL-ЭКСПОРТ] Создана Excel таблица:");
            Console.WriteLine($"   Данные: {formatted}");
            Console.WriteLine($"   Ячеек: {data.Split(' ').Length}");
            Console.WriteLine($"   Листов: 1");
        }

        public override string Format(string data)
        {
            string[] words = data.Split(' ');
            return $"Таблица: " + string.Join(" | ", words);
        }

        public override string GetFormatName() => "Excel формат (таблица)";

        public void Compress()
        {
            Console.WriteLine($"🗜️ [Excel] Сжатие данных... Размер уменьшен на 40%");
        }

        public string GetCompressionInfo() => "Сжатие Excel: 40% экономии";
    }

    public class JsonExport : BaseExport, IAsyncOperation
    {
        public JsonExport()
        {
            ExportType = "JSON";
        }

        public override void Export(string data)
        {
            if (!Validate(data)) return;
            
            string formatted = Format(data);
            Console.WriteLine($"{{ [JSON-ЭКСПОРТ] Создан JSON файл:");
            Console.WriteLine($"   {formatted}");
            Console.WriteLine($"   Формат: ключ-значение");
        }

        public override string Format(string data)
        {
            return $"{{\"data\": \"{data}\", \"length\": {data.Length}}}";
        }

        public override string GetFormatName() => "JSON формат (ключ-значение)";

        public async Task ExecuteAsync(string data)
        {
            Console.WriteLine("⏳ Асинхронный JSON экспорт...");
            await Task.Delay(800);
            Export(data);
            Console.WriteLine("✅ JSON экспорт завершен асинхронно");
        }

        public bool IsAsyncSupported => true;
    }

    public class CsvExport : BaseExport
    {
        public CsvExport()
        {
            ExportType = "CSV";
        }

        public override void Export(string data)
        {
            if (!Validate(data)) return;
            
            string formatted = Format(data);
            Console.WriteLine($"📑 [CSV-ЭКСПОРТ] Создан CSV файл:");
            Console.WriteLine($"   {formatted}");
            Console.WriteLine($"   Разделитель: запятая");
        }

        public override string Format(string data)
        {
            string[] words = data.Split(' ');
            return string.Join(",", words);
        }

        public override string GetFormatName() => "CSV формат (разделитель запятая)";
    }

    public class XmlExport : BaseExport, ICompressible
    {
        public XmlExport()
        {
            ExportType = "XML";
        }

        public override void Export(string data)
        {
            if (!Validate(data)) return;
            
            string formatted = Format(data);
            Console.WriteLine($"📋 [XML-ЭКСПОРТ] Создан XML документ:");
            Console.WriteLine($"   {formatted}");
            Console.WriteLine($"   Корневой элемент: <data>");
        }

        public override string Format(string data)
        {
            return $"<?xml version=\"1.0\"?><data>{data}</data>";
        }

        public override string GetFormatName() => "XML формат (разметка)";

        public void Compress()
        {
            Console.WriteLine($"🗜️ [XML] Сжатие данных... Размер уменьшен на 35%");
        }

        public string GetCompressionInfo() => "Сжатие XML: 35% экономии";
    }
    #endregion

    class Program
    {
        static List<BaseExport> exporters = new List<BaseExport>();
        static string currentData = "";

        static void Main()
        {
            // Создаем экспортеры
            exporters.Add(new PdfExport());
            exporters.Add(new ExcelExport());
            exporters.Add(new JsonExport());
            exporters.Add(new CsvExport());
            exporters.Add(new XmlExport());

            Console.WriteLine("========================================");
            Console.WriteLine("        СИСТЕМА ЭКСПОРТА ДАННЫХ");
            Console.WriteLine("========================================");

            bool exit = false;
            while (!exit)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        EnterData();
                        break;
                    case "2":
                        ShowExporters();
                        break;
                    case "3":
                        ExportData();
                        break;
                    case "4":
                        ValidateData();
                        break;
                    case "5":
                        TestCompression();
                        break;
                    case "6":
                        TestAsyncExport();
                        break;
                    case "7":
                        ShowFormatExamples();
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Программа завершена. До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nНажмите любую клавишу...");
                    Console.ReadKey();
                }
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("        СИСТЕМА ЭКСПОРТА ДАННЫХ");
            Console.WriteLine("========================================");
            Console.WriteLine($"Текущие данные: {(string.IsNullOrEmpty(currentData) ? "не заданы" : currentData)}");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Ввести данные для экспорта");
            Console.WriteLine("2. Показать доступные форматы");
            Console.WriteLine("3. Экспортировать в выбранный формат");
            Console.WriteLine("4. Проверить валидность данных");
            Console.WriteLine("5. Тест сжатия данных");
            Console.WriteLine("6. Асинхронный экспорт");
            Console.WriteLine("7. Показать примеры форматирования");
            Console.WriteLine("0. Выход");
            Console.WriteLine("========================================");
            Console.Write("Выберите действие: ");
        }

        static void EnterData()
        {
            Console.WriteLine("\n=== ВВОД ДАННЫХ ===");
            Console.Write("Введите текст для экспорта: ");
            currentData = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(currentData))
            {
                currentData = "Тестовые данные для экспорта";
                Console.WriteLine($"Установлены данные по умолчанию: {currentData}");
            }
            else
            {
                Console.WriteLine($"✓ Данные сохранены: {currentData}");
            }
        }

        static void ShowExporters()
        {
            Console.WriteLine("\n=== ДОСТУПНЫЕ ФОРМАТЫ ЭКСПОРТА ===");
            
            for (int i = 0; i < exporters.Count; i++)
            {
                var exp = exporters[i];
                Console.WriteLine($"\n{i + 1}. {exp.GetExportType()}");
                Console.WriteLine($"   Формат: {exp.GetFormatName()}");
                
                // Дополнительные возможности
                if (exp is ICompressible)
                    Console.WriteLine($"   ✓ Поддерживает сжатие");
                if (exp is IAsyncOperation asyncExp && asyncExp.IsAsyncSupported)
                    Console.WriteLine($"   ✓ Поддерживает асинхронный экспорт");
            }
        }

        static void ExportData()
        {
            if (string.IsNullOrEmpty(currentData))
            {
                Console.WriteLine("\n❌ Сначала введите данные для экспорта (пункт 1)");
                return;
            }

            Console.WriteLine("\n=== ВЫБОР ФОРМАТА ===");
            for (int i = 0; i < exporters.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {exporters[i].GetExportType()}");
            }
            Console.Write("\nВыберите формат (1-5): ");

            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > 5)
            {
                Console.WriteLine("Неверный выбор!");
                return;
            }

            var exporter = exporters[choice - 1];
            
            Console.WriteLine($"\n--- ЭКСПОРТ В {exporter.GetExportType()} ---");
            exporter.Export(currentData);
            
            // Дополнительная возможность: сжатие
            if (exporter is ICompressible compressible)
            {
                Console.Write("\nПрименить сжатие? (да/нет): ");
                string answer = Console.ReadLine();
                if (answer?.ToLower() == "да")
                {
                    compressible.Compress();
                }
            }
        }

        static void ValidateData()
        {
            Console.WriteLine("\n=== ПРОВЕРКА ДАННЫХ ===");
            
            if (string.IsNullOrEmpty(currentData))
            {
                Console.WriteLine("❌ Нет данных для проверки");
                return;
            }

            Console.WriteLine($"Данные: {currentData}");
            Console.WriteLine($"Длина: {currentData.Length} символов");
            
            foreach (var exporter in exporters)
            {
                Console.WriteLine($"\n{exporter.GetExportType()} проверка:");
                if (exporter.Validate(currentData))
                {
                    Console.WriteLine($"  ✓ Данные валидны");
                }
                else
                {
                    Console.WriteLine($"  ✗ Ошибка: {exporter.GetValidationError()}");
                }
            }
        }

        static void TestCompression()
        {
            Console.WriteLine("\n=== ТЕСТ СЖАТИЯ ===");
            
            if (string.IsNullOrEmpty(currentData))
            {
                Console.WriteLine("❌ Сначала введите данные для экспорта (пункт 1)");
                return;
            }

            Console.WriteLine($"Исходные данные: {currentData}");
            Console.WriteLine($"Исходный размер: {currentData.Length} байт\n");

            foreach (var exporter in exporters)
            {
                if (exporter is ICompressible compressible)
                {
                    Console.Write($"{exporter.GetExportType()}: ");
                    compressible.Compress();
                }
            }
        }

        static async void TestAsyncExport()
        {
            Console.WriteLine("\n=== АСИНХРОННЫЙ ЭКСПОРТ ===");
            
            if (string.IsNullOrEmpty(currentData))
            {
                Console.WriteLine("❌ Сначала введите данные для экспорта (пункт 1)");
                return;
            }

            var asyncExporters = new List<IAsyncOperation>();
            foreach (var exporter in exporters)
            {
                if (exporter is IAsyncOperation asyncExp && asyncExp.IsAsyncSupported)
                {
                    asyncExporters.Add(asyncExp);
                }
            }

            if (asyncExporters.Count == 0)
            {
                Console.WriteLine("Нет доступных асинхронных экспортеров");
                return;
            }

            Console.WriteLine("Доступные асинхронные экспортеры:");
            for (int i = 0; i < asyncExporters.Count; i++)
            {
                var exp = asyncExporters[i] as BaseExport;
                Console.WriteLine($"{i + 1}. {exp?.GetExportType()}");
            }
            
            Console.Write("\nВыберите формат: ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > asyncExporters.Count)
            {
                Console.WriteLine("Неверный выбор!");
                return;
            }

            var selected = asyncExporters[choice - 1];
            await selected.ExecuteAsync(currentData);
        }

        static void ShowFormatExamples()
        {
            Console.WriteLine("\n=== ПРИМЕРЫ ФОРМАТИРОВАНИЯ ===");
            
            string testData = "Пример данных для экспорта";
            
            foreach (var exporter in exporters)
            {
                Console.WriteLine($"\n{exporter.GetExportType()}:");
                Console.WriteLine($"  {exporter.Format(testData)}");
            }
        }
    }
}
