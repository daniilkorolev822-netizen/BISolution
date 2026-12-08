using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISolution.Infrastructure
{
    public static class Logger
    {
        public static List<string> Entries { get; private set; } = new List<string>();


        public static void WriteLine(string entry) 
        {
            if (Entries.Count > 0)
            {
                Entries[^1] = Entries[^1] + entry;
            }
            else
            {
                Entries.Add(entry);
            }
            Entries.Add(string.Empty);
            Console.WriteLine(entry);
        }
        public static void Write(string entry) 
        {
            if (Entries.Count > 0)
            {
                Entries[^1] = Entries[^1] + entry;
            }
            else
            {
                Entries.Add(string.Empty);
            }
            Console.Write(entry);
        }
        public static void Export(string path) 
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllLines(path, Entries);
        }
    }
}
