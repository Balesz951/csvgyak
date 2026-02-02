using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IEnumerable<Tanulok> asd =  Read("tanulok.csv");
            foreach (var item in asd)
            {
                Console.WriteLine($"{item.tanulo_neve}, {item.osztalya},{item.eletkora},{item.ev_vegi_atlag}, {item.feleves_atlag} ");
            }

        }


        private static IEnumerable<Tanulok> Read(string path)
        {
        var list = new List<Tanulok>();
            if (File.Exists(path))
            {

                using (var sr = new StreamReader(path))
                {
                    string header = sr.ReadLine();
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        var split = sr.ReadLine().Split(',');
                        if (split.Length < 5)
                            continue;


                        var name = split[0];
                        var osztaly = split[1].Trim();
                        var age = split[2].Trim();
                        var feleves_atlag = split[3].Trim().Replace(".",",");
                        var ev_vegi_atlag = split[4].Trim().Replace(".",",");

                        int parsedAged;
                        if (!Int32.TryParse(age, out parsedAged))
                            continue;

                        double parsedfelvev;
                        if (!Double.TryParse(feleves_atlag, out parsedfelvev))
                            continue;

                        double parsedevveg;
                        if (!Double.TryParse(ev_vegi_atlag, out parsedevveg))
                            continue;


                        list.Add(new Tanulok(name, osztaly, parsedAged, parsedfelvev, parsedevveg));



                    }


                }

            }
            return list;
        }


    }   

}
