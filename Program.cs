using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_Poll_Voting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string candidate1 = "Dumby";
            string candidate2 = "Buboy";
            string candidate3 = "Bossing";

            int Dumbyvote = 0;
            int Buboyvote = 0;
            int Bossingvote = 0;

            Console.WriteLine("Enter who you want to vote: Dumby, Buboy, Bossing:");

            string[] votes = new string[10];

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Enter vote #{i + 1}: ");
                votes[i] = Console.ReadLine().Trim().ToLower();

                if (votes[i] == candidate1.ToLower())
                {
                    Dumbyvote++;
                }
                else if (votes[i] == candidate2.ToLower())
                {
                    Buboyvote++;
                }
                else if (votes[i] == candidate3.ToLower())
                {
                    Bossingvote++;
                }
                else
                {
                    Console.WriteLine("Ivalid Vote");
                }

            }
            Console.WriteLine("Result of Votes\n");

            Console.WriteLine($"Number of Votes for {candidate1}: {Dumbyvote}");
            Console.WriteLine($"Number of Votes for {candidate2}: {Buboyvote}");
            Console.WriteLine($"Number of Votes for {candidate3}: {Bossingvote}");

            if (Dumbyvote > Buboyvote && Dumbyvote > Bossingvote)
            {
                Console.WriteLine($"The winner is Candidate: {candidate1}");
            }
            else if (Buboyvote > Dumbyvote && Buboyvote > Bossingvote)
            {
                Console.WriteLine($"The winner is Candidate: {candidate2}");
            }
            else if (Bossingvote > Dumbyvote && Bossingvote > Buboyvote)
            {
                Console.WriteLine($"The winner is Candidate: {candidate3}");
            }
            else
            {
                Console.WriteLine($"Its a Tie");
            }
        }
    }
}
