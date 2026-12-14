using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace MazeEscape
{
    [InitializeOnLoad]
    public static class MazeEscapeBuilder
    {
        const string MainScene = "Assets/Scenes/MazeEscape.unity";
        const string LibraryPath = "Assets/Art/VisualLibrary.asset";
        const string PipelinePath = "Assets/Materials/Maze 2D Pipeline.asset";

        static MazeEscapeBuilder()
        {
            if (!Application.isBatchMode)
                EditorApplication.delayCall += FirstImport;
        }

        static void FirstImport()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScene) != null) return;
            for (int i=0;i<SceneManager.sceneCount;i++)
                if (SceneManager.GetSceneAt(i).isDirty) return;
            Generate();
            EditorSceneManager.OpenScene(MainScene);
        }

        [MenuItem("Tools/Maze Escape/Generate Complete Game")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            foreach (string folder in new[] {"Art","Materials","Prefabs","Scenes"})
                if (!AssetDatabase.IsValidFolder("Assets/"+folder)) AssetDatabase.CreateFolder("Assets",folder);

            ConfigureProject();
            var art = CreateVisuals();
            CreateScenes(art);
            AssetDatabase.SaveAssets();
            Debug.Log("Maze Escape generated. Open Assets/Scenes/MazeEscape.unity and press Play.");
        }

        static void ConfigureProject()
        {
            var renderer = AssetDatabase.LoadAssetAtPath<Renderer2DData>("Assets/Materials/Maze Renderer.asset");
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<Renderer2DData>();
                AssetDatabase.CreateAsset(renderer,"Assets/Materials/Maze Renderer.asset");
            }
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipeline == null)
            {
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(pipeline,PipelinePath);
            }
            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
            PlayerSettings.productName = "Maze Escape";
            PlayerSettings.companyName = "Ivan Zlotkovskyi";
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.resizableWindow = true;
        }

        static VisualLibrary CreateVisuals()
        {
            var library = AssetDatabase.LoadAssetAtPath<VisualLibrary>(LibraryPath);
            if (library == null)
            {
                library = ScriptableObject.CreateInstance<VisualLibrary>();
                AssetDatabase.CreateAsset(library,LibraryPath);
            }
            if (library.Floor == null || library.Floor.Length != 6 || library.Floor[0] == null)
            {
                var art = new Art();
                library.Floor = art.Floor;
                library.Wall = art.Wall;
                library.Explorer = art.Explorer;
                library.Key = art.Key;
                library.Door = art.Door;
                library.Trap = art.Trap;
                library.Glow = art.Glow;
                library.Fog = art.Fog;
                library.Heart = art.Heart;
                library.FullStar = art.FullStar;
                library.EmptyStar = art.EmptyStar;
                foreach (Sprite sprite in art.All())
                {
                    AssetDatabase.AddObjectToAsset(sprite.texture,library);
                    AssetDatabase.AddObjectToAsset(sprite,library);
                }
            }
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssetIfDirty(library);
            library.Lit = Material("Labyrinth Lit","Universal Render Pipeline/2D/Sprite-Lit-Default");
            library.Unlit = Material("Labyrinth Unlit","Universal Render Pipeline/2D/Sprite-Unlit-Default");
            library.ExplorerPrefab = Prefab("Explorer",library.Explorer,library.Lit);
            library.KeyPrefab = Prefab("Brass Key",library.Key,library.Unlit);
            library.DoorPrefab = Prefab("Iron Gate",library.Door,library.Lit);
            library.TrapPrefab = Prefab("Pressure Saw",library.Trap,library.Unlit);
            library.LightPrefab = LightPrefab();
            if (library.StoneRevision < 2)
            {
                Art.UpdateStone(library.Floor,library.Wall);
                foreach (var sprite in library.Floor) EditorUtility.SetDirty(sprite.texture);
                foreach (var sprite in library.Wall) EditorUtility.SetDirty(sprite.texture);
                library.StoneRevision = 2;
            }
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssetIfDirty(library);
            return library;
        }

        static Light2D LightPrefab()
        {
            const string path = "Assets/Prefabs/Lantern Light.prefab";
            var saved = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (saved != null) return saved.GetComponent<Light2D>();
            var temporary = new GameObject("Lantern Light");
            var light = temporary.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            // URP 17.0.3 initializes sorting layers only in the Editor.
            var serialized = new SerializedObject(light);
            var layers = serialized.FindProperty("m_ApplyToSortingLayers");
            layers.arraySize = 1;
            layers.GetArrayElementAtIndex(0).intValue = SortingLayer.NameToID("Default");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            saved = PrefabUtility.SaveAsPrefabAsset(temporary,path);
            UnityEngine.Object.DestroyImmediate(temporary);
            return saved.GetComponent<Light2D>();
        }

        static Material Material(string label,string shaderName)
        {
            string path = "Assets/Materials/"+label+".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            var shader = Shader.Find(shaderName) ?? throw new InvalidOperationException("Missing shader "+shaderName);
            material = new Material(shader);
            AssetDatabase.CreateAsset(material,path);
            return material;
        }

        static SpriteRenderer Prefab(string label,Sprite sprite,Material material)
        {
            string path = "Assets/Prefabs/"+label+".prefab";
            var saved = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (saved != null) return saved.GetComponent<SpriteRenderer>();
            var temporary = new GameObject(label);
            var renderer = temporary.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            saved = PrefabUtility.SaveAsPrefabAsset(temporary,path);
            UnityEngine.Object.DestroyImmediate(temporary);
            return saved.GetComponent<SpriteRenderer>();
        }

        static void CreateScenes(VisualLibrary art)
        {
            var original = SceneManager.GetActiveScene();
            bool untitled = string.IsNullOrEmpty(original.path);
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScene) == null)
            {
                var mode = untitled ? NewSceneMode.Single : NewSceneMode.Additive;
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,mode);
                SceneManager.SetActiveScene(scene);
                var manager = new GameObject("Maze Escape").AddComponent<GameManager>();
                manager.Visuals = art;
                EditorSceneManager.SaveScene(scene,MainScene);
                if (untitled) original = scene;
                else EditorSceneManager.CloseScene(scene,true);
            }
            else if (untitled)
                original = EditorSceneManager.OpenScene(MainScene);

            var slate = PreviewTile("Slate",art.Floor[2],false);
            var basalt = PreviewTile("Basalt",art.Wall[2],true);
            for (int i=0;i<LevelManager.Names.Length;i++)
            {
                string path = "Assets/Scenes/Chamber "+(i+1)+".unity";
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null) continue;
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
                SceneManager.SetActiveScene(scene);
                var grid = new GameObject(LevelManager.Names[i],typeof(Grid));
                var floor = PreviewLayer(grid,"Slate",false);
                var walls = PreviewLayer(grid,"Basalt",true);
                var map = new LevelManager(i);
                for (int y=0;y<map.Height;y++)
                    for (int x=0;x<map.Width;x++)
                    {
                        var pos = new Vector3Int(x,y,0);
                        var cell = new LevelManager.Cell(x,y);
                        if (map.Open(cell)) floor.SetTile(pos,slate);
                        else if (map.Neighbors(cell).GetEnumerator().MoveNext()) walls.SetTile(pos,basalt);
                    }
                Place(art.ExplorerPrefab,map.Start);
                Place(art.KeyPrefab,map.Key);
                Place(art.DoorPrefab,map.Exit);
                foreach (var trap in map.Traps) Place(art.TrapPrefab,trap.From);
                EditorSceneManager.SaveScene(scene,path);
                EditorSceneManager.CloseScene(scene,true);
            }
            if (original.IsValid() && original.isLoaded) SceneManager.SetActiveScene(original);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MainScene,true) };
        }

        static Tile PreviewTile(string label,Sprite sprite,bool solid)
        {
            string path = "Assets/Art/"+label+" Tile.asset";
            var result = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (result != null) return result;
            result = ScriptableObject.CreateInstance<Tile>();
            result.sprite = sprite;
            result.colliderType = solid ? Tile.ColliderType.Grid : Tile.ColliderType.None;
            AssetDatabase.CreateAsset(result,path);
            return result;
        }

        static Tilemap PreviewLayer(GameObject grid,string label,bool solid)
        {
            var layer = new GameObject(label,typeof(Tilemap),typeof(TilemapRenderer));
            layer.transform.SetParent(grid.transform);
            layer.transform.localPosition = new Vector3(-.5f,-.5f,0);
            layer.GetComponent<TilemapRenderer>().sortingOrder = solid ? 2 : 0;
            if (solid) layer.AddComponent<TilemapCollider2D>();
            return layer.GetComponent<Tilemap>();
        }

        static void Place(SpriteRenderer prefab,LevelManager.Cell cell)
        {
            var item = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject);
            item.transform.position = new Vector3(cell.X,cell.Y,0);
            item.GetComponent<SpriteRenderer>().sortingOrder = 5;
        }

        [MenuItem("Tools/Maze Escape/Build Windows")]
        public static void BuildWindows()
        {
            Generate();
            string output = Environment.GetEnvironmentVariable("MAZE_ESCAPE_BUILD_PATH");
            if (string.IsNullOrWhiteSpace(output)) output = "Builds/Windows/MazeEscape.exe";
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output)));
            var report = BuildPipeline.BuildPlayer(new[] {MainScene},output,
                BuildTarget.StandaloneWindows64,BuildOptions.None);
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Windows build failed: "+report.summary.result);
            Debug.Log("Windows build ready: "+output);
        }
    }
}
