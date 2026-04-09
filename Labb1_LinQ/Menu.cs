using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb1_LinQ
{
    internal class Menu
    {
        public static void UserChoice()
        {
            bool isRunning = true;

            while (isRunning)
            {

            Console.WriteLine("Välj ett nummer:");

            Console.WriteLine("1. Hämta alla produkter i kategorin \"Electronics\" och sortera dem efter pris (högst först)");
            Console.WriteLine("2. Lista alla leverantörer som har produkter med ett lagersaldo under 10 enheter");
            Console.WriteLine("3. Beräkna det totala ordervärdet för alla ordrar gjorda under den senaste månaden");
            Console.WriteLine("4. Hitta de 3 mest sålda produkterna baserat på OrderDetail-data");
            Console.WriteLine("5. Lista alla kategorier och antalet produkter i varje kategori");
            Console.WriteLine("6. Hämta alla ordrar med tillhörande kunduppgifter och orderdetaljer där totalbeloppet överstiger 1000 kr");
            Console.WriteLine("7. Stäng av programmet");

            var choice = HandleChoice(1,7);
            isRunning = userMenu(choice);
            }
        }
        public static bool userMenu(int choice)
        {
            switch (choice)
            {
                case 1:
                    GetInfo.ProductsInElectronics();
                    break;
                case 2:
                    GetInfo.StockQuantityUnderTen();
                    break;
                case 3:
                    GetInfo.TotalAmountLastMonth();
                    break;
                case 4:
                    GetInfo.MostSoldProducts();
                    break;
                case 5:
                    GetInfo.AllCategories();
                    break;
                case 6:
                    GetInfo.ExpensiveOrders();
                    break;
                default:
                    return false;
            }
            PressAnyKeyToContinue();
            return true;
        }

        public static int HandleChoice(int min, int max)
        {
            int userChoice;
            while(!int.TryParse(Console.ReadLine(), out userChoice) || userChoice < min || userChoice > max)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Du måste skriva ett nummer mellan {min} och {max}!");
                Console.ForegroundColor = ConsoleColor.White;
            }
            return userChoice;
        }

        public static void PressAnyKeyToContinue()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nTryck på en knapp för att fortsätta.");
            Console.ForegroundColor = ConsoleColor.White;
            Console.ReadKey();
            Console.Clear();
        }

    }
}
