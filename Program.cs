namespace ConsoleApp1
{
    internal class Program
    {

        static List<Dictionary<string, object>> dolgozokBeolvasas()
        {

            List<Dictionary<string, object>> Fifa = new List<Dictionary<string, object>>();
            try
            {
                using (StreamReader sr = new StreamReader("fifa.txt"))
                {
                    sr.ReadLine();

                    string sor;
                    while ((sor = sr.ReadLine()) != null)
                    {
                        try
                        {
                            string[] adatok = sor.Split(';');
                            var csapat = new Dictionary<string, object>();
                            csapat["csapat"] = adatok[0];
                            csapat["helyezes"] = adatok[1];
                            csapat["valtozas"] = adatok[2];
                            csapat["pontszam"] = adatok[3];
                            Fifa.Add(csapat);
                        }
                        catch (Exception)
                        {
                            continue;
                        }
                    }
                }
            }
        
            catch (FileNotFoundException)
            {
                Console.WriteLine("nem található");
            }
            catch (Exception ex)
            {
                Console.WriteLine("a beolvasás során hiba " + ex.Message);
            }
            return Fifa;
        }

        static int csapatokszama(List<Dictionary<string, object>> Fifa)
        {
            return Fifa.Count;
        }

        static void Main()
        {
            List<Dictionary<string, object>> Mechwart_dolgozoi = dolgozokBeolvasas();
            Console.WriteLine("A vilagranglistan " + csapatokszama(Mechwart_dolgozoi));
        }
    }
}
