/*
# 🎮 Game Management System :
الفكرة: نظام لإدارة اللاعبين والشخصيات.
- Classes:
Character
    Warrior
    Mage
    Archer
    Player
    Game
- Inheritance:
    Copy code
    Text
    Character
     ├── Warrior
     ├── Mage
     └── Archer
- Polymorphism:
    Copy code
    Csharp
    Attack()
كل Character له طريقة Attack مختلفة.
- Interface:
    Copy code
    Csharp
    ISpecialAbility
*/


using System;
using System.Collections.Generic;

namespace GameManagement
{
    // ---------- Interface ----------
    public interface ISpecialAbility
    {
        void UseSpecialAbility(Character target);
    }

    // ---------- Abstract base class ----------
    public abstract class Character
    {
        private string name;
        private int level;

        // Encapsulation: properties with validation
        public string Name
        {
            get { return name; }
            set { if (!string.IsNullOrWhiteSpace(value)) name = value; }
        }

        public int Level
        {
            get { return level; }
            set { if (value >= 1) level = value; }
        }

        public int Health { get; protected set; }
        public bool IsAlive { get { return Health > 0; } }

        // Constructor chaining: this(...) calls the other constructor
        protected Character(string name) : this(name, 100, 1) { }

        protected Character(string name, int health, int level)
        {
            Name = name;
            Health = health;
            Level = level;
        }

        public abstract void Attack(Character target);

        public virtual void TakeDamage(int damage)
        {
            Health = Math.Max(0, Health - damage);
            Console.WriteLine($"{Name} took {damage} damage. Health = {Health}");
        }

        // Method overloading
        public void Heal() { Heal(20); }

        public void Heal(int amount)
        {
            Health += amount;
            Console.WriteLine($"{Name} healed {amount}. Health = {Health}");
        }

        public virtual string GetInfo()
        {
            return $"[{GetType().Name}] {Name} | Level: {Level} | Health: {Health}";
        }
    }

    // ---------- Derived classes ----------
    public class Warrior : Character, ISpecialAbility
    {
        public int Armor { get; set; } = 5;

        // Constructor overloading
        public Warrior(string name) : base(name) { }

        public Warrior(string name, int armor) : base(name)
        {
            Armor = armor;
        }

        public override void Attack(Character target)
        {
            Console.WriteLine($"{Name} (Warrior) slashes {target.Name}!");
            target.TakeDamage(15 + Level * 3);
        }

        // Armor reduces incoming damage
        public override void TakeDamage(int damage)
        {
            base.TakeDamage(Math.Max(0, damage - Armor));
        }

        public void UseSpecialAbility(Character target)
        {
            Console.WriteLine($"{Name} uses RAGE! Double damage strike!");
            target.TakeDamage((15 + Level * 3) * 2);
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | Armor: {Armor}";
        }
    }

    public class Mage : Character, ISpecialAbility
    {
        public int Mana { get; private set; } = 50;

        public Mage(string name) : base(name, 80, 1) { }

        public override void Attack(Character target)
        {
            Console.WriteLine($"{Name} (Mage) casts a Fireball at {target.Name}!");
            target.TakeDamage(20 + Level * 4);
        }

        public void UseSpecialAbility(Character target)
        {
            if (Mana < 25)
            {
                Console.WriteLine($"{Name} has not enough mana ({Mana}/25), uses normal attack.");
                Attack(target);
                return;
            }
            Mana -= 25;
            Console.WriteLine($"{Name} casts LIGHTNING STORM!");
            target.TakeDamage(50 + Level * 5);
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | Mana: {Mana}";
        }
    }

    public class Archer : Character, ISpecialAbility
    {
        public int Arrows { get; private set; } = 20;

        public Archer(string name) : base(name, 90, 1) { }

        public override void Attack(Character target)
        {
            Console.WriteLine($"{Name} (Archer) shoots an arrow at {target.Name}!");
            target.TakeDamage(12 + Level * 3);
        }

        public void UseSpecialAbility(Character target)
        {
            if (Arrows < 3)
            {
                Console.WriteLine($"{Name} has not enough arrows ({Arrows}/3), uses normal attack.");
                Attack(target);
                return;
            }
            Arrows -= 3;
            Console.WriteLine($"{Name} fires a TRIPLE SHOT!");
            for (int i = 0; i < 3; i++)
                target.TakeDamage(10 + Level * 2);
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | Arrows: {Arrows}";
        }
    }

    // ---------- Player ----------
    public class Player
    {
        private List<Character> characters = new List<Character>();

        public string Name { get; set; }
        public int Score { get; set; }
        public IReadOnlyList<Character> Characters { get { return characters; } }

        public Player(string name) { Name = name; }

        // Aggregation: Player holds Characters, but they are created outside it
        public void AddCharacter(Character c) { characters.Add(c); }
        public bool RemoveCharacter(Character c) { return characters.Remove(c); }

        public void Display()
        {
            Console.WriteLine($"Player: {Name} | Score: {Score} | Characters: {Characters.Count}");
            foreach (Character c in Characters)
                Console.WriteLine("   - " + c.GetInfo());
        }
    }

    // ---------- Game (menu + CRUD + battle) ----------
    public class Game
    {
        // Composition: Game creates and owns its players list (and Random)
        private List<Player> players = new List<Player>();
        private Random rnd = new Random();

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n===== GAME MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Add Player");
                Console.WriteLine("2. Add Character");
                Console.WriteLine("3. Display All");
                Console.WriteLine("4. Update Character (rename / level up)");
                Console.WriteLine("5. Delete Character");
                Console.WriteLine("6. Delete Player");
                Console.WriteLine("7. Battle");
                Console.WriteLine("8. Heal Character");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");

                switch (Console.ReadLine())
                {
                    case "1": AddPlayer(); break;
                    case "2": AddCharacter(); break;
                    case "3": DisplayAll(); break;
                    case "4": UpdateCharacter(); break;
                    case "5": DeleteCharacter(); break;
                    case "6": DeletePlayer(); break;
                    case "7": Battle(); break;
                    case "8": HealCharacter(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        // ----- helpers -----
        private int ReadInt(string message)
        {
            int value;
            Console.Write(message);
            while (!int.TryParse(Console.ReadLine(), out value))
                Console.Write("Please enter a valid number: ");
            return value;
        }

        private string ReadName(string message)
        {
            Console.Write(message);
            string name = Console.ReadLine();
            return string.IsNullOrWhiteSpace(name) ? null : name;
        }

        private Player ChoosePlayer()
        {
            if (players.Count == 0) { Console.WriteLine("No players yet."); return null; }

            for (int i = 0; i < players.Count; i++)
                Console.WriteLine($"{i + 1}. {players[i].Name}");

            int index = ReadInt("Choose player number: ") - 1;
            if (index < 0 || index >= players.Count) { Console.WriteLine("Invalid player."); return null; }
            return players[index];
        }

        private Character ChooseCharacter(Player p)
        {
            if (p.Characters.Count == 0) { Console.WriteLine("This player has no characters."); return null; }

            for (int i = 0; i < p.Characters.Count; i++)
                Console.WriteLine($"{i + 1}. {p.Characters[i].GetInfo()}");

            int index = ReadInt("Choose character number: ") - 1;
            if (index < 0 || index >= p.Characters.Count) { Console.WriteLine("Invalid character."); return null; }
            return p.Characters[index];
        }

        // Pick player then character in one step
        private Character PickCharacter(out Player owner)
        {
            owner = ChoosePlayer();
            return owner == null ? null : ChooseCharacter(owner);
        }

        // ----- menu actions -----
        private void AddPlayer()
        {
            string name = ReadName("Player name: ");
            if (name == null) { Console.WriteLine("Name cannot be empty."); return; }
            players.Add(new Player(name));
            Console.WriteLine("Player added.");
        }

        private void AddCharacter()
        {
            Player p = ChoosePlayer();
            if (p == null) return;

            Console.WriteLine("1. Warrior  2. Mage  3. Archer");
            string type = Console.ReadLine();
            string name = ReadName("Character name: ");
            if (name == null) { Console.WriteLine("Name cannot be empty."); return; }

            // Polymorphism: all stored as Character
            Character c;
            switch (type)
            {
                case "1": c = new Warrior(name); break;
                case "2": c = new Mage(name); break;
                case "3": c = new Archer(name); break;
                default: Console.WriteLine("Invalid type."); return;
            }
            p.AddCharacter(c);
            Console.WriteLine("Character added.");
        }

        private void DisplayAll()
        {
            if (players.Count == 0) { Console.WriteLine("No players yet."); return; }
            foreach (Player p in players) p.Display();
        }

        private void UpdateCharacter()
        {
            Player owner;
            Character c = PickCharacter(out owner);
            if (c == null) return;

            Console.WriteLine("1. Rename  2. Level up");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                string name = ReadName("New name: ");
                if (name == null) { Console.WriteLine("Name cannot be empty."); return; }
                c.Name = name;
            }
            else if (choice == "2")
            {
                c.Level++;
                Console.WriteLine($"{c.Name} is now level {c.Level}.");
            }
        }

        private void DeleteCharacter()
        {
            Player owner;
            Character c = PickCharacter(out owner);
            if (c == null) return;
            owner.RemoveCharacter(c);
            Console.WriteLine("Character deleted.");
        }

        private void DeletePlayer()
        {
            Player p = ChoosePlayer();
            if (p == null) return;
            players.Remove(p);
            Console.WriteLine("Player deleted.");
        }

        private void HealCharacter()
        {
            Player owner;
            Character c = PickCharacter(out owner);
            if (c == null) return;

            Console.WriteLine("1. Quick heal (+20)  2. Custom amount");
            if (Console.ReadLine() == "1") c.Heal();
            else c.Heal(ReadInt("Amount: "));
        }

        private void Battle()
        {
            Console.WriteLine("--- First fighter ---");
            Player p1;
            Character f1 = PickCharacter(out p1);
            if (f1 == null) return;

            Console.WriteLine("--- Second fighter ---");
            Player p2;
            Character f2 = PickCharacter(out p2);
            if (f2 == null) return;

            if (f1 == f2) { Console.WriteLine("A character cannot fight itself."); return; }
            if (!f1.IsAlive || !f2.IsAlive) { Console.WriteLine("A fighter is dead. Heal it first."); return; }

            Console.WriteLine($"\n*** {f1.Name} VS {f2.Name} ***");

            int round = 1;
            while (f1.IsAlive && f2.IsAlive)
            {
                Console.WriteLine($"--- Round {round++} ---");
                Fight(f1, f2);
                if (f2.IsAlive) Fight(f2, f1);
            }

            Player winnerOwner = f1.IsAlive ? p1 : p2;
            Character winner = f1.IsAlive ? f1 : f2;
            winnerOwner.Score += 10;
            Console.WriteLine($"\n{winner.Name} wins! (+10 score to {winnerOwner.Name})");
        }

        // 30% chance to use the special ability if the character has one
        private void Fight(Character attacker, Character target)
        {
            ISpecialAbility special = attacker as ISpecialAbility;
            if (special != null && rnd.Next(100) < 30)
                special.UseSpecialAbility(target);
            else
                attacker.Attack(target);
        }
    }

    internal class Program
    {
        private static void Main(string[] args)
        {
            new Game().Run();
        }
    }
}
