namespace ConsoleApp1 {

    public class Node
    {
        public char Value;     
        public Node Next;    

        public Node(char value)
        {
            Value = value;
            Next = null;
        }
    }

    public class UnidirectionalList
    {
        private Node head;

        public UnidirectionalList()
        {
            head = null;
        }

        public bool AddByPosition(char data, int position)
        {
            Node newNode = new Node(data);
            
            if (position == 1)
            {
                newNode.Next = head;
                head = newNode;
                return true;
            }
            
            // Поиск места для вставки
            Node current = head;
            int currentIndex = 1;
            
            while (current != null)
            {
                if (currentIndex + 1 == position)
                {
                    newNode.Next = current.Next;
                    current.Next = newNode;
                    return true;
                }
                current = current.Next;
                currentIndex++;
            }
            
            // Если позиция больше длины списка
            return false;
            
        }

        
        public void AddNode_1(char data)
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
            }
        }

        public void AddNodeFirst(char data)
        //добавление узла в начало списка
        {
            Node newNode = new Node(data);
            
            if (head == null)
            {
                head = newNode;
            }

            else
            {
                newNode.Next = head;
                head = newNode;
            }
        }

        public bool DeleteByValue(char data)
        // Удаление по значению
        {
            if (head == null)
                return false;

            // Если удаляем первый узел
            if (head.Value == data)
            {
                head = head.Next;
                return true;
            }

            // Поиск узла для удаления
            Node current = head;

            while (current.Next != null)
            {
                if (current.Next.Value == data)
                {
                    // Переподключаем ссылку, пропуская удаляемый узел
                    current.Next = current.Next.Next;
                    return true;
                }
                current = current.Next;
            }

            return false; // Значение не найдено
        }

        public bool DeleteByIndex(int index)
        {
            // Проверка на пустой список или неверный индекс
            if (head == null || index <= 0)
                return false;
            
            // Удаление первого узла (позиция 1)
            if (index == 1)
            {
                head = head.Next;
                return true;
            }
            
            // Поиск узла по позиции
            Node current = head;
            int currentPosition = 1; // Начинаем с позиции 1
            
            while (current != null && currentPosition < index - 1)
            {
                current = current.Next;
                currentPosition++;
            }
            
            // Если дошли до конца или следующий узел отсутствует
            if (current == null || current.Next == null)
                return false;
            
            // Удаляем узел
            current.Next = current.Next.Next;
            return true;
        }

        public void Clear()
        // очистка списка
        {
            if (head != null) head = null;
            else Console.WriteLine("список уже пуст");
        }

        public int FindIndex(char data)
        // Поиск индекса элемента
        {
            int index = 0;
            int find_index = -1;

            Node current = head;
            while (current.Next != null)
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


        public void PrintList()
        {
            Node current = head;

            if (current != null) {
                while (current != null)
                {
                    Console.Write("[");
                    Console.Write(current.Value);

                    current = current.Next;

                    if (current != null) {
                        Console.Write(" -> ");
                        Console.Write(current.Value);
                        Console.Write("] - ");
                    } else
                    {
                        Console.Write("]");
                    }
                }
            }

            else Console.WriteLine("[]");
        }
    }
}