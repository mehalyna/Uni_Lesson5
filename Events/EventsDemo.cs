namespace Uni_Lesson5.Events
{
    // Custom EventArgs
    public class TemperatureChangedEventArgs : EventArgs
    {
        public double OldTemperature { get; set; }
        public double NewTemperature { get; set; }
        public DateTime TimeStamp { get; set; }
    }

    // Publisher class
    public class Thermostat
    {
        private double _temperature;

        // Event declaration
        public event EventHandler<TemperatureChangedEventArgs>? TemperatureChanged;

        public double Temperature
        {
            get => _temperature;
            set
            {
                if (_temperature != value)
                {
                    double oldTemp = _temperature;
                    _temperature = value;
                    OnTemperatureChanged(oldTemp, value);
                }
            }
        }

        protected virtual void OnTemperatureChanged(double oldTemp, double newTemp)
        {
            TemperatureChanged?.Invoke(this, new TemperatureChangedEventArgs
            {
                OldTemperature = oldTemp,
                NewTemperature = newTemp,
                TimeStamp = DateTime.Now
            });
        }
    }

    // Subscriber classes
    public class Display
    {
        public void OnTemperatureChanged(object? sender, TemperatureChangedEventArgs e)
        {
            Console.WriteLine($"[Display] Temperature changed from {e.OldTemperature}°C to {e.NewTemperature}°C");
        }
    }

    public class CoolingSystem
    {
        public void OnTemperatureChanged(object? sender, TemperatureChangedEventArgs e)
        {
            if (e.NewTemperature > 25)
            {
                Console.WriteLine($"[Cooling System] Temperature is {e.NewTemperature}°C - Activating cooling!");
            }
        }
    }

    public class Logger
    {
        public void OnTemperatureChanged(object? sender, TemperatureChangedEventArgs e)
        {
            Console.WriteLine($"[Logger] {e.TimeStamp:HH:mm:ss} - Temp: {e.OldTemperature}°C → {e.NewTemperature}°C");
        }
    }

    internal class EventsDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== EVENTS DEMO ===\n");

            // Create publisher
            Thermostat thermostat = new Thermostat();

            // Create subscribers
            Display display = new Display();
            CoolingSystem cooling = new CoolingSystem();
            Logger logger = new Logger();

            // Subscribe to event
            thermostat.TemperatureChanged += display.OnTemperatureChanged;
            thermostat.TemperatureChanged += cooling.OnTemperatureChanged;
            thermostat.TemperatureChanged += logger.OnTemperatureChanged;

            // Trigger events
            Console.WriteLine("Setting temperature to 20°C:");
            thermostat.Temperature = 20;

            Console.WriteLine("\nSetting temperature to 28°C:");
            thermostat.Temperature = 28;

            Console.WriteLine("\nSetting temperature to 15°C:");
            thermostat.Temperature = 15;

            // Unsubscribe
            thermostat.TemperatureChanged -= cooling.OnTemperatureChanged;
            Console.WriteLine("\n[Cooling system unsubscribed]");

            Console.WriteLine("\nSetting temperature to 30°C:");
            thermostat.Temperature = 30;

            Console.WriteLine();
        }
    }
}