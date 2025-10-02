namespace NumbersGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //välkomstmeddelande och kod som genererar ett slumpmässigt nummer 
            Console.WriteLine("Välkommen! Jag tänker på ett nummer. Kan du gissa vilket? Du får fem försök");
            Random random = new Random();
            int randomNumber = random.Next(1, 21);

            //havewon = false gör så att spelaren inte har vunnit spelet än eftersom att den inte än har börjat
            bool haveWon = false;

            // en for loop som håller koll på hur många försök spelaren har gjort eftersom att den inte ska få mer än 5 försök
            for (int i = 0; i < 5; i++)
            {
                string numberInput = Console.ReadLine();
                int guess = int.Parse(numberInput);

                // en if-sats som kollar om havewon är true och isåfall avslutas spelet
                if (CheckGuess (guess, randomNumber))
                {
                    haveWon = true;
                    break;
                }

            }
            
            // en if-sats som kollar om havewon är false och då säger den att man misslyckats 
            if (!haveWon)
            {
                Console.WriteLine("Tyvärr du lyckades inte gissa talet på fem försök");
            }

        }

        // en metod med en loop som returnerar en bool och som tar in värdena från guess och randomnumber för att jämföra
        // varje nummer användaren gissat på med det numret som slumpades och skriver antingen för högt, för lågt eller du gissade rätt.
        static bool CheckGuess(int guess, int randomNumber)
        {
            if (guess>randomNumber)
            {
                Console.WriteLine("Tyvärr du gissade för högt");
                return false;
            }
            else if (guess < randomNumber)
            {
                Console.WriteLine("Tyvärr du gissade för lågt");
                return false;
            }
            else
            {
                Console.WriteLine("Wohoo! Du gissade rätt!");
                return true;
            }
        }                                
    }
}
