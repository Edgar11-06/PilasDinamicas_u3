using System;
using System.Collections.Generic;

class PilaDinamica
{
    static void Main()
    {
        Stack<int> pila = new Stack<int>();

        pila.Push(10);
        pila.Push(20);
        pila.Push(30);

        Console.WriteLine("Elemento superior: " + pila.Peek());
        Console.WriteLine("Elemento eliminado: " + pila.Pop());

        Console.WriteLine("Elementos de la pila:");
        foreach (int item in pila)
        {
            Console.WriteLine(item);
        }
    }
}
