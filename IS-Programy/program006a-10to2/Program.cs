﻿Console.Clear();
string again = "a";
while(again.ToLower() == "a" )
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("**** Generátor - max a min - binární + obrazec *****");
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

    // jádro 
    
    // deklarace pole a alokace v paměti
    int[] myRandNumbs = new int[n];

    // inicializace generátoru náhodných čísel
    Random myRandNumb = new Random();
    //Random MyRandNumb = new Random (50): //Pevný seed pro testovací účely

    Console.WriteLine("Generovaná čísla: ");
    for(int i = 0; i < myRandNumbs.Length; i++ )
    {
        // Generování i-tého náhodného čísla
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound+1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

 // Hledání maxima, minima a jejich umístění
    int max = myRandNumbs[0]; // předpokládáme, že nultý prvek v poli je maximem
    int min = myRandNumbs[0]; // předpokládáme, že nultý prvek v poli je minimem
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

     if (max == 0)
        Console.Write($"Binární zápis maxima ({max}): 0")
        else if (myRandNumbs[i] > 0)
         positivenumbs++;
        else

     int tempmax = max;

        int 
        int count = 0;


        while(tempmax > 0)
        {
        remainders[count] = tempmax % 2;

        tempmax = tempmax / 2;

        count++;
        }

        for(int i = count-1; i >=0; i--)
        {
        Console.WriteLine($"Binární zápis maxima ({max})");
        Console.WriteLine(remainders[i]);
        }



    Console.ForegroundColor = ConsoleColor.DarkMagenta;
    if (max >= 3)
    {
        // vnější cyklus řídí vykreslování jednotlivých řádků
        for(int i = 0; i < max; i++) {
        
            int spaces = 0;
            int stars = 0;

            if(i < max / 2)
            {
                spaces = i;
                stars = max  - (2 * i);
            }
            else 
            {
                // TO-DO - samostatně
                // určit mezery
                // určit hvězdičky
                // bude nutné u hvězdiček řešit zda je max liché nebo sudé
                
            }

            // Vykreslení úvodních mezer
            for(int sp = 0; sp < spaces; sp++)
            {
                Console.Write(" ");
            }


            // Vykreslení hvězdiček
            for(int st = 0; st < stars; st++)
            {
                Console.Write("*");
            }

            Console.WriteLine();

       
        }
        Console.ResetColor();

    }
    else
    {
        // Nebudeme vykreslovat
        Console.WriteLine("Maximum je menší než 3 => obrazec se nevykreslí");
    }



    // Konec jádra


    // dotaz na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";

}   