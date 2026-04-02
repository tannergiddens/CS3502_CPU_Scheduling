using System;
using System.Collections.Generic;
using System.Linq;

class Algorithms
{
    class Process
    {
        public int ID;
        public int Arrival;
        public int Burst;
        public int Remaining;
        public int Completion;
        public int Waiting;
        public int Turnaround;
        public int Priority;
        public int StartTime;
        public int Response;
    }

    static void Main()
    {
        Console.Write("Enter number of processes: ");
        int n = int.Parse(Console.ReadLine());

        List<Process> processes = new List<Process>();

        for (int i = 0; i < n; i++)
        {
            Process p = new Process();
            p.ID = i + 1;

            Console.Write($"\nP{i + 1} Arrival Time: ");
            p.Arrival = int.Parse(Console.ReadLine());

            Console.Write($"P{i + 1} Burst Time: ");
            p.Burst = int.Parse(Console.ReadLine());

            p.Remaining = p.Burst;
            processes.Add(p);
        }

        Console.WriteLine("\nChoose Algorithm:");
        Console.WriteLine("1. FCFS");
        Console.WriteLine("2. SJF");
        Console.WriteLine("3. Priority");
        Console.WriteLine("4. Round Robin");
        Console.WriteLine("5. SRTF");
        Console.WriteLine("6. HRRN");
        Console.Write("\nChoice: ");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1: ResetProcesses(processes); FCFS(processes); break;
            case 2: ResetProcesses(processes); SJF(processes); break;
            case 3: ResetProcesses(processes); PriorityAlgo(processes); break;
            case 4: ResetProcesses(processes); RoundRobin(processes); break;
            case 5: ResetProcesses(processes); SRTF(processes); break;
            case 6: ResetProcesses(processes); HRRN(processes); break;
            default: Console.WriteLine("Invalid choice"); break;
        }
    }

    static void FCFS(List<Process> p)
    {
        var list = p.OrderBy(x => x.Arrival).ToList();
        int time = 0;

        foreach (var proc in list)
        {
            time = Math.Max(time, proc.Arrival);

            proc.StartTime = time;
            proc.Response = proc.StartTime - proc.Arrival;

            proc.Waiting = time - proc.Arrival;
            time += proc.Burst;
            proc.Completion = time;
            proc.Turnaround = proc.Completion - proc.Arrival;
        }

        Print(p);
        PrintGantt(p);
    }

    static void SJF(List<Process> p)
    {
        int time = 0, completed = 0, n = p.Count;

        while (completed < n)
        {
            var ready = p.Where(x => x.Arrival <= time && x.Completion == 0)
                         .OrderBy(x => x.Burst)
                         .ToList();

            if (ready.Count == 0) { time++; continue; }

            var proc = ready.First();

            proc.StartTime = time;
            proc.Response = proc.StartTime - proc.Arrival;

            proc.Waiting = time - proc.Arrival;
            time += proc.Burst;
            proc.Completion = time;
            proc.Turnaround = proc.Completion - proc.Arrival;

            completed++;
        }

        Print(p);
        PrintGantt(p);
    }

    static void PriorityAlgo(List<Process> p)
    {
        Console.WriteLine("Enter priority for each process (lower = higher priority):");

        foreach (var proc in p)
        {
            Console.Write($"P{proc.ID} Priority: ");
            proc.Priority = int.Parse(Console.ReadLine());
        }

        int time = 0, completed = 0, n = p.Count;

        while (completed < n)
        {
            var ready = p.Where(x => x.Arrival <= time && x.Completion == 0)
                         .OrderBy(x => x.Priority)
                         .ToList();

            if (ready.Count == 0) { time++; continue; }

            var proc = ready.First();

            proc.StartTime = time;
            proc.Response = proc.StartTime - proc.Arrival;

            proc.Waiting = time - proc.Arrival;
            time += proc.Burst;
            proc.Completion = time;
            proc.Turnaround = proc.Completion - proc.Arrival;

            completed++;
        }

        Print(p);
        PrintGantt(p);

    }

    static void RoundRobin(List<Process> p)
    {
        Console.Write("Enter Time Quantum: ");
        int quantum = int.Parse(Console.ReadLine());

        int time = 0;
        int completed = 0;
        int n = p.Count;

        var sorted = p.OrderBy(x => x.Arrival).ToList();
        var queue = new Queue<Process>();

        foreach (var proc in p)
        {
            proc.Remaining = proc.Burst;
            proc.StartTime = -1; // mark as not started
        }

        int i = 0;

        // Add initial processes that arrive at time 0
        while (i < n && sorted[i].Arrival <= time)
        {
            queue.Enqueue(sorted[i]);
            i++;
        }

        while (completed < n)
        {
            if (queue.Count == 0)
            {
                time++;

                // checks for newly arrived processes
                while (i < n && sorted[i].Arrival <= time)
                {
                    queue.Enqueue(sorted[i]);
                    i++;
                }
                continue;
            }

            var proc = queue.Dequeue();

            // First time execution -> sets response
            if (proc.StartTime == -1)
            {
                proc.StartTime = time;
                proc.Response = proc.StartTime - proc.Arrival;
            }

            if (proc.Remaining > quantum)
            {
                proc.Remaining -= quantum;
                time += quantum;
            }
            else
            {
                time += proc.Remaining;
                proc.Remaining = 0;

                proc.Completion = time;
                proc.Turnaround = proc.Completion - proc.Arrival;
                proc.Waiting = proc.Turnaround - proc.Burst;

                completed++;
            }

            // Adds any new processes that arrived during execution
            while (i < n && sorted[i].Arrival <= time)
            {
                queue.Enqueue(sorted[i]);
                i++;
            }

            // If not finished, re-adds to queue
            if (proc.Remaining > 0)
            {
                queue.Enqueue(proc);
            }
        }

        Print(p);
        PrintGantt(p);
    }

    static void SRTF(List<Process> p)
    {
        int time = 0, completed = 0, n = p.Count;

        foreach (var proc in p)
            proc.StartTime = -1;

        while (completed < n)
        {
            var ready = p.Where(x => x.Arrival <= time && x.Remaining > 0)
                         .OrderBy(x => x.Remaining)
                         .ToList();

            if (ready.Count == 0) { time++; continue; }

            var proc = ready.First();

            if (proc.StartTime == -1)
            {
                proc.StartTime = time;
                proc.Response = proc.StartTime - proc.Arrival;
            }

            proc.Remaining--;
            time++;

            if (proc.Remaining == 0)
            {
                proc.Completion = time;
                proc.Turnaround = proc.Completion - proc.Arrival;
                proc.Waiting = proc.Turnaround - proc.Burst;
                completed++;
            }
        }

        Print(p);
        PrintGantt(p);
    }

    static void HRRN(List<Process> p)
    {
        int time = 0, completed = 0, n = p.Count;

        while (completed < n)
        {
            var ready = p.Where(x => x.Arrival <= time && x.Completion == 0)
                         .ToList();

            if (ready.Count == 0) { time++; continue; }

            var proc = ready.OrderByDescending(x =>
                ((time - x.Arrival) + x.Burst) / (double)x.Burst).First();

            proc.StartTime = time;
            proc.Response = proc.StartTime - proc.Arrival;

            proc.Waiting = time - proc.Arrival;
            time += proc.Burst;
            proc.Completion = time;
            proc.Turnaround = proc.Completion - proc.Arrival;

            completed++;
        }

        Print(p);
        PrintGantt(p);
    }

    static void Print(List<Process> p)
    {
        double totalW = 0, totalT = 0, totalR = 0;
        int totalBurst = p.Sum(x => x.Burst);
        int totalTime = p.Max(x => x.Completion);

        Console.WriteLine("=======================================================================");
        Console.WriteLine("{0,-5}{1,-10}{2,-8}{3,-8}{4,-8}{5,-10}{6,-16}{7,-10}",
            "ID", "Arrival", "Burst", "Start", "Finish", "Waiting", "Turnaround", "Response");
        Console.WriteLine("=======================================================================");

        foreach (var x in p.OrderBy(x => x.ID))
        {
            Console.WriteLine("{0,-5}{1,-10}{2,-8}{3,-8}{4,-8}{5,-10}{6,-16}{7,-10}",
                x.ID, x.Arrival, x.Burst, x.StartTime, x.Completion,
                x.Waiting, x.Turnaround, x.Response);

            totalW += x.Waiting;
            totalT += x.Turnaround;
            totalR += x.Response;
        }

        Console.WriteLine("=======================================================================");

        double avgW = totalW / p.Count;
        double avgT = totalT / p.Count;
        double avgR = totalR / p.Count;
        double cpuUtil = (double)totalBurst / totalTime * 100;
        double throughput = (double)p.Count / totalTime;

        Console.WriteLine($"\nAverage Waiting Time   : {avgW:F2}");
        Console.WriteLine($"Average Turnaround Time: {avgT:F2}");
        Console.WriteLine($"Average Response Time  : {avgR:F2}");
        Console.WriteLine($"CPU Utilization        : {cpuUtil:F2}%");
        Console.WriteLine($"Throughput             : {throughput:F2} processes/unit time");
    }

    static void PrintGantt(List<Process> p)
    {
        var ordered = p.OrderBy(x => x.Completion).ToList();

        Console.WriteLine("\nGantt Chart:");

        // Top row (processes)
        Console.Write("|");
        foreach (var proc in ordered)
        {
            Console.Write($" P{proc.ID} |");
        }

        Console.WriteLine();

        // Bottom row (timeline)
        Console.Write("0");

        foreach (var proc in ordered)
        {
            Console.Write($"   {proc.Completion}");
        }

        Console.WriteLine("\n");
    }

    static void ResetProcesses(List<Process> p)
    {
        foreach (var proc in p)
        {
            proc.Remaining = proc.Burst;
            proc.Completion = 0;
            proc.Waiting = 0;
            proc.Turnaround = 0;
            proc.StartTime = 0;
            proc.Response = 0;
        }
    }

}