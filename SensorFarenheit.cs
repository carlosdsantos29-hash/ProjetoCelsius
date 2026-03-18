using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoKelvin
{
    public class SensorCelsius
    {
        public double temperaturaCelsius {  get; set; }

        public SensorCelsius(double temp)
        {
           temperaturaCelsius = temp;
        }
        public double obtercelsius()
        {
            return temperaturaCelsius;
        }

    }
}
