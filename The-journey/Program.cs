using System;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace The_journey
{
    class Program
    {
        static void Main(string[] args) {
            Console.WriteLine("The journey\nBefore the adventure can begin we need to know a few things\n\nChoose a class\n1.Wizzard\n2.Warrior");
            int Class = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("What is your name?");
            string name = Console.ReadLine();
            Console.WriteLine("Wonderfull, no mater what you have to live through on your journey, i hope you have heart and see it through");
            Console.ReadKey();
            Console.Clear();
            if (Class == 1)
            {
                Wizzard you = new Wizzard(name, 10, "fireball", 1);
                you.experience = 5;
                you.spell2 = "fire storm";
                you.spellSlots = 2;

                Console.WriteLine("*Bang* The vial falls dramatically from your hand and down on the hard oak floor of your tower.");
                Console.ReadKey();
                Console.WriteLine("You feel the nausiating smell as a cloud of greenish mist starts to form from the spillage");
                Console.ReadKey();
                
                Console.Clear();
                Wizzard teacher1 = new Wizzard("Margret", 7, "arcanebolt", 1);
                Console.WriteLine("Fight\n------------------------------------");
                you.CastSpell(you, teacher1);
                Console.ReadKey();
                teacher1.CastSpell(teacher1, you);
                Console.ReadKey();
                you.CastSpell(you, teacher1);
            }
        }
    }
    class Wizzard
    {
        public string _name;
        public int hp;
        public string spell;
        public string spell2;
        public int spelldamage;
        public int spellSlots;
        public int experience;

        public Wizzard(string __name, int _hp, string _spell, int _spelldamage)
        {
            _name = __name;
            hp = _hp;
            spell = _spell;
            spelldamage = _spelldamage;
            spellSlots = 10;
            experience = -100;
        }
        public void CastSpell(Wizzard from, Wizzard to)
        {
            if (spellSlots >= 1)
            {
                Console.WriteLine(from._name + " casts " + from.spell+ " and deals "+ from.spelldamage+" damage");
                from.spellSlots--;
                from.experience += 1;
                to.hp -= from.spelldamage;
            } else
            {
                Console.WriteLine(from._name + " is out of spell slots.");
            }
            if (experience == 6)
            {
                Console.WriteLine("You have leveld upp! "+ spell + " has turned into "+ spell2);
                spell = spell2;
                spelldamage += 5;
            }
        }
    }
}    
    
