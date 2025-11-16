using IPR1_OOP;

namespace IPR1_OOP
{
    class Program
    {
        static void FillQueue(Queue q)
        {
            for (int i = 0; i < 4; i++)
            {
                q.Push($"String {i+1}");
            }
        }

        static void EmptyQueue(Queue q)
        {
            int length = q.Length;
            for (int i = 0; i < length; i++)
            {
                q.Pop();
            }
        }
        static void Main(string[] args)
        {
            //создание очереди + заполнени очереди
            Queue queue = new Queue();
            FillQueue(queue);
            
            //проверка пустая ли очередь и вывод очереди
            Console.WriteLine(queue.IsEmpty);
            Console.WriteLine(queue.ToString());
            
            //проверка на динамичность очереди
            queue.Push("String 5");
            queue.Push("String 6");
            queue.Pop();
            Console.WriteLine(queue.ToString());
            
            //проверка на генерацию исключения "Queue is empty"
            EmptyQueue(queue);
            queue.Pop();
        }
    }
}