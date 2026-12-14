using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MazeEscape
{
    public sealed class TrapController : MonoBehaviour
    {
        public Vector2 From, To;
        public int Offset;
        public Transform Disc;
        public Light2D Glow;
        bool wasActive;

        public void Tick(float time,Vector2 player,RunState run,AudioManager audio)
        {
            float cycle = time+Offset*.67f;
            bool active = Mathf.Repeat(cycle,3.15f)<2.02f;
            transform.position = Vector2.Lerp(From,To,(Mathf.Sin(cycle*1.91f)+1)*.5f);
            Disc.localRotation = Quaternion.Euler(0,0,cycle*(active ? -220 : -48));
            Disc.localScale = Vector3.one*(active ? .89f : .55f);
            Glow.intensity = active ? 1.1f : .32f;
            float distance = (player-(Vector2)transform.position).sqrMagnitude;
            if (active && !wasActive && distance<25) audio.Play("trap");
            wasActive = active;
            if (active && distance<.43f*.43f && run.Hit()) audio.Play("hit");
        }
    }
}