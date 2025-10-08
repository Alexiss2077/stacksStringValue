using System;
using pilas2;

class Program
{
    static void Main()
    {
        var pila = new MyStack();


        pila.Push("Pedro");
        pila.Push("Javier");
        pila.Push("Luis");


        Console.WriteLine("Count: " + pila.Count);               //
        Console.WriteLine("Peek: " + pila.Peek());               // 
        Console.WriteLine("Contains Laura? " + pila.Contains("Laura"));  // FALSE

        Console.WriteLine("Pop: " + pila.Pop());                 //  pop to Luis
                                                                 //  Console.WriteLine("Pop: " + pila.Pop());                 

        Console.WriteLine("ToArray (de tope a fondo):");

        Console.WriteLine(string.Join(", ", pila.ToArray()));

        pila.Clear();
        Console.WriteLine("IsEmpty después de Clear: " + pila.IsEmpty());
    }
}
