using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace OS_Lab4
{
    public class Scheduler
    {
        public List<ThreadSim> ReadyQueue { get; set; } = new List<ThreadSim>();

        public List<ThreadSim> BlockedQueue { get; set; } = new List<ThreadSim>();

        public ThreadSim RunningThread { get; private set; }

        private Random rand = new Random();

        private int nextThreadId = 1;

        // Квант процессора — сколько тиков поток может выполняться подряд
        private int quantum = 3;

        // Счётчик текущего кванта для RunningThread
        private int currentQuantum = 0;

        // Метод, моделирующий один шаг работы планировщика
        public void Tick()
        {
            //  С вероятностью 20% создаём новый поток
            if (rand.NextDouble() < 0.2)
                GenerateThread();

            //  Разблокировка потоков
            for (int i = BlockedQueue.Count - 1; i >= 0; i--)
            {
                // С вероятностью 1% поток разблокируется
                if (rand.NextDouble() < 0.01)
                {
                    ThreadSim t = BlockedQueue[i];

                    t.State = ThreadState.Ready;

                    ReadyQueue.Add(t);

                    BlockedQueue.RemoveAt(i);
                }
            }

            // Планирование потоков
            // Если нет текущего потока, или поток заблокирован, или квант исчерпан
            if (RunningThread == null ||
                RunningThread.State != ThreadState.Running ||
                currentQuantum >= quantum)
            {
                // Если текущий поток всё ещё Running, но его прерываем → возвращаем в ReadyQueue
                if (RunningThread != null && RunningThread.State == ThreadState.Running)
                {
                    RunningThread.State = ThreadState.Ready;
                    ReadyQueue.Add(RunningThread);
                }

                // Выбираем новый поток с наивысшим приоритетом
                if (ReadyQueue.Count > 0)
                {
                    RunningThread = ReadyQueue
                        .OrderByDescending(t => t.Priority) 
                        .First();                          
                    ReadyQueue.Remove(RunningThread);     
                    RunningThread.State = ThreadState.Running;
                    currentQuantum = 0;                   
                }
                else
                {
                    // Нет потоков для выполнения
                    RunningThread = null;
                }
            }

            //  Выполнение текущего потока
            if (RunningThread != null)
            {
                RunningThread.AllowRun();

                RunningThread.WaitTickComplete();

                // Проверка состояния после выполнения тика
                if (RunningThread.State == ThreadState.Blocked)
                {
                    // Поток заблокирован → перемещаем в BlockedQueue
                    BlockedQueue.Add(RunningThread);
                    RunningThread = null;     
                    currentQuantum = 0;      
                }
                else if (RunningThread.State == ThreadState.Finished)
                {
                    // Поток завершил работу → удаляем из выполнения
                    RunningThread = null;
                }
                else
                {
                    // Поток продолжает выполнение → увеличиваем квант
                    currentQuantum++;
                }
            }
        }

        // Метод генерации нового потока
        public void GenerateThread()
        {
            var thread = new ThreadSim
            {
                ID = nextThreadId++,                   
                Priority = rand.Next(1, 10),       
                TimeToLive = rand.Next(5, 15),       
                State = ThreadState.Ready,        
                Resources = new List<string>       
                {
                    "R" + rand.Next(1, 5)
                }
            };

            thread.Start();          // запускаем реальный поток .NET
            ReadyQueue.Add(thread);  // добавляем в очередь готовых
        }
    }
}
