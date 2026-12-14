using System.Collections.Generic;
using UnityEngine;

namespace MazeEscape
{
    public sealed class AudioManager
    {
        readonly AudioSource ambient, sfx;
        readonly Dictionary<string,AudioClip> clips = new Dictionary<string,AudioClip>();

        public AudioManager(GameObject host)
        {
            ambient = host.AddComponent<AudioSource>();
            sfx = host.AddComponent<AudioSource>();
            ambient.loop = true;
            ambient.clip = Synthesize("Undercurrent",8,(t,n) =>
               .13f*Mathf.Sin(2*Mathf.PI*42*t)+.055f*Mathf.Sin(2*Mathf.PI*55*t)*Mathf.Sin(Mathf.PI*t/2)
               +.015f*n*Mathf.Pow(Mathf.Sin(Mathf.PI*t/8),2));
            ambient.Play();
            Tone("click",.12f,430,220,.06f);
            Tone("step",.13f,108,52,.68f);
            Tone("key",.65f,670,1210,.015f);
            Tone("door",.44f,153,70,.46f);
            Tone("trap",.23f,215,92,.32f);
            Tone("hit",.36f,167,59,.4f);
            Tone("win",.95f,392,784,.015f);
            Tone("lose",.85f,191,66,.09f);
        }

        public void Refresh() => ambient.volume = SettingsManager.Music;
        public void Play(string id) => sfx.PlayOneShot(clips[id],SettingsManager.Sfx);
        void Tone(string id,float duration,float start,float finish,float noise)
            => clips[id] = Synthesize(id,duration,(t,n) =>
            {
                float fraction = t/duration;
                float phase = 2*Mathf.PI*(start*t+(finish-start)*t*fraction/2);
                float envelope = Mathf.Min(1,t*120)*Mathf.Pow(1-fraction,2);
                return .37f*envelope*((1-noise)*(.8f*Mathf.Sin(phase)+.2f*Mathf.Sin(phase*1.5f))+noise*n);
            });
        static AudioClip Synthesize(string name,float duration,System.Func<float,float,float> sample)
        {
            const int rate = 22050;
            var data = new float[(int)(duration*rate)];
            var random = new System.Random(488);
            for (int i=0; i<data.Length; i++) data[i] = sample(i/(float)rate,(float)random.NextDouble()*2-1);
            var clip = AudioClip.Create(name,data.Length,1,rate,false);
            clip.SetData(data,0);
            return clip;
        }
    }
}