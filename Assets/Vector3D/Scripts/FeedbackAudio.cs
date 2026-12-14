using UnityEngine;
namespace Vector3D
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class FeedbackAudio : MonoBehaviour
    {
        AudioSource source; bool muted;
        public AudioClip[] lessons; public AudioClip success,error;
        public bool Muted {get=>muted;set{muted=value;if(source){source.mute=value;if(value)source.Stop();}}}
        void Awake(){source=GetComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;source.volume=.75f;}
        public void Narrate(int index){if(Muted||!source||lessons==null||index<0||index>=lessons.Length||!lessons[index])return;source.Stop();source.clip=lessons[index];source.Play();}
        public void Play(int type){if(Muted||!source)return;var clip=type==1?success:error;if(clip){source.Stop();source.PlayOneShot(clip);}}
    }
}
