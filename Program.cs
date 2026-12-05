using System;

namespace NotatkiKonsola
{
    /// <summary>
    /// 14 numer
    /// Nazwa klasy: Notatka
    /// Opis: Reprezentuje notatkę przechowującą tytuł, treść oraz identyfikator
    ///       oparty na statycznym liczniku utworzonych obiektów.
    /// Pola:
    ///   - licznikNotatek (private static int) – statyczny licznik utworzonych notatek (niewidoczny dla klas potomnych)
    ///   - identyfikator (private readonly int) – identyfikator notatki (niewidoczny dla klas potomnych)
    ///   - tytul (protected string) – tytuł notatki (widoczny dla klas potomnych)
    ///   - tresc (protected string) – treść notatki (widoczny dla klas potomnych)
    /// Metody:
    ///   - Notatka(string tytul, string tresc) – zwiększa licznik, przypisuje identyfikator, zapisuje tytuł i treść
    ///   - Wyswietl() – wyświetla tytuł i treść notatki w czytelnej formie
    ///   - Diagnostyka() – wyświetla wszystkie pola obiektu oddzielone średnikami
    /// Autor: Jakub Popiela
    /// </summary>
    public class Notatka
    {
        private static int licznikNotatek = 0;
        private readonly int identyfikator;
        protected string tytul;
        protected string tresc;

        public Notatka(string tytul, string tresc)
        {
            licznikNotatek++;
            identyfikator = licznikNotatek;
            this.tytul = tytul;
            this.tresc = tresc;
        }

        public void Wyswietl()
        {
            Console.WriteLine($"Tytuł: {tytul}");
            Console.WriteLine($"Treść: {tresc}");
        }

        public void Diagnostyka()
        {
            Console.WriteLine($"{licznikNotatek};{identyfikator};{tytul};{tresc}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Notatka notatka1 = new Notatka(
                "Notatka testowa 1",
                "Pierwsza notatka sprawdzająca działanie licznika i metod."
            );

            Notatka notatka2 = new Notatka(
                "Notatka testowa 2",
                "Druga notatka sprawdzająca identyfikator oraz format diagnostyczny."
            );

            Console.WriteLine("--- Obiekt 1 ---");
            notatka1.Wyswietl();
            notatka1.Diagnostyka();

            Console.WriteLine();

            Console.WriteLine("--- Obiekt 2 ---");
            notatka2.Wyswietl();
            notatka2.Diagnostyka();
        }
    }
}