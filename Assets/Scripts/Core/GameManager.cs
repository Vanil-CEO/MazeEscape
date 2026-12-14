using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace MazeEscape
{
    public sealed class GameManager : MonoBehaviour
    {
        public VisualLibrary Visuals;
        public Art Art { get; private set; }
        public AudioManager Audio { get; private set; }
        public RunState Run { get; private set; }
        public Phase Phase => Run?.Phase ?? MazeEscape.Phase.Menu;
        public int Index { get; private set; }
        public float Notice { get; private set; }
        public bool Final => Index == LevelManager.Names.Length-1;
        public float Elapsed => TimerController.Limit-Run.Timer.Remaining;
        public string ScreenName { get; set; } = "home";
        LevelManager level;
        GameObject world;
        Camera view;
        CameraController cameraRig;
        Material lit, unlit;
        PlayerController player;
        KeyController key;
        DoorController door;
        Transform fog;
        readonly List<TrapController> traps = new List<TrapController>();
        readonly List<Light2D> lamps = new List<Light2D>();
        readonly List<Transform> mist = new List<Transform>();
        readonly List<Transform> motes = new List<Transform>();
        readonly Sprite[,] walkFrames = new Sprite[3,8];
        readonly Sprite[,] idleFrames = new Sprite[3,4];
        readonly Sprite[] edges = new Sprite[16];
        Sprite waystone;
        float clock;

        void Awake()
        {
            Art = new Art(Visuals);
            for (int direction=0;direction<3;direction++)
            {
                for (int i=0;i<8;i++) walkFrames[direction,i] = Art.ExplorerFrame(direction,i,true);
                for (int i=0;i<4;i++) idleFrames[direction,i] = Art.ExplorerFrame(direction,i,false);
            }
            for (int mask=1;mask<edges.Length;mask++) edges[mask] = Art.WallEdges(mask);
            waystone = Art.Junction();
            unlit = Visuals != null ? Visuals.Unlit : new Material(Shader.Find("Sprites/Default"));
            lit = Visuals != null ? Visuals.Lit : unlit;
            var cameraObject = new GameObject("Orthographic camera");
            view = cameraObject.AddComponent<Camera>();
            view.orthographic = true;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Art.Hex(0x060b14);
            cameraObject.AddComponent<AudioListener>();
            cameraRig = cameraObject.AddComponent<CameraController>();
            Audio = new AudioManager(gameObject);
            SettingsManager.Apply();
            gameObject.AddComponent<UIManager>().Bind(this);
            Home();
        }

        public void Home()
        {
            Run = null;
            ScreenName = "home";
            Prepare(3,true);
        }

        public void StartLevel(int index)
        {
            Index = Mathf.Clamp(index,0,SaveManager.Unlocked);
            ScreenName = "home";
            Notice = 0;
            Run = new RunState();
            Run.KeyAcquired += () => { Notice = 3.2f; Audio.Play("key"); };
            Prepare(Index,false);
        }

        void Prepare(int index,bool menu)
        {
            if (world != null) { world.SetActive(false); Destroy(world); }
            world = new GameObject("Labyrinth");
            world.AddComponent<Grid>();
            traps.Clear(); lamps.Clear(); motes.Clear(); mist.Clear();
            clock = 0;
            level = new LevelManager(index);
            var floor = Layer("Slate",0);
            var walls = Layer("Basalt",3);
            var trim = Layer("Corridor shadows",1,false);
            var stamps = Layer("Inlaid waystones",2,false);
            floor.color = Art.Hex(FloorTints[index]);
            walls.color = Art.Hex(WallTints[index]);
            var trimTiles = Tiles(edges,false);
            var stamp = Tiles(new[] {waystone},false)[0];
            var floorTiles = Tiles(Art.Floor,false);
            var wallTiles = Tiles(Art.Wall,true);
            var random = new System.Random(981+index);
            for (int y=0;y<level.Height;y++)
                for (int x=0;x<level.Width;x++)
                {
                    var cell = new LevelManager.Cell(x,y);
                    var tile = new Vector3Int(x,y,0);
                    if (level.Open(cell))
                    {
                        floor.SetTile(tile,floorTiles[random.Next(floorTiles.Length)]);
                        int mask = BoundaryMask(cell);
                        if (mask!=0) trim.SetTile(tile,trimTiles[mask]);
                        if (mask==0 || mask==1 || mask==2 || mask==4 || mask==8)
                            if (cell!=level.Key && cell!=level.Exit) stamps.SetTile(tile,stamp);
                        if (random.NextDouble()<.095)
                            lamps.Add(Point("Cold brazier",Pos(cell),2.6f,Art.Hex(0x489fe8),.69f));
                        continue;
                    }
                    if (level.Neighbors(cell).GetEnumerator().MoveNext())
                        walls.SetTile(tile,wallTiles[random.Next(wallTiles.Length)]);
                }
            walls.gameObject.AddComponent<TilemapCollider2D>();
            AddWallShadows(walls);
            for (int i=0; i<5; i++)
            {
                var haze = Mark("Cold mist",Art.Glow,Vector2.zero,4,false);
                haze.color = new Color(.32f,.49f,.70f,.13f);
                haze.transform.localScale = new Vector3(10+i,3+i*.5f,1);
                mist.Add(haze.transform);
            }
            var ambient = Light("Night ambient",Vector2.zero,world.transform);

            ambient.lightType = Light2D.LightType.Global;
            ambient.color = Art.Hex(0xc2d8f9);
            ambient.intensity = index==2 || index==4 ? .49f : .83f;
            for (int i=0;i<43;i++)
            {
                var mote = Mark("Suspended dust",Art.Glow,Vector2.zero,11,false);
                mote.color = new Color(.52f,.83f,1,.4f);
                mote.transform.localScale = Vector3.one*(.07f+(float)random.NextDouble()*.14f);
                motes.Add(mote.transform);
            }
            if (menu)
            {
                view.orthographicSize = 8.4f;
                cameraRig.Aim(new Vector2(10,9),true);
                return;
            }

            Vector2 start = Pos(level.Start);
            var actor = Node("Explorer",start);
            player = actor.AddComponent<PlayerController>();
            var explorer = Mark("Cloak and lantern",Art.Explorer,start,8,true,actor.transform);
            explorer.transform.localScale = Vector3.one*1.1f;
            var contact = Mark("Contact shadow",Art.Glow,start+Vector2.down*.26f,7,false,actor.transform);
            contact.color = new Color(.01f,.019f,.029f,.92f);
            contact.transform.localScale = new Vector3(1.04f,.56f,1);
            var lantern = Point("Travel lantern",start,index==2 || index==4 ? 3.6f : 5.1f,Art.Hex(0x84c9f4),1.32f,actor.transform);
            lantern.shadowsEnabled = true;
            lantern.shadowIntensity = .66f;
            lantern.shadowSoftness = .34f;
            player.Bind(explorer,lantern.transform,walkFrames,idleFrames);

            Vector2 keyPosition = Pos(level.Key);
            var relic = Mark("Brass key",Art.Key,keyPosition,6,false);
            key = relic.gameObject.AddComponent<KeyController>();
            relic.transform.localScale = Vector3.one*.83f;
            Point("Key halo",keyPosition,2.25f,Art.Hex(0xffbb62),1.45f,relic.transform);

            Vector2 exit = Pos(level.Exit);
            var gate = Node("Exit",exit);
            door = gate.AddComponent<DoorController>();
            door.Gate = Mark("Portcullis",Art.Door,exit,6,true,gate.transform).transform;
            door.Beacon = Point("Exit beacon",exit,2.4f,Art.Hex(0x617491),.47f,gate.transform);

            int ordinal = 0;
            foreach (var route in level.Traps)
            {
                var hazard = Node("Pressure trap",Pos(route.From)).AddComponent<TrapController>();
                hazard.From = Pos(route.From);
                hazard.To = Pos(route.To);
                hazard.Offset = ordinal++;
                hazard.Disc = Mark("Saw",Art.Trap,hazard.From,5,false,hazard.transform).transform;
                hazard.Glow = Point("Warning",hazard.From,1.7f,Art.Hex(0xff514d),.8f,hazard.transform);
            }
            if (index==2 || index==4)
            {
                fog = Mark("Lantern falloff",Art.Fog,start,15,false).transform;
                fog.localScale = Vector3.one*26;
            }
            else fog = null;
            view.orthographicSize = 4.55f;
            cameraRig.Aim(FramePlayer(start),true);
        }

        void Update()
        {
            Audio.Refresh();
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (Phase == MazeEscape.Phase.Playing) TogglePause();
                else if (Phase == MazeEscape.Phase.Paused)
                {
                    if (ScreenName == "settings") ScreenName = "home";
                    else TogglePause();
                }
                else if (Phase == MazeEscape.Phase.Menu) ScreenName = "home";
            }
            float dt = Mathf.Min(Time.deltaTime,.05f);
            if (Phase == MazeEscape.Phase.Menu || Phase == MazeEscape.Phase.Playing)
            {
                clock += dt;
                for (int i=0;i<lamps.Count;i++)
                    lamps[i].intensity = .61f+.19f*Mathf.Sin(clock*1.7f+i*2.31f);
                for (int i=0;i<mist.Count;i++)
                    mist[i].position = new Vector3(Mathf.Repeat(i*4.81f+clock*.23f,level.Width),
                        level.Height*(.12f+.17f*i)+Mathf.Sin(clock*.4f+i)*.7f,0);
                for (int i=0;i<motes.Count;i++)
                    motes[i].position = new Vector3(Mathf.Repeat(i*4.618f+clock*.17f,level.Width),
                        Mathf.Repeat(i*7.15f+clock*.28f,level.Height),0);
            }
            if (Phase == MazeEscape.Phase.Menu)
            {
                cameraRig.Aim(new Vector2(10+2.1f*Mathf.Sin(clock*.16f),9+1.1f*Mathf.Cos(clock*.2f)));
                return;
            }
            if (Phase != MazeEscape.Phase.Playing) return;
            Run.Tick(Time.deltaTime);
            Notice = Mathf.Max(0,Notice-dt);
            if (Phase == MazeEscape.Phase.Playing)
            {
                player.Walk(level,dt,Run);
                if (player.MovedStep) Audio.Play("step");
                Vector2 location = player.transform.position;
                if (!Run.HasKey) { key.Animate(clock); key.Visit(location,Run); }
                foreach (var trap in traps) trap.Tick(clock,location,Run,Audio);
                door.Visit(location,Run,dt);
                cameraRig.Aim(FramePlayer(location));
                if (fog != null)
                {
                    fog.position = location;
                    fog.localScale = Vector3.one*Mathf.Max(26,view.orthographicSize*view.aspect*4);
                }
            }
            if (Phase == MazeEscape.Phase.Won)
            {
                SaveManager.Record(Index,Run.Stars,Elapsed);
                Audio.Play("door");
                Audio.Play("win");
            }
            else if (Phase == MazeEscape.Phase.Lost) Audio.Play("lose");
        }

        public void TogglePause()
        {
            ScreenName = "home";
            if (Phase == MazeEscape.Phase.Paused) Run.Resume(); else Run.Pause();
        }

        Vector2 FramePlayer(Vector2 location)
        {
            float halfHeight = view.orthographicSize;
            float halfWidth = halfHeight*view.aspect;
            return new Vector2(FrameAxis(location.x,halfWidth,level.Width),FrameAxis(location.y,halfHeight,level.Height));
        }

        static float FrameAxis(float position,float halfView,int cells)
        {
            const float margin = 1.25f;
            float min = halfView-margin;
            float max = cells-1+margin-halfView;
            return min < max ? Mathf.Clamp(position,min,max) : (cells-1)*.5f;
        }

        static Vector2 Pos(LevelManager.Cell cell) => new Vector2(cell.X,cell.Y);
        GameObject Node(string label,Vector2 position,Transform parent = null)
        {
            var item = new GameObject(label);
            item.transform.SetParent(parent != null ? parent : world.transform);
            item.transform.position = position;
            return item;
        }

        SpriteRenderer Mark(string label,Sprite sprite,Vector2 position,int order,bool shaded,Transform parent = null)
        {
            SpriteRenderer prefab = null;
            if (Visuals != null)
            {
                if (sprite == Art.Explorer) prefab = Visuals.ExplorerPrefab;
                else if (sprite == Art.Key) prefab = Visuals.KeyPrefab;
                else if (sprite == Art.Door) prefab = Visuals.DoorPrefab;
                else if (sprite == Art.Trap) prefab = Visuals.TrapPrefab;
            }
            var renderer = prefab != null
                ? Instantiate(prefab,position,Quaternion.identity,parent != null ? parent : world.transform)
                : Node(label,position,parent).AddComponent<SpriteRenderer>();
            renderer.name = label;
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            renderer.sharedMaterial = shaded ? lit : unlit;
            return renderer;
        }

        Light2D Point(string label,Vector2 position,float reach,Color color,float strength,Transform parent = null)
        {
            var light = Light(label,position,parent != null ? parent : world.transform);
            light.lightType = Light2D.LightType.Point;
            light.pointLightInnerRadius = .15f;
            light.pointLightOuterRadius = reach;
            light.color = color;
            light.intensity = strength;
            return light;
        }

        Light2D Light(string label,Vector2 position,Transform parent)
        {
            var light = Instantiate(Visuals.LightPrefab,position,Quaternion.identity,parent);
            light.name = label;
            return light;
        }

        void AddWallShadows(Tilemap walls)
        {
            // Merge horizontal runs so the lantern renders fewer shadow casters.
            for (int y=0;y<level.Height;y++)
            {
                int x=0;
                while (x<level.Width)
                {
                    if (!walls.HasTile(new Vector3Int(x,y,0))) { x++; continue; }
                    int first = x++;
                    while (x<level.Width && walls.HasTile(new Vector3Int(x,y,0))) x++;
                    var strip = Node("Wall shadow",new Vector2((first+x-1)*.5f,y));
                    strip.transform.localScale = new Vector3(x-first,.93f,1);
                    strip.AddComponent<ShadowCaster2D>();
                }
            }
        }

        static readonly int[] FloorTints = {0xafd8d4,0x9cb6c9,0x80aabf,0xa7c5b4,0xa1aac9};
        static readonly int[] WallTints = {0xf4ecd9,0xe2e4dd,0xd5dadf,0xe7e0c4,0xe6d8da};

        int BoundaryMask(LevelManager.Cell cell)
        {
            int x = cell.X, y = cell.Y;
            int mask = 0;
            if (!level.Open(new LevelManager.Cell(x-1,y))) mask |= 1;
            if (!level.Open(new LevelManager.Cell(x+1,y))) mask |= 2;
            if (!level.Open(new LevelManager.Cell(x,y-1))) mask |= 4;
            if (!level.Open(new LevelManager.Cell(x,y+1))) mask |= 8;
            return mask;
        }

        Tilemap Layer(string label,int order,bool shaded = true)
        {
            var tilemap = Node(label,Vector2.zero).AddComponent<Tilemap>();
            tilemap.transform.localPosition = new Vector3(-.5f,-.5f,0);
            var renderer = tilemap.gameObject.AddComponent<TilemapRenderer>();
            renderer.sharedMaterial = shaded ? lit : unlit;
            renderer.sortingOrder = order;
            return tilemap;
        }

        readonly Dictionary<Sprite,Tile> tiles = new Dictionary<Sprite,Tile>();
        Tile[] Tiles(Sprite[] sprites,bool solid)
        {
            var result = new Tile[sprites.Length];
            for (int i=0;i<sprites.Length;i++)
            {
                if (sprites[i] == null) continue;
                if (!tiles.TryGetValue(sprites[i],out var tile))
                {
                    tile = ScriptableObject.CreateInstance<Tile>();
                    tile.sprite = sprites[i];
                    tile.colliderType = solid ? Tile.ColliderType.Grid : Tile.ColliderType.None;
                    tiles.Add(sprites[i],tile);
                }
                result[i] = tile;
            }
            return result;
        }
    }
}