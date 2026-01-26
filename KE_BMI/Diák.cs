using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KE_BMI
{
    public class Diák
    {
        public String Név { get; set; }
        public int Életkor { get; set; }
        public int Magasság { get; set; }
        public int Testsúly { get; set; }

        public Diák(string név, int életkor, int magasság, int testsúly)
        {
            Név = név;
            Életkor = életkor;
            Magasság = magasság;
            Testsúly = testsúly;
        }

        public override string? ToString()
        {
            return $"{Név} {Életkor}éves {Magasság}cm {Testsúly}kg";
        }

        public string BMI()
        {
            double magassagm = Magasság / 100.0;
            double BMI = Testsúly / (magassagm * magassagm);
            if (BMI < 18.5)
            {
                return "Sovány";
            }
            else if (BMI < 25)
            {
                return "Normál";
            }
            else if (BMI < 30)
            {
                return "Túlsúlyos";
            }
            else
            {
                return "Elhízott";
            }
        }
    }
}
