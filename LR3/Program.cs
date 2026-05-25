using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using ConsoleApp2;
using ConsoleApp1;

namespace ConsoleApp1
{
    class Program
    {
    
        static int get_value(string message) {
            int number = -1;
            bool flag = false;
            while (!flag) {
                Console.Write(message);
                string data = Console.ReadLine();
                try {
                    number = int.Parse(data);
                    if (number >= 0)
                        flag = true;
                    else
                        Console.WriteLine("Число должно быть больше нуля!");
                } 
                catch (Exception e){
                    Console.WriteLine(e.Message);
                }
            }
            return number;
        }

        static char get_char(string message)
        {
            Console.WriteLine(message);
            char symbol = (char)Console.Read();
            Console.ReadLine();

            return symbol;
        }

        static string get_text(string message)
        {
            bool flag = false;
            string text = "";
            while (!flag)
            {
                Console.WriteLine(message);
                text = Console.ReadLine();
                if (text[^1] == '.' || text[^1] == '!' || text[^1] == '?')
                {
                    flag = true;
                }                
                else
                {
                    Console.WriteLine("Вы ввели не предложение");
                }
            }

            return text;
        }

        static void generate_list(int cnt, UnidirectionalList list)
        {
            for (int i = 0; i < cnt; i ++)
            {
                char symbol = get_char("Введите " + (i + 1) + " символ");

                list.AddNode_1(symbol);
            }
            list.PrintList();
        }

        static void generate_list_2(BidirectionalList list)
        {
            bool flag = false;
            while (!flag)
            {
                Console.WriteLine("Введите предложение, для выхода введите exit");
                string data = Console.ReadLine();
                if (data == "exit") flag = true;

                else if (data[^1] == '?')
                {
                    int len = list.GetLen();
                    if (len > 0)
                    {
                        list.RemoveStart();
                        Console.WriteLine("Предыдущее предложение удалено");
                    } 
                    else Console.WriteLine("Список пуст, удаление невозможно");
                }

                else if (data[^1] == '.' || data[^1] == '!')
                {
                    list.AddNodeFirst(data);
                    Console.WriteLine("Предложение добавлено");
                }
                else
                {
                    Console.WriteLine("Вы ввели не предложение");
                }
                
            }
        }

       
        static void Main(string[] args) //часть 1
        {            
            int cnt = get_value("Введите длину массива\n");
            UnidirectionalList list = new UnidirectionalList();
            generate_list(cnt, list);

            bool flag = false;
            while (! flag)
            {
                string text_ = @"Выберите действие:
                1) Добавить элемент в конец списка
                2) Добавить элемент в начало списка
                3) Добавить элемент в определенную позицию
                4) Удалить элемент по его значению
                5) Удалить элемент по его номеру
                6) Очистить список
                7) Поиск номера элемента в списке
                8) Просмотр списка
                0) Выход
";

                Console.WriteLine(text_);
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    char symbol = get_char("Введите символ для добавления в конец списка\n");
                    list.AddNode_1(symbol);
                }
                else if (choice == "2")
                {
                    char symbol = get_char("Введите символ для добавления в начало списка\n");
                    list.AddNodeFirst(symbol);
                }
                else if (choice == "3")
                {
                    int position = get_value("Введите позицию символа\n");
                    char symbol = get_char("Введите символ для добавления\n");

                    bool status = list.AddByPosition(symbol, position);
                    if (status) Console.WriteLine("символ успешно добавлен");
                    else Console.WriteLine("Индекс больше длины массива!");

                } 
                else if (choice == "4")
                {
                    char symbol = get_char("Введите символ для удаления\n");
                    bool find = list.DeleteByValue(symbol);

                    if (find) Console.WriteLine("символ успешно удален!");
                    else Console.WriteLine("символ не найден!");

                }
                else if (choice == "5")
                {
                    int position = get_value("Введите позицию символ для удаления\n");
                    
                    bool find = list.DeleteByIndex(position);

                    if (find) Console.WriteLine("символ успешно удален!");
                    else Console.WriteLine("символ не найден!");

                }
                else if (choice == "6")
                {
                    list.Clear();
                }
                else if (choice == "7")
                {
                    char symbol = get_char("Введите символ для поиска его номера\n");
                    int result = list.FindIndex(symbol);

                    if (result == -1) Console.WriteLine("символ не найден");
                    else Console.WriteLine("Позиция символа: " + (result + 1));

                }
                else if (choice == "8")
                {
                    list.PrintList();
                } 
               
                                                                      
            }

           
            // Часть 2

            BidirectionalList linkedList = new BidirectionalList();
            generate_list_2(linkedList);
            linkedList.PrintList();

            bool flag_2 = false;
            string text = @"Выберите действие:
            1) Добавить предложение в конец списка
            2) Добавить предложение в начало списка
            3) Удалить элемент по его значению
            4) Очистить список
            5) Найти номер элемента в списке
            0) Выйти
";

            while(!flag_2)
            {
                int choice = get_value(text);
                if (choice == 1)
                {
                    string sentence = get_text("Введите предложение для добавления в конец");
                    linkedList.AddNode(sentence);
                }   
                else if (choice == 2)
                {
                    string sentence = get_text("Введите предложение для добавления в начало");
                    linkedList.AddNodeFirst(sentence);
                }   
                else if (choice == 3)
                {
                    string sentence = get_text("Введите предложение для удаления по значению");
                    bool check = linkedList.DeleteByValue(sentence);
                    if (check == true) Console.WriteLine("Предложение удалено");
                    else Console.WriteLine("Предложение не найдено");
                }   
                else if (choice == 4)
                {
                    linkedList.Clear();
                }   
                else if (choice == 5)
                {
                    string sentence = get_text("Введите предложение для поиска индекса");
                    int index = linkedList.FindIndex(sentence);
                    if (index == -1) Console.WriteLine("Элемент не найден");
                    else Console.WriteLine("Индекс элемента: " + (index + 1));
                }  
                else if (choice == 0)
                {
                    flag_2 = true;
                }
                else
                {
                    Console.WriteLine("Введите пункт из меню!");
                }
                linkedList.PrintList();
            }




        }
    }
}
