using UnityEngine;

namespace MazeEscape
{
    public sealed class CameraController : MonoBehaviour
    {
        Vector3 velocity;
        public void Aim(Vector2 target,bool snap = false)
        {
            Vector3 destination = new Vector3(target.x,target.y,-10);
            transform.position = snap ? destination : Vector3.SmoothDamp(transform.position,destination,ref velocity,.2f);
            if (snap) velocity = Vector3.zero;
        }
    }
}