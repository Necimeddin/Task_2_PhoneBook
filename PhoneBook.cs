using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video6
{
    //public class PhoneBook
    //{
    //    private readonly Dictionary<string, string> _phonebook = new Dictionary<string, string>();

    //    public void AddPerson(string name, string number)
    //    {
    //        if (_phonebook != null && _phonebook.Any())
    //        {

    //            if (_phonebook.ContainsKey(name))
    //            {
    //                Console.WriteLine($"Bu adam var. \n 1 - Evvelki nomreni saxlamaq. \n 2 - Yeni nomreni yazmaq");
    //                string option = Console.ReadLine();

    //                while (option != "1" && option != "2")
    //                {
    //                    Console.WriteLine("Duzgun reqemi yaz");
    //                }
    //                if (option == "1")
    //                {
    //                    Console.WriteLine("adi " + _phonebook[name]);
    //                }
    //                else if (option == "2")
    //                {
    //                    _phonebook[name] = number;
    //                    Console.WriteLine($"{number} deyisildi");
    //                }
    //            }
    //            else
    //            {
    //                _phonebook.Add(name, number);
    //            }
    //        }
    //        else
    //        {
    //            _phonebook.Add(name, number);
    //        }
    //    }

    //    public void FindNumberByName(string name)
    //    {
    //        if (_phonebook.ContainsKey(name))
    //        {
    //            Console.WriteLine(_phonebook[name]); // adin nomresini cixarir
    //        }
    //        else
    //        {
    //            Console.WriteLine($"Bu {name} yoxdur");
    //        }
    //    }

    //    public void FindNameByNumber(string number)
    //    {
    //        if (_phonebook.ContainsValue(number))
    //        {
    //            foreach (var item in _phonebook.Keys)
    //            {
    //                if (_phonebook[item] == number)
    //                {
    //                    Console.WriteLine(item);
    //                }
    //            }
    //        }
    //        else
    //        {
    //            Console.WriteLine($"Bu {number} yoxdur");
    //        }
    //    }

    //    public void RemoveByName(string name)
    //    {
    //        if (_phonebook.ContainsKey(name))
    //        {
    //            _phonebook.Remove(name);
    //            Console.WriteLine($"{name} silindi");
    //        }
    //        else
    //        {
    //            Console.WriteLine($"{name} tapilmadi");
    //        }
    //    }

    //    public void RemoveByNumber(string number)
    //    {
    //        if (_phonebook.ContainsKey(number))
    //        {
    //            _phonebook.Remove(number);
    //            Console.WriteLine($"{number} silindi");
    //        }
    //        else
    //        {
    //            Console.WriteLine($"{number} tapilmadi");
    //        }
    //    }

    //}
}