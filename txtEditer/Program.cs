using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace txtEditer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Step 1: Ask for file path
                Console.WriteLine("Enter the full path of the text file:");
                string filePath = Console.ReadLine();

                // Step 2: Validate file path
                if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                {
                    Console.WriteLine("❌ Invalid file path. Please check and try again.");
                    return;
                }

                // Step 3: Read file content
                string content = File.ReadAllText(filePath);

                // Step 4: Regex to match [yyyy-mm-dd, hh:mm:ss]
                string pattern = @"\[\d{4}-\d{2}-\d{2},\s\d{2}:\d{2}:\d{2}\]\s?";
                string replaced = Regex.Replace(content, pattern, "");

                // Step 5: Save as edited.txt in the same folder
                string newFilePath = Path.Combine(Path.GetDirectoryName(filePath), "edited.txt");
                File.WriteAllText(newFilePath, replaced);

                Console.WriteLine($"File processed successfully. Saved as: {newFilePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ An error occurred: " + ex.Message);
            }
        }
    }
}
