using System.Text.Json;

namespace TwoMinuteMentor
{
    public class TwoMinuteMentor
    {
         static void Main(string[] args)
        {
            string json = File.ReadAllText("tips.json"); 
            List<string> tips = JsonSerializer.Deserialize<List<string>>(json);

            List<string> shortTips = tips.Where(FitsTwoMinutes).ToList();

            if (shortTips.Count == 0)
            {
                Console.WriteLine("No tips fit the two-minutes rule!");
                return; 
            }
            
            Random rnd = new Random();
            string selectedTip = shortTips[rnd.Next(shortTips.Count)];

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n Two Minute Mentor\n");
            Console.ResetColor();
            Console.WriteLine(selectedTip);
            
            Console.WriteLine("Press enter to continue...");
            Console.ReadKey();
            

        }

        private static bool FitsTwoMinutes(string tip)
        {
            int wordCount = tip.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
            double minutes = wordCount / 200.0;
            return minutes <= 2; 
        }
        
    }
}