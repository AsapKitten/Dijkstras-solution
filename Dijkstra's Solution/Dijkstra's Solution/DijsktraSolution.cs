using System;
using System.Threading;
using System.Threading.Tasks;

namespace Dijkstra_s_Solution
{
   public class Dijkstra
   {
      const int N = 5;

      enum State
      {
         THINKING = 0,  // philosopher is thinking
         HUNGRY = 1,    // philosopher is ready to get forks
         EATING = 2,    // philosopher is eating
      };

      // this solution will treat the philosophers numbers as if they are in clockwise rotation
      int RetrieveLeft(int i)
      {
         return (i + 1) % N;
      }

      int RetrieveRight(int i)
      {
         return (i - 1 + N) % N;
      }

      State[] state = new State[N]; // manage state of philosophers

      Mutex criticalRegionMutex = new Mutex(); // control for critical regions (picking up or putting down forks / going to eat or going to think)
      Mutex outputMutex = new Mutex();         // control for uninterrupted output

      // create array of semaphores equal to number of philosophers
      // begin at 0 (false) so both forks are not available to anyone to begin with
      SemaphoreSlim[] bothForksAvailable = Enumerable.Range(0, N)
                                                       .Select(_ => new SemaphoreSlim(0, 1))
                                                       .ToArray();

      // generate a random number between the two inputs for thinking and eating time
      // Shared allows for thread safe retrieval of the random class
      int RetreiveRandInterval(int min, int max)
      {
         return Random.Shared.Next(min, max);
      }

      // if the philosopher i is hungry and his neighbors are not eating,
      // release philosopher i's semaphore and let him start eating
      void Request(int i)
      {
         if (state[i] == State.HUNGRY
            && state[RetrieveLeft(i)] != State.EATING
            && state[RetrieveRight(i)] != State.EATING)
         {
            state[i] = State.EATING;
            bothForksAvailable[i].Release();  // get permission to use two forks
         }

         return;
      }

      void Think(int i)
      {
         int duration = RetreiveRandInterval(400, 800);
         try
         {
            outputMutex.WaitOne(); // mutual exclusion for uninterrupted print
            Console.WriteLine(string.Format("Philosopher {0} is THINKING for {1} ms.\n", i, duration));
         }
         catch (AbandonedMutexException ex)
         {
            Console.WriteLine("Abandoned Mutex Exception caught by philosopher {0} for {1} mutex", Thread.CurrentThread.Name, (ex.Mutex?.ToString() ?? string.Empty));
         }
         finally
         {
            outputMutex.ReleaseMutex();
            Thread.Sleep(duration); // think for the duration above
         }

         return;
      }

      void TakeForks(int i)
      {
         try
         {
            criticalRegionMutex.WaitOne();
            state[i] = State.HUNGRY;
            {
               try
               {
                  outputMutex.WaitOne(); // mutual exclusion for uninterrupted print
                  Console.WriteLine(string.Format("Philosopher {0} is HUNGRY.\n", i));
               }
               catch (AbandonedMutexException ex)
               {
                  Console.WriteLine("Abandoned Mutex Exception caught by philosopher {0} for {1} mutex", Thread.CurrentThread.Name, (ex.Mutex?.ToString() ?? string.Empty));
               }
               finally
               {
                  outputMutex.ReleaseMutex();
               }
            }
            Request(i); // try get Philosopher i permission to use both forks
         }
         catch (AbandonedMutexException ex)
         {
            Console.WriteLine("Abandoned Mutex Exception caught by philosopher {0} for {1} mutex", Thread.CurrentThread.Name, (ex.Mutex?.ToString() ?? string.Empty));
         }
         finally
         {
            criticalRegionMutex.ReleaseMutex();
         }
         bothForksAvailable[i].Wait(); // use both forks or wait (block) for both forks to be available

         return;
      }

      void Eat(int i)
      {
         int duration = RetreiveRandInterval(400, 800);

         try
         {
            outputMutex.WaitOne(); // mutual exclusion for uninterrupted print
            Console.WriteLine(string.Format("Philosopher {0} is EATING for {1} ms.\n", i, duration));
         }
         catch (AbandonedMutexException ex)
         {
            Console.WriteLine("Abandoned Mutex Exception caught by philosopher {0} for {1} mutex", Thread.CurrentThread.Name, (ex.Mutex?.ToString() ?? string.Empty));
         }
         finally
         {
            outputMutex.ReleaseMutex();
            Thread.Sleep(duration); // eat for the duration above
         }

         return;
      }

      void PutForks(int i)
      {
         try
         {
            criticalRegionMutex.WaitOne();
            state[i] = State.THINKING;
            Request(RetrieveLeft(i));
            Request(RetrieveRight(i));
         }
         catch (AbandonedMutexException ex)
         {
            Console.WriteLine("Abandoned Mutex Exception caught by philosopher {0} for {1} mutex", Thread.CurrentThread.Name, (ex.Mutex?.ToString() ?? string.Empty));
         }
         finally
         {
            criticalRegionMutex?.ReleaseMutex();
         }
      }

      void philosopher(int i)
      {
         while (true) // repeat until termination
         {
            Think(i);     // start THINKING
            TakeForks(i); // try to grab two forks or be blocked
            Eat(i);       // Enjoy the meal
            PutForks(i);  // Put both forks on the table
         }
      }

      public Dijkstra()
      {
         for (int i = 0; i < N; i++)
         {
            // since i am using a lambda expression, i have to have a local index 
            // lambda uses references on the variable being passing in
            // so the loop was completing and causing index outside of array errors
            int localIndex = i;
            Thread thread = new Thread(() => philosopher(localIndex));

            thread.Start();

         }
      }
   }
}
