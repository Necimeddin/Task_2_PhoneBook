using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video6
{
    public class Program
    {
        static void Main(string[] args)
        {
            #region Dictionary 1ci tapsiriq
            //Dictionary<string, string> CountryCapital = new Dictionary<string, string>();
            //for (int i = 1; i <= 3; i++)
            //{
            //    Console.WriteLine($"Olke adini yaz {i + 1 / 3}");
            //    string country = Console.ReadLine();

            //    Console.WriteLine("Paytaxt adini yaz");
            //    string capital = Console.ReadLine();
            //    CountryCapital.Add(country, capital);
            //}
            //Console.WriteLine("Olke ve paytaxst adlari elave olundu");

            //Console.WriteLine("Butun olke ve paytaxtlar ucun 'all' yaz");
            //string SearchCountryName = Console.ReadLine();

            //if (SearchCountryName.ToLower().Trim() == "all")
            //{
            //    Console.WriteLine("Butun olke ve paytaxtlar");
            //    foreach (KeyValuePair<string, string> item in CountryCapital)
            //    {
            //        Console.WriteLine($"Olke: {item.Key},  paytaxt: {item.Value}");
            //    }
            //}
            //else if (SearchCountryName != "all")
            //{
            //    Console.WriteLine("Paytaxtini tapmaq istediyin olkenin adini yaz");
            //}
            #endregion

            #region Queue 2ci tapsiriq
            //Queue<string> queue = new Queue<string>();
            //Console.WriteLine("Ad daxil edin");
            //string name = Console.ReadLine();
            //{
            //    if (queue.Count < 10)
            //    {
            //        queue.Enqueue(name);
            //        Console.WriteLine("Elave olundu");
            //    }
            //    else
            //    {
            //        queue.Dequeue();
            //    }
            //}
            #endregion

            #region List 3cu tapsiriq
            //List<int> numbers = new List<int>();
            //List<int> numbers1 = new List<int>();
            //List<int> numbers2 = new List<int>();
            //for (int i = 0; i < 10; i++)
            //{
            //    Console.WriteLine($"Eded daxil edin {i + 1 / 10}");
            //    int number = Convert.ToInt32(Console.ReadLine());
            //    numbers.Add(number);
            //}

            //for (int i = 5; i < numbers.Count; i++)
            //{
            //    numbers1.Add(numbers[i]);
            //}
            //for (int i = 0; i < 5; i++)
            //{
            //    numbers2.Add(numbers[i]);
            //}
            //numbers1.AddRange(numbers2);
            //numbers1.ForEach(Console.WriteLine);
            //Console.WriteLine("ededlerin yeri deyisdi");
            #endregion

            #region Sort 4cu tapsiriq
            //SortedSet<int> sort = new SortedSet<int>();
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"Eded daxil edin {i + 1 / 3}");
            //    int number = Convert.ToInt32(Console.ReadLine());
            //    sort.Add(number);
            //}
            //Console.WriteLine("Ededler elave olundu");
            //foreach (var item in sort)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            //PhoneBook phoneBook = new PhoneBook();

            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine("Ad yaz");
            //    string nm = Console.ReadLine();
            //    Console.WriteLine("Nomreni yaz");
            //    string num = Console.ReadLine();
            //    phoneBook.AddPerson(nm, num);
            //}

            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine("Ad yaz");
            //    string nm = Console.ReadLine();
            //    Console.WriteLine("Nomreni yaz");
            //    string num = Console.ReadLine();
            //    phoneBook.FindNumberByName(nm);
            //}
        }
    }
}