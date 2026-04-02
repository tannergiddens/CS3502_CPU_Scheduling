# CPU Scheduling Algorithms

## Description
This project implements six CPU scheduling algorithms:
- FCFS (First Come First Serve)
- SJF (Shortest Job First)
- Priority Scheduling
- Round Robin
- SRTF (Shortest Remaining Time First)
- HRRN (Highest Response Ratio Next)

The program simulates CPU scheduling and evaluates performance using key metrics.

---

## Features
- Calculates:
  - Average Waiting Time (AWT)
  - Average Turnaround Time (ATT)
  - Response Time
  - CPU Utilization (%)
  - Throughput (processes per unit time)
- Displays a Gantt Chart for execution order
- Supports multiple scheduling algorithms

---

## Platform Requirements
- Windows, macOS, or Linux
- .NET SDK 8.0 or later
- Visual Studio 2022 (recommended) or any C# IDE
- Terminal or command prompt access

---

## Build Process

### Using Visual Studio
1. Open the project in Visual Studio
2. Click **Build → Build Solution**
3. Press **F5** or click **Start (▶)** to run

### Using Command Line
1. Open terminal in the project directory
2. Build the project:
   dotnet build
3. Run the program:
   dotnet run

---

## How to Run
1. Enter the number of processes
2. Enter arrival time and burst time for each process
3. Choose a scheduling algorithm (1–6)
4. View the results and performance metrics

---

## Example Input
P1: Arrival 0, Burst 5  
P2: Arrival 1, Burst 3  
P3: Arrival 2, Burst 1  

---

## Output
The program displays:
- Process scheduling table (Arrival, Burst, Waiting, Turnaround, Response)
- Average Waiting Time
- Average Turnaround Time
- Average Response Time
- CPU Utilization
- Throughput
- Gantt Chart visualization

---

## Algorithms Implemented
1. First Come First Serve (FCFS)
2. Shortest Job First (SJF)
3. Priority Scheduling
4. Round Robin (RR)
5. Shortest Remaining Time First (SRTF)
6. Highest Response Ratio Next (HRRN)

---

## Author
Tanner Giddens