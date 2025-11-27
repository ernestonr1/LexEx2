/*
LINQ: Language Integrated Query
Query: fråga
Integrated: integrerad
Language: språk

Den här filen har ändrats för att demonstrera hur git fungerar.
*/

using System.Linq;

List<int> Ints = new List<int> { 8, 22, 88, 1, 42, 12, 1000, 98, 70, 55 };

// Jag vill ha alla värden som är högre än 50.
List<int> AboveFifty = new List<int>();

//foreach(int Item in Ints)
//{
//    if(Item > 50)
//    {
//        AboveFifty.Add(Item);
//    }
//}

/*
Item => Item > 50: Item när Item är större än 50 ska vara med i resultatet.
Lambda expression (funktionell programmering)
AboveFifty2 innehåller resultatet av Ints.Where(Item => Item > 50).ToList();
AboveFifty2 är en ny lista.
*/
List<int> AboveFifty2 = Ints.OrderBy(Item => Item).ToList();
foreach(int Item in AboveFifty2)
{
    //Console.WriteLine(Item);
}

//Console.WriteLine("Numbers greater than 20 (List): " + string.Join(", ", AboveFifty2));

List<string> Strings = new List<string> { "bil", "träd", "God morgon", "Hus", "solen"};

//                                   Item => Item > 50
List<string> Results = Strings.Where( x => x.StartsWith("G") ).ToList();
Console.WriteLine(Results[0]);
Console.WriteLine();

List<string> OrderedStrings = Strings.OrderBy(x => x).ToList();
foreach(string Item in OrderedStrings)
{
    Console.WriteLine(Item);
}






















