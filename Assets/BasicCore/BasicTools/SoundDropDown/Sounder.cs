using UnityEngine;

namespace BasicCore.BasicTools.SoundDropDown
{
    public class Sounder : MonoBehaviour
    {
        [System.Serializable]
        public class SoundData
        {
            public string name;
            public AudioClip clip;
        }

        [SerializeField] private AudioSource source;
        
        // The list that will be drawn by our custom drawer
        public SoundData[] soundList;

        public static Sounder sound;

        private void Awake()
        {
            sound = this;
        }

        // Helper to play sound inside Editor or Runtime
        public void Play(AudioClip clip)
        {
            if (source == null) source = GetComponent<AudioSource>();
            
            if (source != null && clip != null)
            {
                source.PlayOneShot(clip);
            }
        }

        // Runtime method to play by name
        public void Play(string soundName)
        {
            if (soundList == null) return;
            foreach (var item in soundList)
            {
                if (item.name == soundName)
                {
                    Play(item.clip);
                    return;
                }
            }
        }
        
        // Runtime method to play by index
        public void Play(int index)
        {
            if(soundList != null && index >= 0 && index < soundList.Length)
            {
                Play(soundList[index].clip);
            }
        }
    }
}