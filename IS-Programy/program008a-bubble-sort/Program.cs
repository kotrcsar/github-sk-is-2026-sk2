using System.Diagnostics;

string again = "a";

while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("****************************");
    Console.WriteLine("***** Generátor - řazení pomocí Bubble Sort *****");
    Console.WriteLine("****************************");
    Console.WriteLine("******* Sára Kotrčová ********");
    Console.WriteLine("****************************");
    Console.WriteLine();

    // Vstup pro počet generovaných čísel
    Console.Write("Zadejte počet generovaných (celé číslo): ");
    int n;
    while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste kladné celé číslo. Zadejte první číslo znovu: ");
    }

    // Vstup pro dolní mez
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int LowerBound;
    while (!int.TryParse(Console.ReadLine(), out LowerBound))
    {
        Console.Write("Nezadali jste celé kladné číslo. Zadejte poslední číslo znovu: ");
    }

    // Vstup pro horní mez
    Console.Write("Zadejte horní mez (kladné celé číslo): ");
    int UpperBound;
    while (!int.TryParse(Console.ReadLine(), out UpperBound) || UpperBound < LowerBound)
    {
        Console.Write("Nezadali jste celé kladné číslo nebo je horní mez menší než dolní mez. Zadejte poslední číslo znovu: ");
    }

   // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine($"Počet pseudonáhodných čísel: {n}: Dolní mez: {LowerBound}; Horní mez: {UpperBound}");
    Console.WriteLine("====================================");
    Console.WriteLine();

    //deklerace pole a alokace v paměti
    int [] myRanNumbs = new int [n];

    //inicializace generátoru náhodných čísel
    Random MyRandNumb = new Random ();
    //Random MyRandNumb = new Random (50): //Pevný seed pro testovací účely

   
   Console.Write("Generovaná čísla:");
    for(int i = 0; i < myRanNumbs.Length; i++ )
    {
        //Generování i-tého náhodného čísla
        myRanNumbs[i] = MyRandNumb.Next(LowerBound, UpperBound+1);
        Console.Write($"{myRanNumbs[i]};");

    
    }

    long numberCompare = 0;
    long numberChange = 0;

    //stopky
    Stopwatch myStopwatch = new Stopwatch();
    myStopwatch.Start();

    //vnejsi cykluus
    for(int i = 0 ; i < n - 1 ; i++ )
    {
    //vnitřní cyklus: porovnává sousední prvky
    for(int j = 0 ; j < n - 1 - i ; j++ )
        {
            if(myRanNumbs[j] > myRanNumbs[j+1])
            {
                int tmp = myRanNumbs[j+1];
                myRanNumbs[j+1] = myRanNumbs[j];
                myRanNumbs[j] = tmp;

                numberChange++;

            }
        }
    }

    myStopwatch.Stop();



    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine($"Konec řazení");
    Console.WriteLine("====================================");
    Console.WriteLine();


    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine($"Výpis seřazeného pole pomocí algoritmu Bubble Sort: ");
    for(int i = 0; i < n; i++)
    {
        Console.Write($"{myRanNumbs[i]}");

    }
    Console.WriteLine("====================================");
    Console.WriteLine();

     Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine($"Analýza algoritmu Bubble Sort: ");
    Console.WriteLine($"Počet porovnání: {numberCompare}");
    Console.WriteLine($"Počet výměn: {numberChange}");
    Console.WriteLine($"Čas potřebný k na seřazení pomocí Bubble Sortu: {myStopwatch}");
    Console.WriteLine("====================================");
    Console.WriteLine();


 Console.WriteLine();
 Console.Write("Pro opakování programu stiskněte 'a' a potvrďte klávesou Enter: ");
 again = Console.ReadLine() ?? "";

 }

  