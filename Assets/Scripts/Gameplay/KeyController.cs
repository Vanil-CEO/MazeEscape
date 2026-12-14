using UnityEngine;

namespace MazeEscape
{
    public sealed class KeyController : MonoBehaviour
    {
        Vector3 origin;
        void Awake() => origin = transform.position;
        public void Animate(float time) => transform.position = origin+Vector3.up*Mathf.Sin(time*3.1f)*.13f;
        public void Visit(Vector2 player,RunState run)
        {
            if ((player-(Vector2)transform.position).sqrMagnitude > .43f*.43f) return;
            run.GetKey();
            gameObject.SetActive(false);
        }
    }
}