using System;
using MyClass;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using HtmlAgilityPack;
using System.Threading;

namespace OOPBasics
{
    public class Fruit
    {
        public string? Name { get; set; }
        public int Quantity { get; set; }
    }
    public delegate void MessageHandler(string text);
    public delegate void NumberHandler(int number);

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ЛАБОРАТОРНАЯ РАБОТА №9 ===\n");

            // Шаг 1. Использование библиотеки классов
            Console.WriteLine("--- Шаг 1: Библиотека классов ---");
            Person2 anton = new Person2("Anton");
            anton.Print();

            // Шаг 2.1 Newtonsoft.Json
            Console.WriteLine("\n--- Шаг 2.1: Newtonsoft.Json ---");
            Fruit apple = new() { Name = "Яблоко", Quantity = 5 };

            // Сериализация в JSON
            string json = JsonConvert.SerializeObject(apple);
            Console.WriteLine("В JSON: " + json);

            // Десериализация обратно
            var deserialized = JsonConvert.DeserializeObject<Fruit>(json);
            Console.WriteLine($"Объект: {deserialized?.Name} – {deserialized?.Quantity} шт.");

            static async Task Main(string[] args)
            {
                DemonstrateNull();

                // Шаг 5. Делегаты
                DemonstrateDelegates();

                // Шаг 6. События
                DemonstrateEvents();

                // Шаг 9. Мини-проект «Умный дом»
                DemonstrateSmartHome();

                // Шаг 2.2 HtmlAgilityPack (в конце, так как требует ввода)
                await DemonstrateHtmlAgilityPack();

                // Самостоятельные задания
                ExecuteTasks();

                // Шаг 2.2 HtmlAgilityPack
                Console.WriteLine("\n--- Шаг 2.2: HtmlAgilityPack ---");
                Console.Write("Введите URL сайта: ");
                string? url = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(url))
                {
                    try
                    {
                        HttpClient client = new HttpClient();
                        string html = await client.GetStringAsync(url);

                        HtmlDocument doc = new HtmlDocument();
                        doc.LoadHtml(html);

                        var titleNode = doc.DocumentNode.SelectSingleNode("//title");

                        if (titleNode != null)
                        {
                            Console.WriteLine($"Заголовок страницы: {titleNode.InnerText}");
                        }
                        else
                        {
                            Console.WriteLine("Заголовок страницы не найден");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Ошибка: " + ex.Message);
                    }
                }
                else
                {
                    Console.WriteLine("URL не может быть пустым.");
                }

                static void DemonstrateNull()
                {
                    Console.WriteLine("\n--- Шаг 3-4: Null и типы ---");

                    // Ссылочные типы
                    string nonNullableName = "Ария"; // Не может быть null
                    string? nullableName = null; // Может быть null

                    Console.WriteLine(nullableName?.Length); // Безопасный вызов через ?.

                    // Оператор ?? (null-объединения)
                    string? name = null;
                    string result = name ?? "Default";
                    Console.WriteLine($"Результат: {result}");

                    // Значимые типы с null
                    int? val = null;
                    IsNull(val); // null
                    val = 22;
                    IsNull(val); // 22

                    // Методы, возвращающие null
                    var user = GetUserName(2);
                    Console.WriteLine(user?.ToUpper()); // Проверка на null через ?

                    // Парсинг ввода
                    string? input = Console.ReadLine(); // Возвращает string?
                    if (input != null)
                        Console.WriteLine($"Вы ввели: {input}");
                    else
                        Console.WriteLine("Вы ничего не ввели!");

                    // Работа с коллекциями
                    System.Collections.Generic.List<string?> names = new() { "Anna", null, "Bob" };
                    foreach (var n in names)
                    {
                        Console.WriteLine(n?.Length ?? 0); // Если null, выведет 0
                    }

                    // System.Nullable<T>
                    int? number = null;
                    Console.WriteLine(number.GetValueOrDefault()); // 0
                    Console.WriteLine(number.GetValueOrDefault(10)); // 10

                    number = 15;
                    Console.WriteLine(number.GetValueOrDefault()); // 15
                    Console.WriteLine(number.GetValueOrDefault(10)); // 15
                }

                static void IsNull(int? obj)
                {
                    if (obj == null)
                        Console.WriteLine("null");
                    else
                        Console.WriteLine(obj);
                }

                static string? GetUserName(int id)
                {
                    return id == 1 ? "Alice" : null;
                }
            }
            static void ShowMessage(string message)
            {
                Console.WriteLine($"Сообщение: {message}");
            }

            static void Double(int num) => Console.WriteLine($"Удвоено: {num * 2}");

            static void Square(int num) => Console.WriteLine($"Квадрат: {num * num}");

            static void DemonstrateDelegates()
            {
                Console.WriteLine("\n--- Шаг 5: Делегаты ---");

                // Пример 1: MessageHandler
                MessageHandler handler = ShowMessage;
                handler("Привет, мир!");

                // Пример 2: NumberHandler
                NumberHandler numberHandler = Double;
                numberHandler += Square;
                numberHandler(5);
            }

            static void ShowGameOver() => Console.WriteLine("GAME OVER");

            static void DemonstrateEvents()
            {
                Console.WriteLine("\n--- Шаг 6: События ---");

                Player player = new Player();
                // Подписываемся на событие
                player.OnDeath += () => Console.WriteLine("Враги празднуют победу!");
                player.OnDeath += ShowGameOver;

                player.TakeDamage(100); // Убиваем игрока
            }
            static void DemonstrateSmartHome()
            {
                Console.WriteLine("\n--- Шаг 9: Умный дом ---");

                // Создаем датчики
                var tempSensor = new TemperatureSensor();
                var motionSensor = new MotionSensor();
                var smartLight = new SmartLight();

                // Подписываем методы на события
                tempSensor.OnOverheat += Notifier.SendTemperatureAlert;
                motionSensor.OnMotionDetected += Notifier.LogMotionEvent;
                motionSensor.OnMotionDetected += smartLight.TurnOn;

                // Симуляция работы датчиков
                Console.WriteLine("=== Симуляция умного дома ===");
                tempSensor.CheckTemperature(15); // Норма
                tempSensor.CheckTemperature(35); // Перегрев -> вызовет OnOverheat
                motionSensor.DetectMotion(false); // Ничего
                motionSensor.DetectMotion(true); // Движение -> вызовет OnMotionDetected

                Thread.Sleep(3000);
                smartLight.TurnOff();
            }

            static async Task DemonstrateHtmlAgilityPack()
            {
                Console.WriteLine("\n--- Шаг 2.2: HtmlAgilityPack ---");
                Console.Write("Введите URL сайта: ");
                string? url = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(url))
                {
                    try
                    {
                        HttpClient client = new HttpClient();
                        string html = await client.GetStringAsync(url);

                        HtmlDocument doc = new HtmlDocument();
                        doc.LoadHtml(html);

                        var titleNode = doc.DocumentNode.SelectSingleNode("//title");

                        if (titleNode != null)
                        {
                            Console.WriteLine($"Заголовок страницы: {titleNode.InnerText}");
                        }
                        else
                        {
                            Console.WriteLine("Заголовок страницы не найден");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Ошибка: " + ex.Message);
                    }
                }
                else
                {
                    Console.WriteLine("URL не может быть пустым.");
                }
            }

            static void ExecuteTasks()
            {
                Console.WriteLine("\n=== САМОСТОЯТЕЛЬНЫЕ ЗАДАНИЯ ===");

                // Задание 3
                Task3_Delegates();

                // Задание 4
                Task4_Events();

                // Задание 5
                Task5_Null();
            }
        }

        // Задание 3 — Делегаты
        public delegate void Logger(string message);

        static void LogToConsole(string message)
        {
            Console.WriteLine($"[LOG] {message}");
        }

        static void Task3_Delegates()
        {
            Console.WriteLine("\n--- Задание 3: Делегаты ---");
            Logger logger = LogToConsole;
            logger("Тестовое сообщение через делегат");
        }

        // Задание 4 — Событие в классе
        class Thermometer
        {
            public event Action<string> TemperatureTooHigh;

            public void Measure(int value)
            {
                if (value > 100)
                {
                    TemperatureTooHigh?.Invoke($"Температура {value}°C слишком высокая!");
                }
            }
        }

        static void Task4_Events()
        {
            Console.WriteLine("\n--- Задание 4: События ---");
            Thermometer thermometer = new Thermometer();
            thermometer.TemperatureTooHigh += (message) => Console.WriteLine($"[ПРЕДУПРЕЖДЕНИЕ] {message}");

            thermometer.Measure(95);
            thermometer.Measure(105);
        }

        // Задание 5 — Работа с null
        static void PrintLength(string? input)
        {
            if (input != null)
            {
                Console.WriteLine($"Длина строки: {input.Length}");
            }
            else
            {
                Console.WriteLine("Строка отсутствует (null)");
            }
        }

        static void Task5_Null()
        {
            Console.WriteLine("\n--- Задание 5: Работа с null ---");
            PrintLength("Hello World");
            PrintLength(null);
        }
    }
    }

