using ProjetoKelvin;

public class Program
{
    private static void Main(string[] args)
    {
        SensorCelsius sensorcelsius = new SensorCelsius(25);

        CelsiusAdapter celsiusAdapter = new CelsiusAdapter(sensorcelsius);

        ISensorTemperatura sensor1 = celsiusAdapter;
        Console.WriteLine($"Sensor 1: {sensor1.obterkelvin():F1} K");

    }
}