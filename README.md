# Dijkstras-solution
C# Dijkstra's Solution

The intention in this project was to figure out how mutexes and semaphores were used to control resource access.
Inspiration for my code was pulled from https://en.wikipedia.org/wiki/Dining_philosophers_problem.
The problem was initially presented in the Netflix show Pantheon.

I began this project by first trying to understand the problem being presented, then coming up with a solution.
My initial thought was centered around the idea that a philospher would only be able to eat if both his forks were available; if both forks were not available, then the philosopher
would not be allowed to hold either fork.
I then found out this was Dijkstra's solution to this problem. From there, I studied the code found in the link above until I had a basic understanding
of the semantics of locking resources for a philospher (thread). 
I then decided to try to recreate the logic in C#, using this opportunity to learn how to implement mutexes and semaphores in this solution.

A few key points to understand about this solution:
  1) The criticalRegionMutex is an arbitrator that controls when a philospher is allow to reach for or put down forks. Even if both forks are available for a philosopher, if the criticalRegionMutex is locked
     he cannot reach for them.
  2) This mutext does not mean that only one philosopher can eat at one time. My calculation show that for N number of philosphers, N/2 rounded down may eat.
       a) Let N = 5, then 5/2 = 2.5 ≈ 2
       b) Let N = 8, then 8/2 = 4
       c) Let N = 1325, then 1325/2 = 662.5 ≈ 662
  3) A solution could be created that did not require the use of the criticalRegionMutex, but would require more complexity to prevent deadlocks
  4) The output mutex IS essential to prevent multiple threads from trying to access IO at the same time, causing a deadlock.
  5) This solution is not necessarily a fair solution. While it prevents any philosopher from starving, it does not care about importance of hunger or thinking and does lean into first come first serve mentality.
     The fastest philosopher gets to eat first, then his neighbors can eat once he is done. In a real world situation, this is not the most optimal solution as a thread that had the most important task in a queue may
     have to wait until a faster thread was finished.
