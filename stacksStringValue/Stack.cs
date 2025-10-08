using pilas2;
using System;
using System.Xml.Linq;

namespace pilas2
{
    public class MyStack
    {
        private Node tope;
        private int count;

        // inicializar una pila vacía
        public MyStack()
        {
            tope = null;
            count = 0;
        }

        // agregar un elemento al tope de la pila
        public void Push(string valor)
        {
            Node nuevo = new Node(valor);
            nuevo.Next = tope;
            tope = nuevo;
            count++;
        }

        // quitar el elemento del tope y devolver su valor
        public string Pop()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("La pila está vacía.");
            }

            string val = tope.Value;
            tope = tope.Next;
            count--;
            return val;
        }
        // verificar si la pila está vacía
        public bool IsEmpty() => tope == null;

        // obtener el número de elementos en la pila
        public int Count => count;

        // ver el valor del elemento en el tope sin quitarlo
        public string Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("La pila está vacía.");
            }
            return tope.Value;
        }


        // vaciar la pila
        public void Clear()
        {
            tope = null;
            count = 0;
        }

        // verificar si un elemento está en la pila
        public bool Contains(string item)
        {
            Node current = tope;
            while (current != null)
            {
                if (object.Equals(current.Value, item))
                    return true;
                current = current.Next;
            }
            return false;
        }

        // devolver un array con los elementos de la pila (de tope a fondo)
        public string[] ToArray()
        {
            string[] array = new string[count];
            Node actual = tope;
            int i = 0;
            while (actual != null)
            {
                array[i++] = actual.Value;
                actual = actual.Next;
            }
            return array;
        }
    }
}
