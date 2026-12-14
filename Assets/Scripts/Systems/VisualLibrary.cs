using UnityEngine;

namespace MazeEscape
{
    public sealed class VisualLibrary : ScriptableObject
    {
        public int StoneRevision;
        public Sprite[] Floor, Wall;
        public Sprite Explorer, Key, Door, Trap, Glow, Fog, Heart, FullStar, EmptyStar;
        public Material Lit, Unlit;
        public UnityEngine.Rendering.Universal.Light2D LightPrefab;
        public SpriteRenderer ExplorerPrefab, KeyPrefab, DoorPrefab, TrapPrefab;
    }
}