using UnityEngine;

namespace MazeEscape
{
    public sealed class PlayerController : MonoBehaviour
    {
        SpriteRenderer sprite;
        Transform lantern;
        Sprite[,] walkFrames, idleFrames;
        Vector2 velocity;
        float stepDistance, gait, idleTime;
        int facing;
        bool flip;
        public bool MovedStep { get; private set; }

        public void Bind(SpriteRenderer visual,Transform light,Sprite[,] walk,Sprite[,] idle)
        {
            sprite = visual;
            lantern = light;
            walkFrames = walk;
            idleFrames = idle;
            sprite.sprite = idleFrames[0,0];
        }

        public void Walk(LevelManager level,float seconds,RunState run)
        {
            Vector2 input = new Vector2(
                (Held(KeyCode.D,KeyCode.RightArrow)?1:0)-(Held(KeyCode.A,KeyCode.LeftArrow)?1:0),
                (Held(KeyCode.W,KeyCode.UpArrow)?1:0)-(Held(KeyCode.S,KeyCode.DownArrow)?1:0)).normalized;
            velocity = Vector2.MoveTowards(velocity,input*3.65f,seconds*23);
            Vector2 before = transform.position;
            var position = Motion.Move(level,before.x,before.y,velocity.x*seconds,velocity.y*seconds,!run.HasKey);
            transform.position = new Vector3(position.X,position.Y,0);
            Vector2 traveled = (Vector2)transform.position-before;
            float distance = traveled.magnitude;
            stepDistance += distance;
            MovedStep = stepDistance >= .58f;
            if (MovedStep) stepDistance -= .58f;

            if (input != Vector2.zero)
            {
                if (Mathf.Abs(input.x)>Mathf.Abs(input.y) ||
                    (Mathf.Abs(input.x)==Mathf.Abs(input.y) && facing==1))
                {
                    facing = 1;
                    flip = input.x < 0;
                }
                else
                {
                    facing = input.y>0 ? 2 : 0;
                    flip = false;
                }
            }

            bool moving = distance > seconds*.15f;
            if (moving)
            {
                gait = Mathf.Repeat(gait+distance/.92f,1);
                idleTime = 0;
                sprite.sprite = walkFrames[facing,Mathf.FloorToInt(gait*8)];
            }
            else
            {
                idleTime = Mathf.Repeat(idleTime+seconds*.86f,1);
                sprite.sprite = idleFrames[facing,Mathf.FloorToInt(idleTime*4)];
            }
            sprite.flipX = flip;
            float handX = facing==2 ? -.26f : facing==1 ? .39f : .33f;
            float swing = moving ? Mathf.Sin(gait*2*Mathf.PI)*.054f : Mathf.Sin(idleTime*2*Mathf.PI)*.015f;
            lantern.localPosition = new Vector3(flip ? -handX : handX,-.23f+swing,0);
            float protection = run.Health.Protection;
            sprite.color = protection>0 && Mathf.Repeat(protection*9,1)>.56f
                ? new Color(1,.52f,.48f,.73f) : Color.white;
        }

        static bool Held(KeyCode a,KeyCode b) => Input.GetKey(a) || Input.GetKey(b);
    }
}