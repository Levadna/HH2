//1 task
Random random = new Random();
//1
Thread thread1 = new Thread(() =>
{
    Thread child1 = new Thread(() =>
    {
        int time = random.Next(5, 11);
        for (int i = 1; i <= time; i++)
        {
            Console.WriteLine($"I Child 1  | ID: {Thread.CurrentThread.ManagedThreadId} | State: {Thread.CurrentThread.ThreadState} | Seconds: {i}");
            Thread.Sleep(1000);
        }
        Console.WriteLine("I Child 1 finished");
    });
    Thread child2 = new Thread(() =>
    {
        int time = random.Next(5, 11);
        for (int i = 1; i <= time; i++)
        {
            Console.WriteLine($"I Child 2  | ID: {Thread.CurrentThread.ManagedThreadId} | State: {Thread.CurrentThread.ThreadState} | Seconds: {i}");
            Thread.Sleep(1000);
        }
        Console.WriteLine("I Child 2 finished");
    });
    child1.Start();
    child2.Start();
    int timeParent = random.Next(5, 11);
    for (int i = 1; i <= timeParent; i++)
    {
        Console.WriteLine($"I Parent 1  | ID: {Thread.CurrentThread.ManagedThreadId} | State: {Thread.CurrentThread.ThreadState} | Seconds: {i}");
        Thread.Sleep(1000);
    }
    child1.Join();
    child2.Join();
    Console.WriteLine("I Parent 1 finished");
});
//2
Thread thread2 = new Thread(() =>
{
    Thread child3 = new Thread(() =>
    {
        int time = random.Next(5, 11);
        for (int i = 1; i <= time; i++)
        {
            Console.WriteLine($"II Child 3 | ID: {Thread.CurrentThread.ManagedThreadId} | State: {Thread.CurrentThread.ThreadState} | Seconds: {i}");
            Thread.Sleep(1000);
        }
        Console.WriteLine("II Child 3 finished");
    });
    Thread child4 = new Thread(() =>
    {
        int time = random.Next(5, 11);
        for (int i = 1; i <= time; i++)
        {
            Console.WriteLine($"II Child 4 | ID: {Thread.CurrentThread.ManagedThreadId} | State: {Thread.CurrentThread.ThreadState} | Seconds: {i}");
            Thread.Sleep(1000);
        }
        Console.WriteLine("II Child 4 finished");
    });
    child3.Start();
    child4.Start();
    int timeParent = random.Next(5, 11);
    for (int i = 1; i <= timeParent; i++)
    {
        Console.WriteLine($"II Parent 2 | ID: {Thread.CurrentThread.ManagedThreadId} | State: {Thread.CurrentThread.ThreadState} | Seconds: {i}");
        Thread.Sleep(1000);
    }
    child3.Join();
    child4.Join();
    Console.WriteLine("II Parent 2 finished");
});
thread1.Start();
thread2.Start();
thread1.Join();
thread2.Join();

Console.WriteLine("All threads are finished");


//2 task
for (int percent = 0; percent <= 100; percent++)
{
    int count = percent / 5;
    Console.SetCursorPosition(0, 0);
    Console.Write("[");
    for (int i = 0; i < count; i++)
    {
        Console.Write("=");
    }
    for (int i = count; i < 20; i++)
    {
        Console.Write(" ");
    }
    Console.Write("]" + percent + "%");
    Thread.Sleep(1000);
}
Console.WriteLine("Done!");


//3 task
object consoleLock = new object();
void ProgressBar(object? number)
{
    int row = (int)number;
    for (int percent = 0; percent <= 100; percent++)
    {
        int count = percent / 5;
        lock (consoleLock)
        {
            Console.SetCursorPosition(0, row);
            Console.Write("[");
            for (int i = 0; i < count; i++)
            {
                Console.Write("=");
            }
            for (int i = count; i < 20; i++)
            {
                Console.Write(" ");
            }
            Console.Write("]" + percent + "%");
        }
        Thread.Sleep(400 / (row + 1));
    }
}
Thread thread_1 = new Thread(ProgressBar);
Thread thread_2 = new Thread(ProgressBar);
Thread thread_3 = new Thread(ProgressBar);
Thread thread_4 = new Thread(ProgressBar);
Thread thread_5 = new Thread(ProgressBar);
thread_1.Start(0);
thread_2.Start(1);
thread_3.Start(2);
thread_4.Start(3);
thread_5.Start(4);
thread_1.Join();
thread_2.Join();
thread_3.Join();
thread_4.Join();
thread_5.Join();
Console.SetCursorPosition(0, 6);
Console.WriteLine("All progress bars finished");