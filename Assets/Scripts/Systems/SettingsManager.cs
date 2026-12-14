using UnityEngine;

namespace MazeEscape
{
    public static class SettingsManager
    {
        public static float Master => PlayerPrefs.GetFloat("master",.8f);
        public static float Music => PlayerPrefs.GetFloat("music",.65f);
        public static float Sfx => PlayerPrefs.GetFloat("sfx",.85f);
        public static bool Ukrainian => PlayerPrefs.GetInt("uk",0)==1;
        public static bool Fullscreen => PlayerPrefs.GetInt("fullscreen",1)==1;
        public static int Width => PlayerPrefs.GetInt("width",Screen.currentResolution.width);
        public static int Height => PlayerPrefs.GetInt("height",Screen.currentResolution.height);
        public static void Volume(string channel,float value)
        {
            PlayerPrefs.SetFloat(channel,value);
            AudioListener.volume = Master;
            PlayerPrefs.Save();
        }
        public static void Language()
        {
            PlayerPrefs.SetInt("uk",Ukrainian ? 0 : 1);
            PlayerPrefs.Save();
        }
        public static void Display(int width,int height,bool fullscreen)
        {
            PlayerPrefs.SetInt("width",width);
            PlayerPrefs.SetInt("height",height);
            PlayerPrefs.SetInt("fullscreen",fullscreen ? 1 : 0);
            PlayerPrefs.Save();
            Apply();
        }
        public static void Apply()
        {
            AudioListener.volume = Master;
            if (!Application.isEditor && Width>0 && Height>0) Screen.SetResolution(Width,Height,Fullscreen);
        }
    }

    public static class LocalizationManager
    {
        static readonly string[] Titles = { "Пробудження","Забуті зали","У темряву","Утрачений прохід","Остання втеча" };
        public static string L(string english,string ukrainian) => SettingsManager.Ukrainian ? ukrainian : english;
        public static string Level(int index) => SettingsManager.Ukrainian ? Titles[index] : LevelManager.Names[index];
    }
}