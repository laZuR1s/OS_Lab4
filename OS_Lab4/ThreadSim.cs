using System;
using System.Collections.Generic;
using System.Threading;

namespace OS_Lab4
{
    // Возможные состояния симулируемого потока
    public enum ThreadState
    {
        Ready,     
        Running,    
        Blocked,    
        Finished  
    }

    public class ThreadSim
    {
        public int ID { get; set; }

        public int Priority { get; set; }

        public int TimeToLive { get; set; }

        public ThreadState State { get; set; }

        public List<string> Resources { get; set; } = new List<string>();

        private Random rand = new Random();

        private Thread realThread;

        // Событие: планировщик разрешает потоку выполнить один тик
        private AutoResetEvent allowRunEvent = new AutoResetEvent(false);

        // Событие: поток сообщает планировщику, что тик завершён
        private AutoResetEvent tickCompleteEvent = new AutoResetEvent(false);

        // Флаг остановки потока (когда поток завершён)
        private bool stopRequested = false;

        // Запуск потока
        public void Start()
        {
            realThread = new Thread(ThreadLoop)
            {
                IsBackground = true // Поток не блокирует завершение программы
            };
            realThread.Start();
        }

        // Планировщик разрешает потоку выполнить один тик
        public void AllowRun()
        {
            allowRunEvent.Set(); 
        }

        // Планировщик ждёт, пока поток завершит тик
        public void WaitTickComplete()
        {
            tickCompleteEvent.WaitOne(); 
        }

        // Основной цикл потока
        private void ThreadLoop()
        {
            while (!stopRequested) 
            {
                // Ждём разрешения от планировщика
                allowRunEvent.WaitOne();

                if (State == ThreadState.Finished || stopRequested)
                    return;

                // Выполняем один тик работы
                Execute();

                tickCompleteEvent.Set();
            }
        }

        // Метод, выполняющий один тик работы потока
        public void Execute()
        {
            // Тик выполняется только если поток в состоянии Running
            if (State != ThreadState.Running)
                return;

            TimeToLive--;

            // Случайная блокировка потока (имитация ожидания ресурса или I/O)
            if (rand.NextDouble() < 0.1)
            {
                State = ThreadState.Blocked; 
                return;                    
            }

            // Если время жизни истекло — поток завершён
            if (TimeToLive <= 0)
            {
                State = ThreadState.Finished;
                stopRequested = true;      
            }
        }
    }
}
