using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USPG_PII_PilasYColas_Ejercicio3.Deque
{
    internal class LinkedDeque<T>
    {
        private Node<T>? _head; // Front
        private Node<T>? _tail; // Rear
        public int Count { get; private set; }
        public bool IsEmpty => _head == null;

        // InsertFront: Para tareas de prioridad Alta
        public void InsertFront(T data)
        {
            var newNode = new Node<T>(data);
            if (IsEmpty)
            {
                _head = _tail = newNode;
            }
            else
            {
                newNode.Next = _head;
                _head!.Prev = newNode;
                _head = newNode;
            }
            Count++;
        }

        // InsertRear: Para tareas de prioridad Normal
        public void InsertRear(T data)
        {
            var newNode = new Node<T>(data);
            if (IsEmpty)
            {
                _head = _tail = newNode;
            }
            else
            {
                _tail!.Next = newNode;
                newNode.Prev = _tail;
                _tail = newNode;
            }
            Count++;
        }

        // DeleteFront: Atender tareas (siempre desde el frente)
        public T DeleteFront()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("El deque está vacío");
            }

            var dataToReturn = _head!.Data;
            _head = _head.Next;

            if (_head == null)
            {
                _tail = null;
            }
            else
            {
                _head.Prev = null;
            }

            Count--;
            return dataToReturn;
        }

        // Método auxiliar para mostrar el estado
        public void Dump()
        {
            Console.WriteLine($" (Total: {Count})");
            var current = _head;
            if (current == null)
            {
                Console.WriteLine("  [Vacío]");
                return;
            }

            Console.Write("  [Frente] -> ");
            while (current != null)
            {
                Console.Write($"({current.Data}) -> ");
                current = current.Next;
            }
            Console.WriteLine("[Final]");
        }
    }
}
