namespace Dolgozat_League_Of_Legends_Hősei_TátraiLevete
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Hos> lista = new List<Hos>();



            string[] sorok= File.ReadAllLines("champions2017_V3.txt");

            for (int i=1; i < sorok.Length; i++)
            {
                Hos h= new Hos(sorok[i]);
                lista.Add(h);
            }


            Console.WriteLine($"2. feladat: Az allomanyban {lista.Count} hos talalhato");


            Hos keresett = null;

            while (keresett == null)
            {
                Console.Write("3. feladat: Kérem adja meg a hős nevét: ");
                string nev = Console.ReadLine();

                foreach (Hos h in lista)
                {
                    if (h.Name.ToLower()== nev.ToLower())
                    {
                        keresett = h;
                    }
                }
            }
            Console.WriteLine($"{keresett.Name}  adat: Mozgási sebesség: {keresett.MoveSpeed}; Pancél: {keresett.Armor}; Kategória: {keresett.Category}");








            double max = 0;
            string maxnev = "";

            foreach (Hos h in lista)
            {
                if (h.Category == "Tank")
                {
                    double ertek = h.ArmorLevel(10);
                    if (ertek > max)
                    {
                        max = ertek;
                        maxnev = h.Name;
                    }
                }
            }

            Console.WriteLine($"5. feladat: 10. szinten a legnagyobb páncél értékkel rendelkező hős:{maxnev}; Páncél= {max}");

        }
    }
}
