using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MazeEscape
{
    public sealed class DoorController : MonoBehaviour
    {
        public Transform Gate;
        public Light2D Beacon;
        public void Visit(Vector2 player,RunState run,float seconds)
        {
            Beacon.color = run.HasKey ? Art.Hex(0x39e1c2) : Art.Hex(0x617491);
            Beacon.intensity = run.HasKey ? 1.55f : .47f;
            Vector3 scale = Gate.localScale;
            scale.y = Mathf.MoveTowards(scale.y,run.HasKey ? .18f : 1,seconds*1.7f);
            Gate.localScale = scale;
            if ((player-(Vector2)transform.position).sqrMagnitude < .37f*.37f) run.OpenExit();
        }
    }
}