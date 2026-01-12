using UnityEngine;

namespace BasicCore.BasicTools.SoundDropDown
{
    /// <summary>
    /// constantly play sound in loop and only volume up by lerping
    /// when it is dragging and volume down lerp when stopping based on speed
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class SoundLooperBase : MonoBehaviour
    {
        [SerializeField] private AudioClip toLoop;
        [Range(0f, 1f)] [SerializeField] private float clipScrub;
        private float lastClipScrub = -1f;
        private float lastUpdateTime = 0f; // Time when the last update occurred
        private AudioSource aSource;
        [SerializeField] private float volumeIncreaseSpeed = 1f; // Speed at which volume increases
        [SerializeField] private float maxVolume = 0.75f;
        [SerializeField] private float pitchRangeMin = 0.75f; // Minimum pitch value
        [SerializeField] private float pitchRangeMax = 1.25f; // Maximum pitch value
        [SerializeField] private bool autoplay;
        [SerializeField] private float speedModifier = 1f;
        void Start()
        {
            aSource = GetComponent<AudioSource>();
            aSource.clip = toLoop;
            aSource.playOnAwake = false;
            aSource.loop = true; // Ensure the clip loops
            aSource.volume = 0f; // Start with the volume off or low
        }

        public void AddClipScrub(float value)
        {
            clipScrub = value;
            if (clipScrub>=1f)
            {
                clipScrub = 0;
            }
        }

        public void SetAutoplay(bool value)
        {
            autoplay = value;
        }
        /// <summary>
        /// 1 = default
        /// > 1 faster
        /// lower than 1 slower;
        /// </summary>
        /// <param name="value"></param>
        public void ModifySpeed(float value)
        {
            speedModifier = value;
        }
        void LateUpdate()
        {
            if (autoplay)
            {
                clipScrub += Time.deltaTime * speedModifier;
                if (clipScrub>=1f)
                {
                    clipScrub = 0;
                }
            }
            // Calculate the time elapsed since the last update
            float timeDelta = Time.time - lastUpdateTime;

            // Calculate the speed of movement (delta per time unit)
            float speed = 0f;
            if (timeDelta > 0f)
            {
                speed = Mathf.Abs(clipScrub - lastClipScrub) / timeDelta;
            }

            // Use the speed to adjust the pitch, mapping the speed range to your desired pitch range
            float normalizedSpeed = Mathf.InverseLerp(0f, 1f, speed); // Assuming speed is normalized; adjust range as needed
            aSource.pitch = Mathf.Lerp(pitchRangeMin, pitchRangeMax, Time.deltaTime * 1.3f);

            // Adjust volume based on whether there's movement
            float targetVolume = speed > 0 ? maxVolume : 0f;
            aSource.volume = Mathf.MoveTowards(aSource.volume, targetVolume, volumeIncreaseSpeed * Time.deltaTime);

            if (speed > 0 || timeDelta == 0f) // Update the last values if there's any movement or if it's the first frame
            {
                lastClipScrub = clipScrub;
                lastUpdateTime = Time.time;
            }
        }
    }

}