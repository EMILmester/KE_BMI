namespace KE_BMI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Diák> list = new List<Diák>();
            var sorok=File.ReadAllLines("BMI.txt", System.Text.Encoding.Latin1).Skip(1);
            foreach (var sor in sorok)
            {
                Console.WriteLine(sor);
                string[] darabok=sor.Split(';');
                string név = darabok[0];
                int életkor = int.Parse(darabok[1]);
                int magasság = int.Parse(darabok[2]);
                int testsúly = int.Parse(darabok[3]);
                Diák d=new Diák(név, életkor, magasság, testsúly);
                list.Add(d);
            }
        }
    }
}
