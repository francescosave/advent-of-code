// Dasty Shed C# Program

using System.IO;




Dictionary<String, int> dizionario = new Dictionary<String, int>();

foreach (string riga in File.ReadLines("input.txt"))
{

    if ( dizionario.TryGetValue(riga, out int count) )
    {
        dizionario[riga] = dizionario[riga] + 1;
    }
    else
    {
        dizionario[riga] = 1;
    }

    //Console.WriteLine(riga);
}

/* print video dizionario
Console.WriteLine("Lunghezza\tOccorrenze");
foreach (var kvp in dizionario)
{
    Console.WriteLine($"{kvp.Key}\t\t{kvp.Value}");
}
*/



var lista = new List<(int dizionario, int Id)>();

foreach (var kvp in dizionario)
{
    lista.Add((kvp.Value, int.Parse(kvp.Key)));
}

lista.Sort((a, b) => b.dizionario.CompareTo(a.dizionario));

// Accesso chiaro: item.Occorrenze e item.Id


/* print video lista    
foreach (var item in lista)
{
    Console.WriteLine($"Occorrenze: {item.dizionario}\tId: {item.Id}");
}
*/

// calculate the product of the top three Ids
int result = lista[0].Id * lista[1].Id * lista[2].Id;

string message = $" 1){lista[0].Id.ToString()}({lista[0].dizionario}) + 2){lista[1].Id.ToString()}(({lista[1].dizionario})) + 3){lista[2].Id.ToString()}(({lista[2].dizionario})) = {result}"; 



Console.WriteLine(message);


/*
// Dasty Shed C# Program with order List
List<int> oggetto = new List<int>();


foreach (string riga in File.ReadLines("input.txt")) 
{
    oggetto.Add(int.Parse(riga));
    
}

oggetto.Sort();

foreach (int riga in oggetto)
{
    Console.WriteLine(riga);
}
*/



