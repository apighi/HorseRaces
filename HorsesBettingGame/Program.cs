using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleTestingGrounds
{
    class Program
    {
        public static bool automated = false;

        public static int currentBalance = 100;
        public static int currentLoss = 0;
        public static string horseChosen = "";
        public static int currentBetAmount = 0;

        public static int currentSpiritPos = 0;
        public static int currentTumunkatPos = 0;
        public static int currentBobPos = 0;
        public static int currentPaolinoPos = 0;

        public static bool deadSpirit = false;
        public static bool deadTumunkat = false;
        public static bool deadBob = false;
        public static bool deadPaolino = false;


        private static Random ran = new Random();   // create once, reuse

        static void Main(string[] args)
        {
            HorseBettingGame();
        }

        private static void HorseBettingGame()
        {
            Console.WriteLine("Welcome to the Horse Race Betting Game!");
            Console.WriteLine("want it automated? (just hit enter for yes, and type something for no)");

            var auto = Console.ReadLine();
            if (auto == "")
            {
                automated = true;
                Console.WriteLine("automated on!");
            }
            else
                Console.WriteLine("automated off!");

            Console.WriteLine("");

            var betAmount = betting();
            horseChosen = horseing();
            finalPreparations(currentBetAmount, horseChosen);

            var preRaceChoice = Console.ReadLine();

            if (preRaceChoice == "")
                playTheGame(currentBetAmount, horseChosen);
            else
            {
                Console.WriteLine("Want to change:");
                Console.WriteLine("1] Betting amount");
                Console.WriteLine("2] Horse choice");

                var changeChoice = Console.ReadLine();

                if (changeChoice == "1")
                    betting();
                if (changeChoice == "2")
                    horseing();

                finalPreparations(currentBetAmount, horseChosen);
                playTheGame(currentBetAmount, horseChosen);
            }
        }

        private static void finalPreparations(int betAmount, string horseChosen)
        {
            Console.WriteLine("Now then, let's resume so far:");
            if (horseChosen != "5")
                Console.WriteLine("You choose to bet " + betAmount + "$ on the following horse " + horseChosen + ".");
            if (horseChosen == "5")
                Console.WriteLine("You choose to bet " + betAmount + "$ that all the horses would die somehow against all odds...");

            Console.WriteLine("");
            Console.WriteLine("If you are sure about the choices you made then let's proceed");
            Console.WriteLine("[Enter nothing] Proceed");
            Console.WriteLine("[Enter something] I changed my mind, i want to change something!");
        }

        private static string horseing()
        {
            Console.WriteLine("Now please choose your horse:");
            Console.WriteLine("1] - Spirit, The Wild One");
            Console.WriteLine("2] - Tumunkat, The First Runner");
            Console.WriteLine("3] - Bob, Not The Builder");
            Console.WriteLine("4] - Paolino, Il Paninaro di Quartiere");
            Console.WriteLine("5] - None, they will all die somehow");

            var horseChoice = Console.ReadLine();
            var chosenHorse = "";

            if (horseChoice == "1")
                chosenHorse = "Spirit, The Wild One";
            if (horseChoice == "2")
                chosenHorse = "Tumunkat, The First Runner";
            if (horseChoice == "3")
                chosenHorse = "Bob, Not The Builder";
            if (horseChoice == "4")
                chosenHorse = "Paolino, Il Paninaro di Quartiere";
            if (horseChoice == "5")
                chosenHorse = "None, they will all die somehow";

            horseChosen = chosenHorse;
            return chosenHorse;
        }

        private static int betting()
        {
            Console.WriteLine("To start please choose a betting amount:");
            Console.WriteLine("1] - 10$");
            Console.WriteLine("2] - 20$");
            Console.WriteLine("3] - 30$");
            Console.WriteLine("4] - 100$");
            Console.WriteLine("5] - ALL IN BABYYYY~");

            var bettingChoice = Console.ReadLine();
            var betAmount = 0;

            if (bettingChoice == "1")
                betAmount = 10;
            if (bettingChoice == "2")
                betAmount = 20;
            if (bettingChoice == "3")
                betAmount = 30;
            if (bettingChoice == "4")
                betAmount = 100;
            if (bettingChoice == "5")
                betAmount = currentBalance;

            if (betAmount > currentBalance)
            {
                Console.WriteLine("Choose a betting amount that is either less or at maximum the same as your balance please!");
                betting();
            }

            currentBetAmount = betAmount;
            return betAmount;
        }

        private static void playTheGame(int betAmount, string horseChoice)
        {
            // reset positions each race
            currentSpiritPos = 0;
            currentTumunkatPos = 0;
            currentBobPos = 0;
            currentPaolinoPos = 0;

            Console.Clear();
            Console.WriteLine("HORSE RACING - BETTING GAME");
            Console.WriteLine("+-----------------------------------------------------+");
            Console.WriteLine("|1] Spirit   [1]-|----------------------------|-------+");
            Console.WriteLine("|2] Tumunkat [2]-|----------------------------|-------+");
            Console.WriteLine("|3] Bob      [3]-|----------------------------|-------+");
            Console.WriteLine("|4] Paolino  [4]-|----------------------------|-------+");
            Console.WriteLine("+-----------------------------------------------------+");

            var winner = "no one";

            var spiritBase = "|1] Spirit   ";
            var tumunkatBase = "|2] Tumunkat ";
            var bobBase = "|3] Bob      ";
            var paolinoBase = "|4] Paolino  ";

            var limits = "+-----------------------------------------------------+";

            Console.WriteLine("");
            Console.WriteLine("Start?");
            Console.ReadLine();
            Console.Clear();

            var win = false;

            while (!win)
            {
                var spiritRoll = rollDice();
                var tumunkatRoll = rollDice();
                var bobRoll = rollDice();
                var paolinoRoll = rollDice();

                if(spiritRoll==-1)
                    deadSpirit = true;

                if(tumunkatRoll==-1) 
                    deadTumunkat = true;

                if(bobRoll==-1) 
                    deadBob = true;

                if(paolinoRoll==-1) 
                    deadPaolino = true;


                if(!deadSpirit)
                    currentSpiritPos += spiritRoll;

                if(!deadTumunkat)
                    currentTumunkatPos += tumunkatRoll;

                if(!deadBob)            
                    currentBobPos += bobRoll;

                if(!deadPaolino)
                    currentPaolinoPos += paolinoRoll;

                if (currentSpiritPos >= 31 || currentTumunkatPos >= 31 || currentBobPos >= 31 || currentPaolinoPos >= 31)
                {
                    win = true;
                    if (currentSpiritPos >= 31 && winner == "no one")
                        winner = "Spirit";

                    if (currentTumunkatPos >= 31 && winner == "no one")
                        winner = "Tumunkat";

                    if (currentBobPos >= 31 && winner == "no one")
                        winner = "Bob";

                    if (currentPaolinoPos >= 31 && winner == "no one")
                        winner = "Paolino";
                }

                var newSpiritRow = "";
                if(!deadSpirit)
                    newSpiritRow = spiritBase + calculateNewRow("1", currentSpiritPos);
                else
                    newSpiritRow = spiritBase + calculateNewRow("x", currentSpiritPos);

                var newTumunkatRow = "";
                if(!deadTumunkat)
                    newTumunkatRow = tumunkatBase + calculateNewRow("2", currentTumunkatPos);
                else
                    newTumunkatRow = tumunkatBase + calculateNewRow("x", currentTumunkatPos);

                var newBobRow = "";
                if(!deadBob)
                    newBobRow = bobBase + calculateNewRow("3", currentBobPos);
                else
                    newBobRow = bobBase + calculateNewRow("x", currentBobPos);

                var newPaolinoRow = "";
                if(!deadPaolino)
                    newPaolinoRow = paolinoBase + calculateNewRow("4", currentPaolinoPos);
                else
                    newPaolinoRow = paolinoBase + calculateNewRow("x", currentPaolinoPos);

                Console.WriteLine(limits);
                Console.WriteLine(newSpiritRow);
                Console.WriteLine(newTumunkatRow);
                Console.WriteLine(newBobRow);
                Console.WriteLine(newPaolinoRow);
                Console.WriteLine(limits);

                if(!deadSpirit)
                    Console.WriteLine("Spirit rolled: " + spiritRoll);
                else
                    Console.WriteLine("Spirit fucking died and is not moving anymore!");
                if (!deadTumunkat)
                    Console.WriteLine("Tumunkat rolled: " + tumunkatRoll);
                else
                    Console.WriteLine("Tumunkat fucking died m8");

                if (!deadBob)
                    Console.WriteLine("Bob rolled: " + bobRoll);
                else
                    Console.WriteLine("Bob fucking died oh shit man what the fuck!");

                if (!deadPaolino)
                    Console.WriteLine("Paolino rolled: " + paolinoRoll);
                else
                    Console.WriteLine("Paolino got shanked from a rival mafia paninaro!");

                if(deadSpirit && deadTumunkat && deadBob && deadPaolino)
                {
                    Console.WriteLine("All the fucking horses died man, it's all fucked!");
                    Console.ReadLine();

                    break;
                }   


                if (!win)
                {
                    if (!automated)
                        Console.ReadLine();

                    Thread.Sleep(350);
                    Console.Clear();
                }
            }

            if (deadSpirit && deadTumunkat && deadBob && deadPaolino)
                Console.WriteLine("The races finished with everyone dead!");
            else
                Console.WriteLine(winner + " wins the race!!!");
            
            Console.ReadLine();
        }

        private static string calculateNewRow(string thisHorseNumber, int newpos)
        {
            var baseRow = "----|----------------------------|-------+";
            var substringaprima = baseRow.Substring(0, newpos);
            var substringadopo = baseRow.Substring(newpos + 3);
            var newRow = substringaprima + "[" + thisHorseNumber + "]" + substringadopo;
            return newRow;
        }

        private static int rollDice()
        {
            var result = 1;
            var randonum = ran.Next(0, 21);   // 1 to 6 inclusive
            //result = randonum; 

            if(randonum == 0)
            {
                var lastChance = ran.Next(0, 5);
                if (lastChance == 0)
                    result = -1;
            }

            if (randonum > 0 && randonum < 5)
            {
                result = 0;
            }

            if (randonum > 4 && randonum < 10)
            {
                result = 1;
            }

            if (randonum > 9 && randonum < 15)
            {
                result = 2;
            }

            if (randonum > 14 && randonum < 20)
            {
                result = 3;
            }

            if (randonum == 20)
            {
                result = 5;
            }

            return result;
        }
    }
}
