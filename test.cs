void Main()
{
    long val = validateInput();

    multiplicationTable(val);
    Console.WriteLine("\n\nfactoriel");

    Console.Write(factoriel((val)));
}


void multiplicationTable(long val)
{
    for (int i = 1; i < 11; i++)
    {
        Console.WriteLine($"{val} * {i} = {val * i}");
    }
}

long validateInput()
{
    long val;

    do
    {
        Console.Write("Saisir une valeur (1-20): ");
        val = long.Parse(Console.ReadLine());

        if (val < 1 || val > 20)
        {
            Console.WriteLine("Ressayez...");
        }

    } while (val < 1 || val > 20);

    return val;
}

long factoriel(long val)
{

    long fact = 1;
    for (int i = 1; i <= val; i++)
    {
        fact = fact * i;
    }
    return fact;
}



Main();