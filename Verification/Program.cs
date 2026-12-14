using System;
using System.Collections.Generic;
using System.Linq;
using MazeEscape;
using Cell = MazeEscape.LevelManager.Cell;

static void Check(bool condition,string description)
{
    if (!condition) throw new Exception(description);
}

static int Route(LevelManager maze,Cell start,Cell goal,HashSet<Cell> blocked)
{
    var queue = new Queue<(Cell,int)>();
    var seen = new HashSet<Cell>(blocked) { start };
    queue.Enqueue((start,0));
    while (queue.Count>0)
    {
        var (cell,length) = queue.Dequeue();
        if (cell == goal) return length;
        foreach (var next in maze.Neighbors(cell))
            if (seen.Add(next)) queue.Enqueue((next,length+1));
    }
    return -1;
}

for (int i=0;i<LevelManager.Names.Length;i++)
{
    var maze = new LevelManager(i);
    var repeated = new LevelManager(i);
    Check(maze.Key == repeated.Key && maze.Exit == repeated.Exit && maze.Floor.Cast<bool>().SequenceEqual(repeated.Floor.Cast<bool>()),"Determinism");
    Check(maze.Key != maze.Start && maze.Exit != maze.Start && maze.Exit != maze.Key,"Distinct milestones");
    Check(maze.Distances(maze.Start).Count == maze.Floor.Cast<bool>().Count(cell => cell),"Connected maze");
    Check(maze.Traps.Count == 1+i*3,"Trap count");
    Check(i==0 ? maze.Traps.All(trap => trap.From == trap.To) : maze.Traps.Any(trap => trap.From != trap.To),"Stationary or moving traps");
    var hazards = maze.Traps.SelectMany(trap => new[] {trap.From,trap.To}).ToHashSet();
    Check(maze.Traps.All(trap => trap.From == trap.To || maze.Neighbors(trap.From).Contains(trap.To)),"Trap stays in one corridor");
    var locked = new HashSet<Cell>(hazards) {maze.Exit};
    int before = Route(maze,maze.Start,maze.Key,locked);
    int after = Route(maze,maze.Key,maze.Exit,hazards);
    Check(before>0 && after>0,"Safe route with exit locked until key");
    if (i==0)
    {
        bool alternate = false;
        for (int x=1;x<maze.Width-1;x++)
            for (int y=1;y<maze.Height-1;y++)
            {
                var cell = new Cell(x,y);
                if (cell == maze.Start || cell == maze.Key || locked.Contains(cell) || !maze.Open(cell)) continue;
                if (Route(maze,maze.Start,maze.Key,new HashSet<Cell>(locked) {cell}) > before) alternate = true;
            }
        Check(alternate,"Tutorial has a second safe route to the key");
    }
    Check(!Motion.CanStand(maze,maze.Exit.X,maze.Exit.Y,true) && Motion.CanStand(maze,maze.Exit.X,maze.Exit.Y,false),"Gate collision");
    var stopped = Motion.Move(maze,maze.Start.X,maze.Start.Y,-5,0,true);
    Check(stopped.X>.72f && stopped.X<1 && stopped.Y==1,"A large movement cannot skip an outer wall");
    Console.WriteLine($"{i+1} {LevelManager.Names[i]}: {maze.Width}x{maze.Height}; {maze.Traps.Count} traps; safe route {before}+{after} steps.");
}

var run = new RunState();
Check(run.Health.Lives==3 && run.Timer.Remaining==300,"Initial values");
Check(!run.OpenExit(),"Door is locked before key");
run.Pause();
run.Tick(100);
run.GetKey();
Check(run.Timer.Remaining==300 && !run.Hit() && !run.HasKey,"Pause freezes time and interactions");
run.Resume();
int events = 0;
run.KeyAcquired += () => events++;
run.GetKey();
run.GetKey();
Check(events==1 && run.HasKey && run.OpenExit() && run.Phase==Phase.Won && run.Stars==3,"Single key event and winning");
run.Tick(400);
Check(run.Phase==Phase.Won && run.Timer.Remaining==300,"Result freezes time");
run = new RunState();
Check(run.Hit() && !run.Hit() && run.Health.Lives==2,"Damage and invulnerability");
run.Tick(1.4f);
Check(run.Hit() && run.Health.Lives==1,"Protection expires");
run.Tick(1.4f);
Check(run.Hit() && run.Phase==Phase.Lost,"Third hit loses the run");
run = new RunState();
run.Tick(301);
Check(run.Phase==Phase.Lost && run.Timer.Remaining==0,"Timeout and clamping");
run = new RunState();
Check(run.Phase==Phase.Playing && run.Health.Lives==3 && !run.HasKey &&
    run.Timer.Remaining==TimerController.Limit,"Fresh run resets state");
Console.WriteLine("PASS: topology, collision, lock, key event, timer, pause, damage, win, loss, and new run.");
