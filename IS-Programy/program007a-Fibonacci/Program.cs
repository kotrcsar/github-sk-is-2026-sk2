Console.Clear();
string again = "a";
while(again.ToLower() == "a" )
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("**** Generátor - max a min - Fibonacciho posloupnost *****");
    Console.WriteLine("******************************************");
    Console.WriteLine("************** Sára Kotrčová ***************");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");

    Console.Write("Zadejte počet generovaných (kladné celé číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n<=0 )
    {
        Console.Write("Nezadali jste celé kladné celé číslo! Zadejte počet čísel znovu: ");
    }

    // Vstup pro dolní mez
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo! Zadejte dolní mez znovu: ");
    }

    // Vstup pro horní mez
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě pro dolní mez): ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Nezadali jste celé číslo nebo je horní mez menší než dolní mez! Zadejte horní mez znovu: ");
    }


    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("==================================");
    // Výpis zadaných hodnot do jednoho řádku
    Console.WriteLine($"Počet generovaných čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}");
    Console.WriteLine("==================================");
    Console.WriteLine();



    // Deklarace pole a alokace v paměti
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru náhodných čísel
    Random myRandNumb = new Random();
    // Random myRandNumb = new Random(50); // Pevný seed pro testovací účely

    Console.WriteLine("Generovaná čísla: ");
    for(int i = 0; i < myRandNumbs.Length; i++ )
    {
        // Generování i-tého náhodného čísla
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound+1);
        Console.Write($"{myRandNumbs[i]}; ");
    }


    // jádro

    // Hledání maxima, minima a jejich umístění
    int max = myRandNumbs[0]; // Předpokládáme, že nultý prvek v poli je maximem
    int min = myRandNumbs[0]; // Předpokládáme, že nultý prvek v poli je minimem
    int posMax = 0;
    int posMin = 0;

    for(int i = 1; i < n; i++)
    {
        if(myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
            posMax = i;     
        }

        if(myRandNumbs[i] < min)
        {
            min = myRandNumbs[i];
            posMin = i;
        }
    }

    Console.WriteLine();
    Console.WriteLine("==============================================");
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Pozice prvního maxima: {posMax}");
    Console.WriteLine($"Minimum: {min}");
    Console.WriteLine($"Pozice prvního minima: {posMin}");
    Console.WriteLine("==============================================");
    Console.WriteLine();
    Console.WriteLine($"Fibonacciho posloupnost: ");
    Console.WriteLine();

    // převod maxima do binární (dvojkové) soustavy

    // Ošetření speciálních případů (nula a záporná čísla)
    if(max == 0)
    {
        Console.Write($"Binární zápis maxima ({max}): 0");
    }
    else if(max < 0)
    {
        Console.Write("Maximum je záporné číslo - nebudeme převádět.");   
    }
    else 
    {

        int tempMax = max;

        int[] fibonacci = new int[32];
        fibonacci[0] = 0;
        fibonacci[1] = 1;


        for (int i = 2; tempMax > i; i++)
        {
            fibonacci[i] = fibonacci[i - 1] + fibonacci[i - 2];
        }   

        for (int i = 0; i < tempMax; i++)
        {
            Console.Write(fibonacci[i]);
        }
        Console.WriteLine();
    }
   

    // konec jádra

    // dotaz na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";

}   
