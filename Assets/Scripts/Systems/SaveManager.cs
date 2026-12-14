using UnityEngine;

namespace MazeEscape
{
    public static class SaveManager
    {
        public static int Unlocked => Mathf.Clamp(PlayerPrefs.GetInt("unlocked",0),0,LevelManager.Names.Length-1);
        public static int Stars(int level) => PlayerPrefs.GetInt("stars."+level);
        public static float Best(int level) => PlayerPrefs.GetFloat("time."+level);
        public static void Record(int level,int stars,float seconds)
        {
            float best = Best(level);
            if (best <= 0 || seconds < best) PlayerPrefs.SetFloat("time."+level,Mathf.Max(.01f,seconds));
            PlayerPrefs.SetInt("stars."+level,Mathf.Max(Stars(level),stars));
            PlayerPrefs.SetInt("unlocked",Mathf.Max(Unlocked,Mathf.Min(level+1,LevelManager.Names.Length-1)));
            PlayerPrefs.Save();
        }
    }
}