using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using System;
using System.IO;
using System.Dynamic;


//Övning 1
// public class Produkt
// {
//     public string Namn { get; set; }
//     public int Pris { get; set; }

// }


// class Program
// {
//     static void Main(string[] args)
//     {
//         string jsonSträng = @"{""Namn"":""Kaffe"",""Pris"":100}";
//         Produkt kaffe = JsonSerializer.Deserialize<Produkt>(jsonSträng);
//         Console.WriteLine($"Produktens namn är: {kaffe.Namn}");
//         Console.WriteLine($"Produktens pris är: {kaffe.Pris}");

//     }
// }


//Övning 2

// public class Avdelning
// {
//     public string Namn { get; set; }
// }

// public class Anställd
// {
//     public string Namn { get; set; }
//     public Avdelning Avdelning { get; set; }
// }

// class Program
// {
//     static void Main(string[] args)
//     {
//         string jsonSträng = @"{""Namn"":""Åke"",""Avdelning"":{""Namn"":""IT""}}";
//         Anställd Åke = JsonSerializer.Deserialize<Anställd>(jsonSträng);
//         Console.WriteLine($"Den anställde heter: {Åke.Namn}");
//         Console.WriteLine($"Han jobbar på: {Åke.Avdelning.Namn}");
//     }
// }


//Övning 3

// public class Bil
// {
//     public string Märke { get; set; }
//     public int Årsmodell { get; set; }

// }

// class Program
// {
//     static void Main(string[] args)
//     {
//         var minBil = new Bil
//         {
//             Märke = "Porsche",
//             Årsmodell = 2025
//         };
//         Console.WriteLine($"Orginal år: {minBil.Årsmodell}");
//         var Options = new JsonSerializerOptions
//         {
//             WriteIndented = true
//         };
//         string jsonSträng = JsonSerializer.Serialize(minBil, Options);

//         Console.WriteLine(jsonSträng);
//     }
// }



//Övning 4

// class Recept
// {
//     public string Namn { get; set; }

// }

// class Program
// {
//     static void Main(string[] args)
//     {
//         string jsonSträng = @"[{""Namn"":""Pannkakor""},{""Namn"":""Köttbullar""}]";
//         List<Recept> Recepter = JsonSerializer.Deserialize<List<Recept>>(jsonSträng);
//         foreach (var recept in Recepter)
//         {
//             Console.WriteLine($"Receptets namn är: {recept.Namn}");
//         }
//     }
// }


//övning 5


// public class Inställningar
// {
//     public string Tema { get; set; }
//     public int Volym { get; set; }

// }

// class Program
// {
//     static void Main(string[] Args)
//     {
//         string FilNamn = "inställningar.json";
//         var MinaInställningar = new Inställningar
//         {
//             Tema = "Ljust läger",
//             Volym = 50

//         };
//         var Options = new JsonSerializerOptions
//         {
//             WriteIndented = true
//         };
//         string JsonSträng = JsonSerializer.Serialize(MinaInställningar, Options);
//         Console.WriteLine("Skriver detta till JSON:");
//         Console.WriteLine(JsonSträng);

//         File.WriteAllText(FilNamn, JsonSträng);
//         Console.WriteLine($"filen '{FilNamn}' har skapats");

       
//         Console.WriteLine($"\nLäser JSON-data från filen '{FilNamn}'...");
//         string lästJsonSträng = File.ReadAllText(FilNamn);

//         Console.WriteLine("Läste följande JSON:");
//         Console.WriteLine(lästJsonSträng);

       
//         var nyaInställningar = JsonSerializer.Deserialize<Inställningar>(lästJsonSträng);

       
//         Console.WriteLine($"\nDet nya objektet har tema: {nyaInställningar.Tema}");
//         Console.WriteLine($"Det nya objektet har volym: {nyaInställningar.Volym}");
//     }
// }