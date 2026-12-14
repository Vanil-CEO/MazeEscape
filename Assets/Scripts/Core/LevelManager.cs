using System;
using System.Collections.Generic;

namespace MazeEscape
{
    public sealed class LevelManager
    {
        public readonly struct Cell : IEquatable<Cell>
        {
            public int X { get; }
            public int Y { get; }
            public Cell(int x, int y) { X = x; Y = y; }
            public bool Equals(Cell other) => X == other.X && Y == other.Y;
            public override bool Equals(object obj) => obj is Cell other && Equals(other);
            public override int GetHashCode() => (X * 397) ^ Y;
            public static bool operator ==(Cell a, Cell b) => a.Equals(b);
            public static bool operator !=(Cell a, Cell b) => !a.Equals(b);
        }
        public static readonly string[] Names = { "Awakening", "The Forgotten", "Into the Darkness", "The Lost Passage", "The Final Escape" };
        public bool[,] Floor { get; }
        public Cell Start => new Cell(1, 1);
        public Cell Key { get; }
        public Cell Exit { get; }
        public IReadOnlyList<(Cell From, Cell To)> Traps { get; }
        public int Width => Floor.GetLength(0);
        public int Height => Floor.GetLength(1);
        static readonly Cell[] Directions = { new Cell(1,0), new Cell(-1,0), new Cell(0,1), new Cell(0,-1) };

        public LevelManager(int index)
        {
            var random = new Random(2813 + index * 197);
            Floor = new bool[13 + index * 4, 9 + index * 4];
            if (index == 0)
            {
                // A short route and a longer loop meet before the key.
                string[] rows = {
                    "#############", "#.......#####", "#.#####.#####",
                    "#.#.###.#####", "#.#.###.#####", "#.#.###.#####",
                    "#.#.###.#####", "#...........#", "#############"
                };
                for (int y = 0; y < Height; y++)
                    for (int x = 0; x < Width; x++)
                        Floor[x,y] = rows[Height-1-y][x] == '.';
                Key = new Cell(8,1);
                Exit = new Cell(11,1);
                var teachingTrap = new Cell(3,2);
                Traps = new[] { (teachingTrap,teachingTrap) };
                return;
            }
            var stack = new Stack<Cell>();
            stack.Push(Start);
            Floor[1,1] = true;
            while (stack.Count > 0)
            {
                Cell current = stack.Peek();
                var choices = new List<Cell>();
                foreach (Cell d in Directions)
                {
                    var next = new Cell(current.X + 2*d.X, current.Y + 2*d.Y);
                    if (next.X > 0 && next.Y > 0 && next.X < Width-1 && next.Y < Height-1 && !Open(next))
                        choices.Add(next);
                }
                if (choices.Count == 0) { stack.Pop(); continue; }
                Cell chosen = choices[random.Next(choices.Count)];
                Floor[(current.X+chosen.X)/2,(current.Y+chosen.Y)/2] = true;
                Floor[chosen.X,chosen.Y] = true;
                stack.Push(chosen);
            }

            var loops = new List<Cell>();
            for (int y = 1; y < Height-1; y++)
                for (int x = 1; x < Width-1; x++)
                    if (!Floor[x,y] && ((x%2==1 && y%2==0) || (x%2==0 && y%2==1)))
                        loops.Add(new Cell(x,y));
            for (int i = 0; i < 1 + index*3; i++)
            {
                int choice = random.Next(loops.Count);
                Cell cell = loops[choice];
                Floor[cell.X,cell.Y] = true;
                loops.RemoveAt(choice);
            }

            var fromStart = Distances(Start);

            Key = Farthest(fromStart, Start, Start);
            var fromKey = Distances(Key);
            Exit = Farthest(fromKey, Start, Key, cell => new List<Cell>(Neighbors(cell)).Count == 1);
            var safe = new HashSet<Cell>();
            Reserve(Key, fromStart, safe);
            Reserve(Exit, fromKey, safe);

            var traps = new List<(Cell, Cell)>();
            var candidates = new List<Cell>(fromStart.Keys);
            while (candidates.Count > 0 && traps.Count < 1+index*3)
            {
                int choice = random.Next(candidates.Count);
                Cell cell = candidates[choice];
                candidates.RemoveAt(choice);
                if (safe.Contains(cell) || fromStart[cell] < 4) continue;
                Cell end = cell;
                foreach (Cell neighbor in Neighbors(cell))
                    if (!safe.Contains(neighbor)) { end = neighbor; break; }
                if (end == cell && traps.Count == 0) continue;
                traps.Add((cell,end));
            }
            Traps = traps;
        }

        public bool Open(Cell cell) => cell.X >= 0 && cell.Y >= 0 && cell.X < Width && cell.Y < Height && Floor[cell.X,cell.Y];

        public IEnumerable<Cell> Neighbors(Cell cell)
        {
            foreach (Cell d in Directions)
            {
                var neighbor = new Cell(cell.X+d.X,cell.Y+d.Y);
                if (Open(neighbor)) yield return neighbor;
            }
        }

        public Dictionary<Cell,int> Distances(Cell start)
        {
            var result = new Dictionary<Cell,int> { [start] = 0 };
            var queue = new Queue<Cell>();
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                Cell current = queue.Dequeue();
                foreach (Cell next in Neighbors(current))
                    if (result.TryAdd(next,result[current]+1)) queue.Enqueue(next);
            }
            return result;
        }

        static Cell Farthest(Dictionary<Cell,int> distances, Cell excludedA, Cell excludedB, Func<Cell,bool> eligible = null)
        {
            int best = -1;
            Cell result = excludedA;
            foreach (var entry in distances)
                if (entry.Key != excludedA && entry.Key != excludedB && entry.Value > best && (eligible == null || eligible(entry.Key)))
                { best = entry.Value; result = entry.Key; }
            return result;
        }

        void Reserve(Cell cell, Dictionary<Cell,int> distances, HashSet<Cell> safe)
        {
            safe.Add(cell);
            while (distances[cell] > 0)
                foreach (Cell next in Neighbors(cell))
                    if (distances[next] == distances[cell]-1)
                    { cell = next; safe.Add(cell); break; }
        }
    }
}