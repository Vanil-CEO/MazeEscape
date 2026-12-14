using System.Collections.Generic;
using UnityEngine;
using static MazeEscape.LocalizationManager;

namespace MazeEscape
{
    public sealed class UIManager : MonoBehaviour
    {
        static readonly Color Ink = Art.Hex(0x080f1c), Rail = Art.Hex(0x203747), Blue = Art.Hex(0x79c7cc),
            Ivory = Art.Hex(0xe9f1f2), Muted = Art.Hex(0xa5bcc9), Gold = Art.Hex(0xefc57c), Red = Art.Hex(0xf2787b);
        readonly Dictionary<string, float> hover = new Dictionary<string, float>();
        GameManager game;
        GUIStyle type, slider, thumb;
        Font titleFont, bodyFont;
        float width, height;

        public void Bind(GameManager manager) => game = manager;

        void OnGUI()
        {
            if (game == null) return;
            if (type == null)
            {
                titleFont = Font.CreateDynamicFontFromOSFont(new[] {"Georgia","Times New Roman","Arial"},26);
                bodyFont = Font.CreateDynamicFontFromOSFont(new[] {"Segoe UI","Arial"},18);
                type = new GUIStyle(GUI.skin.label) { clipping = TextClipping.Overflow };
                slider = new GUIStyle(GUI.skin.horizontalSlider);
                thumb = new GUIStyle(GUI.skin.horizontalSliderThumb);
            }

            float scale = Mathf.Min(Screen.width/1050f,Screen.height/660f);
            width = Screen.width/scale;
            height = Screen.height/scale;
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale,scale,1));

            if (game.Phase == Phase.Menu)
            {
                if (game.ScreenName == "home") Home();
                else Modal();
            }
            else
            {
                Hud();
                if (game.Phase != Phase.Playing) Modal();
            }
            GUI.matrix = previous;
        }

        void Home()
        {
            Fill(0,0,width,height,new Color(.018f,.04f,.08f,.22f));
            for (int i=0;i<32;i++)
                Fill(i*18,0,19,height,new Color(.015f,.033f,.066f,.96f*(1-i/32f)));
            float y = (height-596)/2;
            float x = Mathf.Max(44,width*.075f);
            Fill(x,y+6,50,3,Blue);
            Label(x+62,y-7,420,30,L("THE LANTERN CHAMBERS","ЗАЛИ ЛІХТАРЯ"),13,Blue);
            Label(x-4,y+26,470,76,"MAZE",79,Ivory,serif:true);
            Label(x-4,y+103,470,70,"ESCAPE",79,Ivory,serif:true);
            Label(x,y+195,470,25,L("Find the key. Reach the gate.","Знайди ключ. Дістанься до брами."),17,Muted);
            float row = y+245;
            if (Button(x,row,320,49,L("Play","Грати"),true)) { game.StartLevel(0); return; }
            if (Button(x,row+58,320,42,L("Continue","Продовжити"),enabled:SaveManager.Unlocked>0 || SaveManager.Best(0)>0)) game.StartLevel(SaveManager.Unlocked);
            if (Button(x,row+108,320,42,L("Level Select","Вибір рівня"))) game.ScreenName = "levels";
            if (Button(x,row+158,320,42,L("Settings","Налаштування"))) game.ScreenName = "settings";
            if (Button(x,row+208,155,42,L("Credits","Автори"))) game.ScreenName = "credits";
            if (Button(x+165,row+208,155,42,L("Exit","Вийти"))) Exit();
            Fill(x,y+538,320,1,Rail);
            Label(x,y+550,430,30,L("WASD / ARROWS   ·   ESC TO PAUSE","WASD / СТРІЛКИ   ·   ESC — ПАУЗА"),12,Muted);
        }

        void Hud()
        {
            var run = game.Run;
            Fill(24,20,340,68,Ink);
            Fill(24,20,3,68,Blue);
            Label(42,25,310,24,L("CHAMBER","ЗАЛА")+"   "+(game.Index+1).ToString("00"),12,Blue);
            Label(42,47,310,32,Level(game.Index),23,Ivory,serif:true);
            Fill(width/2-66,20,132,68,Ink);
            Color timer = run.Timer.Remaining < 30 ?
                Color.Lerp(Red,Gold,.5f+.5f*Mathf.Sin(Time.unscaledTime*5)) : Ivory;
            Label(width/2-66,20,132,68,TimeText(Mathf.CeilToInt(run.Timer.Remaining)),31,timer,TextAnchor.MiddleCenter);
            Fill(width-273,20,185,68,Ink);
            for (int i=0;i<3;i++)
                Icon(game.Art.Heart,width-261+i*35,37,31,i<run.Health.Lives ? Red : Rail);
            Fill(width-148,33,1,42,Rail);
            Icon(game.Art.Key,width-137,32,42,run.HasKey ? Gold : Muted*.62f);
            if (game.Phase == Phase.Playing && Button(width-78,20,54,68,"Ⅱ")) game.TogglePause();

            string objective = run.HasKey ? L("GOAL  /  Reach the exit","ЦІЛЬ  /  Дістанься до виходу") : L("GOAL  /  Find the brass key","ЦІЛЬ  /  Знайди латунний ключ");
            float bottom = height-68;
            if (game.Index == 0)
            {
                Fill(24,bottom,394,44,Ink);
                Label(40,bottom,93,44,L("STEP","КРОК") + (run.HasKey ? " 2 / 2" : " 1 / 2"),13,run.HasKey ? Blue : Gold);
                Fill(127,bottom+10,1,24,Rail);
                string instruction = run.HasKey
                    ? L("Gate open. Head to the exit.","Браму відчинено. Йди до виходу.")
                    : L("Find the brass key.","Знайди латунний ключ.");
                Label(141,bottom,261,44,instruction,15,Ivory);
            }
            else
            {
                Fill(24,bottom,340,44,Ink);
                Label(41,bottom,310,44,objective,15,run.HasKey ? Blue : Ivory);
            }
            if (game.Index == 0 && !run.HasKey)
            {
                Fill(width-286,bottom,262,44,Ink);
                Label(width-273,bottom,236,44,L("MOVE  /  WASD or arrow keys","РУХ  /  WASD або стрілки"),14,Muted);
            }
            if (game.Notice > 0 && game.Phase == Phase.Playing)
            {
                Fill(width/2-230,112,460,45,Ink);
                Fill(width/2-230,112,460,2,Gold);
                Label(width/2-230,112,460,45,L("KEY ACQUIRED — FIND THE EXIT","КЛЮЧ ЗНАЙДЕНО — ШУКАЙ ВИХІД"),17,Gold,TextAnchor.MiddleCenter);
            }
        }

        void Modal()
        {
            // Capture the background so the pause button cannot receive modal clicks.
            if (Event.current.type == EventType.MouseDown && !new Rect(width/2-395,height/2-299,790,598).Contains(Event.current.mousePosition))
                Event.current.Use();
            Fill(0,0,width,height,new Color(.015f,.024f,.05f,.79f));
            float x = width/2-395,y = height/2-299;
            Fill(x-1,y-1,792,600,Rail);
            Fill(x,y,790,598,Ink);
            Fill(x,y,790,3,Blue);
            Fill(x+38,y+110,714,1,Rail);
            if (game.ScreenName == "settings") Settings(x,y);
            else if (game.ScreenName == "credits") Credits(x,y);
            else if (game.ScreenName == "levels") Levels(x,y);
            else if (game.Phase == Phase.Paused) Pause(x,y);
            else Result(x,y);
        }

        void Heading(float x,float y,string category,string heading)
        {
            Label(x+39,y+18,650,24,category,13,Blue);
            Label(x+36,y+45,696,61,heading,42,Ivory,serif:true);
        }

        void Levels(float x,float y)
        {
            Heading(x,y,L("CAMPAIGN","КАМПАНІЯ"),L("Choose a chamber","Вибери залу"));
            for (int i=0;i<5;i++)
            {
                float row = y+128+i*71;
                bool available = i<=SaveManager.Unlocked;
                Fill(x+38,row,714,58,available ? Art.Hex(0x122637) : Art.Hex(0x101b29));
                Fill(x+38,row,2,58,available ? Blue : Rail);
                Label(x+55,row,45,58,(i+1).ToString("00"),16,available ? Blue : Muted);
                Label(x+104,row,290,58,Level(i),23,available ? Ivory : Muted,serif:true);
                int stars = SaveManager.Stars(i);
                for (int s=0;s<3;s++)
                    Icon(s<stars ? game.Art.FullStar : game.Art.EmptyStar,x+406+s*27,row+16,26,s<stars ? Gold : Muted);
                if (Button(x+544,row+8,190,42,available ? L("Enter","Увійти") : L("Locked","Зачинено"),enabled:available))
                    game.StartLevel(i);
            }
            Back(x,y);
        }

        void Settings(float x,float y)
        {
            Heading(x,y,L("PREFERENCES","ПАРАМЕТРИ"),L("Settings","Налаштування"));
            Volume(x,y+129,L("Master Volume","Загальна гучність"),"master",SettingsManager.Master);
            Volume(x,y+181,L("Music Volume","Гучність музики"),"music",SettingsManager.Music);
            Volume(x,y+233,L("SFX Volume","Гучність ефектів"),"sfx",SettingsManager.Sfx);
            Label(x+40,y+293,350,40,L("Display mode","Режим екрана"),18,Ivory);
            if (Button(x+418,y+293,331,40,SettingsManager.Fullscreen ? L("Fullscreen","На весь екран") : L("Windowed","У вікні")))
                SettingsManager.Display(SettingsManager.Width,SettingsManager.Height,!SettingsManager.Fullscreen);
            Label(x+40,y+348,325,42,L("Resolution","Роздільна здатність"),18,Ivory);
            if (Button(x+418,y+348,45,42,"‹")) Resolution(-1);
            Label(x+470,y+348,224,42,SettingsManager.Width+" × "+SettingsManager.Height,18,Ivory,TextAnchor.MiddleCenter);
            if (Button(x+704,y+348,45,42,"›")) Resolution(1);
            Label(x+40,y+405,350,42,L("Language","Мова"),18,Ivory);
            if (Button(x+418,y+405,331,42,SettingsManager.Ukrainian ? "Українська" : "English")) SettingsManager.Language();
            Back(x,y);
        }

        void Volume(float x,float y,string label,string channel,float value)
        {
            Label(x+40,y,350,36,label,18,Ivory);
            float next = GUI.HorizontalSlider(new Rect(x+418,y+14,255,24),value,0,1,slider,thumb);
            if (!Mathf.Approximately(next,value)) SettingsManager.Volume(channel,next);
            Label(x+686,y,64,36,Mathf.RoundToInt(next*100)+"%",15,Muted,TextAnchor.MiddleRight);
        }

        static void Resolution(int delta)
        {
            var options = new List<Vector2Int>();
            foreach (var resolution in Screen.resolutions)
            {
                var size = new Vector2Int(resolution.width,resolution.height);
                if (size.x>=960 && size.y>=540 && !options.Contains(size)) options.Add(size);
            }
            if (options.Count<2)
                foreach (var size in new[] { new Vector2Int(960,540),new Vector2Int(1280,720),new Vector2Int(1600,900),new Vector2Int(1920,1080) })
                    if (!options.Contains(size)) options.Add(size);
            options.Sort((a,b) => a.x == b.x ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x));
            int i = options.IndexOf(new Vector2Int(SettingsManager.Width,SettingsManager.Height));
            i = (i<0 ? (delta>0 ? 0 : options.Count-1) : (i+delta+options.Count)%options.Count);
            SettingsManager.Display(options[i].x,options[i].y,SettingsManager.Fullscreen);
        }

        void Credits(float x,float y)
        {
            Heading(x,y,L("MAZE ESCAPE","MAZE ESCAPE"),L("Credits","Автори"));
            Label(x+40,y+145,680,44,L("Ivan Zlotkovskyi","Злотковський Іван"),31,Ivory,serif:true);
            Label(x+40,y+206,690,36,L("Software Engineering  /  IPZ-24007b","Інженерія програмного забезпечення  /  ІПЗ-24007б"),19,Muted);
            Label(x+40,y+246,690,36,L("National University of Life and Environmental Sciences of Ukraine","НУБіП України"),17,Muted);
            Label(x+40,y+292,680,34,"2026",16,Blue);
            Back(x,y);
        }

        void Pause(float x,float y)
        {
            Heading(x,y,Level(game.Index),L("Paused","Пауза"));
            if (Button(x+40,y+149,355,55,L("Resume","Продовжити"),true)) game.TogglePause();
            if (Button(x+40,y+219,355,50,L("Restart level","Почати заново"))) game.StartLevel(game.Index);
            if (Button(x+40,y+283,355,50,L("Settings","Налаштування"))) game.ScreenName = "settings";
            if (Button(x+40,y+347,355,50,L("Main Menu","Головне меню"))) game.Home();
        }

        void Result(float x,float y)
        {
            bool won = game.Phase == Phase.Won;
            string title = won ? (game.Final ? L("Game Completed","Гру завершено") : L("Level Completed","Рівень завершено")) : L("Game Over","Гру програно");
            Heading(x,y,Level(game.Index),title);
            if (won)
            {
                for (int i=0;i<3;i++)
                    Icon(i<game.Run.Stars ? game.Art.FullStar : game.Art.EmptyStar,x+43+i*61,y+135,53,i<game.Run.Stars ? Gold : Rail);
                Metric(x+40,y+219,L("TIME","ЧАС"),TimeText(game.Elapsed));
                Metric(x+278,y+219,L("LIVES LEFT","ЖИТТЯ"),game.Run.Health.Lives.ToString());
                Metric(x+516,y+219,L("BEST","РЕКОРД"),TimeText(SaveManager.Best(game.Index)));
                if (!game.Final && Button(x+40,y+354,340,51,L("Next level","Наступний рівень"),true)) { game.StartLevel(game.Index+1); return; }
                if (game.Final && Button(x+40,y+354,340,51,L("Main Menu","Головне меню"),true)) { game.Home(); return; }
            }
            else
            {
                Label(x+40,y+148,680,40,game.Run.Timer.Remaining<=0 ? L("Time ran out.","Час вичерпано.") : L("The last life was lost.","Усі життя втрачено."),22,Muted);
                if (Button(x+40,y+354,340,51,L("Main Menu","Головне меню"))) { game.Home(); return; }
            }
            if (Button(x+409,y+354,340,51,won ? L("Replay","Зіграти ще") : L("Try Again","Спробувати ще"),!won)) game.StartLevel(game.Index);
        }

        void Metric(float x,float y,string label,string value)
        {
            Fill(x,y,219,85,Art.Hex(0x122637));
            Label(x+15,y+7,180,24,label,12,Blue);
            Label(x+15,y+29,180,48,value,27,Ivory,serif:true);
        }

        void Back(float x,float y)
        {
            if (Button(x+40,y+529,176,42,L("Back","Назад"))) game.ScreenName = "home";
        }
        static string TimeText(float seconds)
        {
            int whole = Mathf.FloorToInt(seconds);
            return (whole/60).ToString("00")+":"+(whole%60).ToString("00");
        }

        bool Button(float x,float y,float w,float h,string label,bool primary=false,bool enabled=true)
        {
            var rect = new Rect(x,y,w,h);
            string id = label+"@"+x+":"+y;
            bool over = enabled && rect.Contains(Event.current.mousePosition);
            hover.TryGetValue(id,out float fade);
            if (Event.current.type == EventType.Repaint)
                hover[id] = fade = Mathf.MoveTowards(fade,over?1:0,Time.unscaledDeltaTime*7);
            Fill(x,y,w,h,Color.Lerp(primary ? Blue : Rail,Gold,fade));
            Color background = enabled ? (primary ? Art.Hex(0x19505c) : Art.Hex(0x132231)) : Art.Hex(0x131c28);
            Fill(x+1,y+1,w-2,h-2,Color.Lerp(background,Art.Hex(0x345465),fade));
            Label(x+3,y,w-6,h,label,17,enabled ? Ivory : Muted*.7f,TextAnchor.MiddleCenter);
            bool previous = GUI.enabled;
            GUI.enabled = enabled;
            bool clicked = GUI.Button(rect,GUIContent.none,GUIStyle.none);
            GUI.enabled = previous;
            if (clicked) game.Audio.Play("click");
            return clicked;
        }

        void Label(float x,float y,float w,float h,string value,int size,Color color,TextAnchor align=TextAnchor.MiddleLeft,bool serif=false)
        {
            type.font = serif ? titleFont : bodyFont;
            type.fontSize = size;
            type.normal.textColor = color;
            type.alignment = align;
            GUI.Label(new Rect(x,y,w,h),value,type);
        }

        static void Fill(float x,float y,float w,float h,Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color = previous;
        }

        static void Icon(Sprite icon,float x,float y,float size,Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(x,y,size,size),icon.texture,ScaleMode.ScaleToFit,true);
            GUI.color = previous;
        }

        static void Exit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
