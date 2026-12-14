using System;

namespace MazeEscape
{
    public static class Motion
    {
        const float Radius = .24f;
        public static (float X,float Y) Move(LevelManager maze,float x,float y,float dx,float dy,bool locked)
        {
            // Subdivide long frames so a movement segment cannot skip a wall.
            int steps = Math.Max(1,(int)Math.Ceiling(Math.Max(Math.Abs(dx),Math.Abs(dy))/.16f));
            dx /= steps;
            dy /= steps;
            for (int i=0;i<steps;i++)
            {
                if (CanStand(maze,x+dx,y,locked)) x += dx;
                if (CanStand(maze,x,y+dy,locked)) y += dy;
            }
            return (x,y);
        }

        public static bool CanStand(LevelManager maze,float x,float y,bool locked)
        {
            for (int iy=(int)Math.Floor(y-Radius+.5f); iy<=(int)Math.Floor(y+Radius+.5f); iy++)
                for (int ix=(int)Math.Floor(x-Radius+.5f); ix<=(int)Math.Floor(x+Radius+.5f); ix++)
                {
                    var cell = new LevelManager.Cell(ix,iy);
                    if (maze.Open(cell) && (!locked || cell != maze.Exit)) continue;
                    float nx = Math.Max(0,Math.Abs(x-ix)-.5f);
                    float ny = Math.Max(0,Math.Abs(y-iy)-.5f);
                    if (nx*nx+ny*ny < Radius*Radius) return false;
                }
            return true;
        }
    }
}