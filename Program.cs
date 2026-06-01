using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace diak
{
    internal class Program
    {
        class Diak
        {
            public string Nev { get; set; }
            public List<int> Jegyek { get; set; } = new List<int>();


            public double Atlag()
            {
                if (Jegyek.Count == 0)
                    return 0;

                return Jegyek.Average();
            }


        }

        class program
        {
            static List<Diak> diakok = new List<Diak>();

            static void Main(string[] args)
            {
                while (true)
                {
                    Console.Clear();

                    Console.WriteLine("Diák nyilvántartó");
                    Console.WriteLine("1. Diák hozzáadás");
                    Console.WriteLine("2. Jegy hozzáadás");
                    Console.WriteLine("3. Legjobb tanuló");
                    Console.WriteLine("4. Kilépés");

                    Console.Write("Választás: ");

                    string valasztas = Console.ReadLine();

                    switch (valasztas)
                    {
                        case "1":
                            Diakhozzaadas();
                            break;
                        case "2":
                            Jegyhozzaadas();
                            break;
                        case "3":
                            Legjobbtanulo();
                            break;
                        case "4":
                            return;

                        default:
                            Console.WriteLine("Hibás választás!");
                            break;
                    }
                }
            }

            static void Diakhozzaadas()
            {
                Console.Write("Név: ");
                string nev = Console.ReadLine();

                diakok.Add(new Diak { Nev = nev });
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Diák hozzáadva");
                Console.ForegroundColor= ConsoleColor.White;
                
                Console.WriteLine("\nNyomj egy gombot a visszatéréshez!");
                Console.ReadLine();
                return;
            }

            static void Jegyhozzaadas()
            {
                if (diakok.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Nincs egyetlen diák sem!");

                    Console.ForegroundColor= ConsoleColor.White;

                    Console.WriteLine("\nNyomj egy gombot a visszatéréshez!");
                    Console.ReadLine();
                    return;
                }

                for (int i = 0; i < diakok.Count; i++)
                {
                    Console.WriteLine($" {i + 1}.{diakok[i].Nev}");
                }

                Console.Write("Válasz egy diákot: ");
                int sorszam = int.Parse(Console.ReadLine()) - 1;

                if (sorszam >= 0 && sorszam < diakok.Count)
                {
                    Console.Write("Jegy:");
                    int jegy = int.Parse(Console.ReadLine());

                    if(jegy > 5)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Érvénytelen érték (1 - 5)!");
                        
                        Console.WriteLine("\nNyomj egy gombot a visszatéréshez!");
                        Console.ReadLine();
                        Console.ForegroundColor = ConsoleColor.White;
                        return;
                    }
                    else
                    {
                        diakok[sorszam].Jegyek.Add(jegy);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Jegy hozzáadva!");

                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("\nNyomj egy gombot a visszatéréshez!");
                        Console.ReadLine();
                        return;
                    }

                        
                }
            }

            static void Legjobbtanulo()
            {
                if (diakok.Count == 0)
                {
                    Console.WriteLine("Nincs benne diák!");

                    Console.WriteLine("\nNyomj egy gombot a visszatéréshez!");
                    Console.ReadLine();
                    return;
                }

                else { 
                Diak legjobb = diakok.OrderByDescending(d => d.Atlag()).First();
                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine($"A legjobb tanuló: {legjobb.Nev}");
                Console.WriteLine($"Átlaga: {legjobb.Atlag()}");

                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine("\nNyomj egy gombot a visszatéréshez!");
                Console.ReadLine();
                return;
                }

            }

            

            

        }
    }
}
