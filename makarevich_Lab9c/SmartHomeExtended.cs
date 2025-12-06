using System;
using Newtonsoft.Json;

namespace SmartHomeExtended
{
    public class SmartLight
    {
        public bool IsOn { get; private set; }
        public int Brightness { get; set; } = 100;

        public event Action<string> OnStateChanged;

        public void Toggle()
        {
            IsOn = !IsOn;
            OnStateChanged?.Invoke(IsOn ? "Свет включён" : "Свет выключен");

            string json = JsonConvert.SerializeObject(this);
            Console.WriteLine($"Состояние лампы (JSON): {json}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            SmartLight light = new SmartLight();
            light.OnStateChanged += (message) => Console.WriteLine($"[УВЕДОМЛЕНИЕ] {message}");

            light.Toggle();
            light.Toggle();

            string json = "{\"IsOn\":true,\"Brightness\":80}";
            var deserializedLight = JsonConvert.DeserializeObject<SmartLight>(json);
            Console.WriteLine($"Десериализовано: IsOn={deserializedLight?.IsOn}, Brightness={deserializedLight?.Brightness}");
        }
    }
}
