namespace ConsoleApp_demo
{
    internal class Program
    {
        static void Main(string[] args)

        {
            int rightGuess = 0;
            int totalGuesses = 0;
            while (true)
            {
                int tal = new Random().Next(1, 3);
                Console.WriteLine("Gissa talet");
                int tries = 0;
                //int rightGuess = 0;
                int gissning = -5;

                for (int E = 0; E < 1; E++)
                {
                    Console.WriteLine("Gissa talet, du hade redan gisat " + rightGuess + " hade gjort " + totalGuesses + " försök. Gissa nytt tal mellan 1 och 20!");


                    while (gissning != tal && tries < 3)
                    {
                        gissning = Convert.ToInt32(Console.ReadLine());
                        totalGuesses++;
                        if (gissning < tal)
                        {

                            Console.WriteLine("Tal är för lågt");

                            tries++;
                        }
                        else if (gissning > tal)
                        {
                            Console.WriteLine("Tal är för högt");

                            tries++;
                        }

                        if (gissning == tal)
                        {
                            Console.WriteLine("Rätt! Svar är" + " " + tal + " " + "Du gissade på " + tries);
                            rightGuess++;


                        }

                        if (tries > 3)
                        {
                            Console.WriteLine("Du har använt alla dina försök! Rätt svar är " + " " + tal);

                        }
                        Console.WriteLine();

                    }


                }


            }



        }
    }
}

