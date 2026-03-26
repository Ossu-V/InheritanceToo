using System;

namespace ClassTypesNr2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Player p = new Player();
            p.Name = "Hero";
            p.Spawn();
            p.Move();

            Enemy e = new Enemy();
            e.Name = "Goblin";
            e.Spawn();
            e.Attack();

            Boss b = new Boss();
            b.Name = "Dragon";
            b.Spawn();
            b.SpecialAttack();

            GameHelper.Help();
        }
    }

    //Kas private class töötab siin?
    //Elemendid ei saa olla defineeritud Privaatsena
    //see peab olema kas lihtsalt class või public class
    class GameHelper
    {
        public static void Help()
        {
            Console.WriteLine("Helping game...");
        }
    }

    //Kas sealed on õigesti kasutatud?
    //Ei sest sealed classe ei saa pärida
    sealed class Boss : Enemy
    {
        public void SpecialAttack()
        {
            Console.WriteLine(Name + " uses special attack");
        }
    }

    //Kas protected sobib siia?
    //class ei saa olla defineeritud protected-ina
    //see tuleb teha lihtsalt classiks
    class Enemy : GameObject
    {
        public void Attack()
        {
            Console.WriteLine(Name + " attacks");
        }
    }

    //Kas private sobib siia?
    //Ei saa olla defineeritud privaatsena
    //see peab olema kas lihtsalt class või public class
    class Player : GameObject
    {
        public void Move()
        {
            Console.WriteLine(Name + " is moving");
        }
    }

    //Kas see peaks olema internal?
    internal class GameObject()
    {
        public string Name;

        public void Spawn()
        {
            Console.WriteLine(Name + " spawned");
        }
    }
}
