Console.WriteLine("------------------------------------------");
Console.WriteLine("Willkommen zu meinem Hausaufgaben - Planer");
Console.WriteLine("------------------------------------------");

while (true)
{
    Console.WriteLine("Für welchen Tag der Woche willst du zuerst planen?");
    string hausaufgaben = Console.ReadLine();

    if (hausaufgaben == "Montag")
    {
        Console.WriteLine("Welche Fächer willst du lernen?");
        break;
    }
    else if (hausaufgaben == "Dienstag")
    {
        Console.WriteLine("Welche Fächer willst du lernen?");
        break;
    }
    else if (hausaufgaben == "Mittwoch")
    {
        Console.WriteLine("Welche Fächer willst du lernen?");
        break;
    }
    else if (hausaufgaben == "Donnerstag")
    {
        Console.WriteLine("Welche Fächer willst du lernen?");
        break;
    }
    else if (hausaufgaben == "Freitag")
    {
        Console.WriteLine("Welche Fächer willst du lernen?");
        break;
    }
    else if (hausaufgaben == "Samstag")
    {
        Console.WriteLine("Welche Fächer willst du lernen?");
        break;
    }
    else if (hausaufgaben == "Sonntag")
    {
        Console.WriteLine("Welche Fächer willst du lernen?");
        break;
    }
    else
    {
        Console.WriteLine("Probiere nochmal den Wochentag einzugeben");
    }
}