using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoKelvin
{
    public class CelsiusAdapter : ISensorTemperatura
    {
       public SensorCelsius adapter {  get; set; }

        public CelsiusAdapter (SensorCelsius sensorcelsius)
        {
            adapter = sensorcelsius;
        }

        public double obterkelvin()
        {
            double celsius = adapter.obtercelsius();
            return celsius + 273.15;
        }
    }
}
