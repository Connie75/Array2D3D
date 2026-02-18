namespace Array2D3D
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[,] codici = new string[10, 5]
     {
      { "010","Mamma","1000","1","2"},
      { "020","021","10","5","3"},
      { "030","031","11","15","8"},
      { "100","Ha ha ha ","15","85","85"},
      { "230","331","15","77","88"},
      { "52","25", "89", "36", "0555"},
      { "60","12", "61", "002", "44"},
      { "63","400", "Ciao", "85", "058"},
      { "1000","255", "Luca", "255", "Moussa"},
      {"368", "205", "🎉", "Perso", "Vinto"}
     };


            codici[0, 0] = "235859515";
            codici[0, 3] = "Chiaro";
            codici[0, 2] = "Sole";
            codici[5, 1] = "Connie";
            codici[7, 4] = "Felice";
            codici[9, 0] = "Vincente";

            Console.WriteLine(codici[0, 0]);

            for (int riga = 0; riga < codici.GetLength(0); riga++)
            {
                Console.WriteLine($"Sono in riga {riga}");
                for (int colonna = 0; colonna < codici.GetLength(1); colonna++)
                {
                    Console.WriteLine($"Sono in colonna {colonna}");
                    Console.WriteLine($"Valore: {codici[riga, colonna]}");
                }

            }
        }
    }
}
