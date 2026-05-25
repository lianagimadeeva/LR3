using System.Data;
using System.Globalization;

namespace ConsoleApp2
{
    public class Node
    {
        public string Value;
        public Node Previous;
        public Node Next;

        public Node(string value)
        {
            Value = value;
            Previous = null;
            Next = null;
        }

    }

    public class BidirectionalList
    {
        private Node head;

        public BidirectionalList()
        {
            head = null;
        }

        public int FindIndex(string data)
        // Поиск номера элемента
        {
            int index = 0;
            int find_index = -1;

            Node current = head;
            while (current.Value != null)
            {
                if (current.Value == data)
                {
                    find_index = index;
                    break;
                }
                else
                {
                    index ++;
                    current = current.Next;   
                }
            }
            return find_index;
        }

        public int GetLen()
        {
            // Получение длины списка
            int len = 1;

            Node current = head;
            if (current == null) 
                return 0;
                
            while (current.Next != null)
            {
                len ++;
                current = current.Next;   
            }
            return len;
        }

        public string FindByIndex(int index)
        {
            // Получение элемента по индексу
            int current_index = 0;
            string elem;

            Node current = head;
            while (true)
            {
                if (current_index == index)
                {
                    elem = current.Value;
                    break;
                }
                else
                {
                    current_index ++;
                    current = current.Next;   
                }
            }
            return elem;
        }

        public bool DeleteByValue(string data)
        {
            if (head == null)
                return false;

            Node current = head;

            // Поиск узла с нужным значением
            while (current != null)
            {
                if (current.Value == data)
                {
                    // Если удаляем не первый узел
                    if (current.Previous != null)
                        current.Previous.Next = current.Next;

                    else
                        head = current.Next; // Удаляем первый узел

                    // Если удаляем не последний узел
                    if (current.Next != null)
                        current.Next.Previous = current.Previous;

                    return true;
                }
                current = current.Next;
            }

            return false; // Значение не найдено
        }

        public void RemoveStart()
        {
            // Удаление с начала
            head = head.Next;
            head.Previous = null;
        }

        public void AddNodeFirst(string data)
        // Добавление элемента в начало списка
        {
            Node newNode = new Node(data);
            
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                head.Previous = newNode;
                newNode.Next = head;
                head = newNode;
            }
        }

        public void AddNode(string data)
        //добавление узла в конец списка
        {
            Node newNode = new Node(data);
            
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node current = head;

                while (current.Next != null)
                {
                    current = current.Next;
                }

                current.Next = newNode;
                newNode.Previous = current;
            }
        }

        public void Clear()
        // Очистка списка
        {
            head = null;
        }


        public void PrintList()
        {
            Node current = head;

            if (current == null)
            {
                Console.WriteLine("[]");
                return;
            }

            while (current != null)
            {
                Console.Write("[");

                // Предыдущий
                if (current.Previous != null) {
                    Console.Write(current.Previous.Value);
                    Console.Write(" <- ");
                }

                // Текущий
                Console.Write(current.Value);

                // Следующий

                if (current.Next != null)
                {
                    Console.Write(" -> ");
                    Console.Write(current.Next.Value);
                }

                Console.Write("]");

                current = current.Next;
            }
            Console.WriteLine();
        }
    }


}