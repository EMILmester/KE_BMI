namespace KE_BMI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Diák> list = new List<Diák>();
            var sorok = File.ReadAllLines("BMI.txt", System.Text.Encoding.Latin1).Skip(1);
            foreach (var sor in sorok)
            {
                //Console.WriteLine(sor);
                string[] darabok = sor.Split(';');
                string név = darabok[0];
                int életkor = int.Parse(darabok[1]);
                int magasság = int.Parse(darabok[2]);
                int testsúly = int.Parse(darabok[3]);
                Diák d = new Diák(név, életkor, magasság, testsúly);
                list.Add(d);
            }

            foreach (var d in list)
            {
                Console.WriteLine(d);
            }
            Console.WriteLine("-----------");
            Console.WriteLine($"3. a, feladat: A diákok száma: {list.Count}");

            Diák legmagasabb = list[0];
            foreach (var diak in list)
            {
                if (diak.Magasság > legmagasabb.Magasság)
                {
                    legmagasabb = diak;
                }
            }
            Console.WriteLine($"3. b, feladat: Legmagasabb diák: " + $"{legmagasabb.Név}, magasság: {legmagasabb.Magasság} cm ");

            foreach (var d in list)
            {
                Console.WriteLine(d.Név + ": " + d.BMI());
            }

            double atlag = 0;
            foreach (var d in list)
            {
                atlag += d.Testsúly;
            }
            atlag /= list.Count;
            Console.WriteLine($"5. a, feladat: Átlagos testsúly:" + $"{atlag:F1} kg");

            int atlagsuly = 0;
            foreach (var d in list)
            {
                if (d.BMI() == "Normál")
                {
                    atlagsuly++;
                }
            }
            Console.WriteLine($"5. b, feladat: Egészséges diákok száma: {atlagsuly} darab");


            bool van = false;

            foreach (var d in list)
            {
                if (d.Név == "Tóth Éva")
                {
                    van = true;
                    break;
                }
            }

            if (van)
            {
                Console.WriteLine("5. c, feladat: Van.");
            }
            else
            {
                Console.WriteLine("5. c, feladat: Nincs.");
            }

            string fajlba = "nev;bmi\n";
            foreach (var d in list)
            {
                double magassagm = d.Magasság / 100.0;
                double BMI = d.Testsúly / (magassagm * magassagm);

                fajlba += $"{d.Név};{BMI:F1}\n";
            }
            File.WriteAllText("Egészséges.txt", fajlba);

        }
    }
}
