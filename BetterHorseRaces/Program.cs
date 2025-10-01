using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BetterHorseRaces
{
    internal class Program
    {
        static string RaceTemplate = 
            @"_____________________________________________|#|___" + System.Environment.NewLine +
            @"1)_|o|_______________________________________|#|___" + System.Environment.NewLine +
            @"2)_|o|_______________________________________|#|___" + System.Environment.NewLine +
            @"3)_|o|_______________________________________|#|___" + System.Environment.NewLine +
            @"4)_|o|_______________________________________|#|___" + System.Environment.NewLine +
            @"5)_|o|_______________________________________|#|___" + System.Environment.NewLine +
            @"_____________________________________________|#|___";

        static string cheat = "6";

        static int Racers = 20;

        static string generalEmptyRow =  @"_____________________________________________________________________________________|#|___" + System.Environment.NewLine;

        static string generalHorseRow =  @"*)__|o|______________________________________________________________________________|#|___" + System.Environment.NewLine;
        static string generalHorseRow2 = @"*)_|o|______________________________________________________________________________|#|___" + System.Environment.NewLine;

        static string generalFinishRow = @"*)___________________________________________________________________________________|#||o|" + System.Environment.NewLine;

        static List<string> Rowslist = new List<string>();

        static void Main(string[] args)
        {
            var HorseNumber = Presentation();
            var winner = Race(HorseNumber);
        }


        private static string Race(string HorseNumber)
        {
            //Console.WriteLine(RaceTemplate);

            var FirstFinish = false;

            var EveryoneFinish = false;

            var winner = "Nobody";

            List<string> NewRaceRows = new List<string>();

            string NewRaceString = "";

            

            NewRaceString += generalEmptyRow;

            int RacersFinished = 0;

            Random r = new Random();

            while (RacersFinished < Racers)
            {
                NewRaceRows.Clear();
                NewRaceRows.Add(generalEmptyRow);

                NewRaceString = "";
                NewRaceString += generalEmptyRow;

                for (int i=1;i<(Racers+1); i++)
                {
                    var adder = "";

                    int rando = r.Next(0, 4);

                    if (cheat != "" && i.ToString() == cheat)
                        rando = 2;

                    for(int j=0;j<rando;j++)
                        adder+= "_";

                    var thisrow = Rowslist[i];
                    
                    var thisRowSplit=thisrow.Split(new[] { "|o|" }, StringSplitOptions.None);

                    if (thisRowSplit[0].Contains("|#|"))
                    {
                        NewRaceRows.Add(generalFinishRow.Replace("*",i.ToString()));
                        NewRaceString += generalFinishRow.Replace("*", i.ToString());
                    }
                    else
                    {
                        var beforeRider = thisRowSplit[0];
                        var afterRider = thisRowSplit[1];
                        var newRow = "";
                        var thisfinished = false;
                        //check if rider reached finish
                        for (int j = 0; j < rando; j++)
                        {
                            if (afterRider[j] == '|')
                            {
                                afterRider = "___|#||o|" + Environment.NewLine;

                                if (!FirstFinish)
                                {
                                    FirstFinish = true;
                                    winner = i.ToString();
                                }

                                RacersFinished++;
                                thisfinished = true;
                            }
                        }

                        if (!thisfinished)
                        {
                            beforeRider += adder;
                            afterRider = afterRider.Substring(rando);
                            newRow = beforeRider + "|o|" + afterRider;
                        }
                        else
                        {
                            beforeRider += adder;
                            afterRider = afterRider.Substring(rando);
                            newRow = beforeRider + afterRider;
                        }
                        

                        // @"5)_|o|_______________________________________|#|__".Split(new[] { "|o|" }, StringSplitOptions.None);
                        // @"5)_","_______________________________________|#|__"
                        // @"5)_"+adder+"|o|"+("_______________________________________|#|__"-adder)
                        // "_______________________________________|#|__".substring(adder)

                        NewRaceRows.Add(newRow);
                        NewRaceString += newRow;
                    }
                        
                }
                NewRaceRows.Add(generalEmptyRow);//ending
                NewRaceString += generalEmptyRow;//ending

                Rowslist.Clear();
                foreach(var row in NewRaceRows)
                    Rowslist.Add(row);

                Console.Clear();
                Console.WriteLine(NewRaceString);
                //Console.WriteLine("Continue?");
                //Console.ReadLine();
                Thread.Sleep(200);
            }
            Console.WriteLine("The winner is: " + winner);
            Console.ReadLine();
            return winner;

        }


        private static string Presentation()
        {
            Console.WriteLine("Welcome to the Horse Races minigame!");
            
            

            string RowsString = "";
            RowsString += generalEmptyRow;
            Rowslist.Add(generalEmptyRow);

            for (int i = 1; i < (Racers + 1); i++)
            {
                var thisHorseRow = "";

                if (i <= 9)
                    thisHorseRow = generalHorseRow.Replace("*", i.ToString());

                if (i>9 && i<100)
                    thisHorseRow = generalHorseRow2.Replace("*", i.ToString());


                Rowslist.Add(thisHorseRow);
                RowsString += thisHorseRow;
            }

            Rowslist.Add(generalEmptyRow);
            RowsString += generalEmptyRow;

            Console.WriteLine(RowsString);

            Console.WriteLine("Please insert the number of your Horse and hit Enter:");
            Console.WriteLine("1~"+Racers);
            var HorseNumber = Console.ReadLine();
            return HorseNumber;
        }
    }
}
