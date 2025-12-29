using System;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Numerics;
using System.Reflection;
using System.Xml.Linq;

namespace MyApplication
{
    // Abstract class
    abstract class Animal
    {
       
        public abstract void animalSound();
        // Regular method
        public void sleep()
        {
            Console.WriteLine("Zzz");
        }
    }

    // Derived class (inherit from Animal)
    class Pig : Animal
    {
        string pname;
        public override void animalSound()
        {
            
            Console.WriteLine("The pig says: wee wee");
        }
        public Pig(string i)
        {
            pname = i;
        }
        public void show()
        {
            Console.WriteLine(pname);
        }
    }

    class Dog : Animal

    {string dname;
        public Dog(string j)
        {
            dname = j;
        }
        public void show()
        {
            Console.WriteLine(dname);
        }
        public override void animalSound()

        { Console.WriteLine("The dog says: Woof woof"); }
    }
    class Cat : Animal

    {
        string cname;
        public Cat(string k)
        {
            cname = k;
        }
        public void show()
        {
            Console.WriteLine(cname);
        }
        public override void animalSound()

        { Console.WriteLine("The cat says: Meow Meow"); }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Pig myPig = new Pig("Piggy");
            Dog myDog = new Dog("Max");
            Cat myCat = new Cat("Luna");
            myPig.show();
            myPig.animalSound();
            myPig.sleep();
            Console.WriteLine("\n");
            myDog.show();
            myDog.animalSound();
            myDog.sleep();
            Console.WriteLine("\n");
            myCat.show();
            myCat.animalSound();
            myCat.sleep();
            
    }
    }
}