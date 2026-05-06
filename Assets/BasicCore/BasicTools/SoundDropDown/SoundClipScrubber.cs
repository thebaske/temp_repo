using _01_Scripts.GameDataSystemScripts;
using UnityEngine;

namespace BasicCore.BasicTools.SoundDropDown
{
    /// <summary>
    /// Scrubs an audio clip in segments driven by an external 0..1 position input.
    /// Each new input value defines a target; the playhead lerps from its current
    /// position to that target at a speed and pitch sized by |delta|. Reaching
    /// the target fades volume and pins the playhead until the next input.
    /// Reverse motion plays the segment with negative pitch.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class SoundClipScrubber : MonoBehaviour
    {
        [SerializeField] private AudioClip clip;
        [Range(0f, 1f)] [SerializeField] private float clipScrub;
        [SerializeField] BoolValue SoundOn;
        [Header("Segment speed/pitch")]
        [Tooltip("Position units per second when |delta| is tiny.")]
        [SerializeField] private float minSpeed = 0.5f;
        [Tooltip("Position units per second when |delta| >= maxDelta.")]
        [SerializeField] private float maxSpeed = 5f;
        [SerializeField] private float minPitch = 1f;
        [SerializeField] private float maxPitch = 2f;
        [Tooltip("|delta| magnitude that maps to max speed and max pitch.")]
        [SerializeField] private float maxDelta = 0.6f;

        [Header("Volume")]
        [SerializeField] private float maxVolume = 0.75f;
        [SerializeField] private float volumeFadeSpeed = 12f;

        private AudioSource aSource;
        private float currentPos;
        private float targetPos;
        private float segmentSpeed;
        private float segmentPitch;

        void Start()
        {
            aSource = GetComponent<AudioSource>();
           
            aSource.clip = clip;
            aSource.playOnAwake = false;
            aSource.loop = true;
            aSource.volume = 0f;
            if (!aSource.isPlaying) aSource.Play();
        }

        public void SetClipScrub(float value)
        {
            if(!SoundOn.Value) return;
            value = Mathf.Clamp01(value);
            if (Mathf.Approximately(value, targetPos)) return;

            float delta = Mathf.Abs(value - currentPos);
            float t = (maxDelta > 0f) ? Mathf.Clamp01(delta / maxDelta) : 1f;
            segmentSpeed = Mathf.Lerp(minSpeed, maxSpeed, t);
            segmentPitch = Mathf.Lerp(minPitch, maxPitch, t);
            targetPos = value;
            clipScrub = value;
        }

        void Update()
        {

            if (aSource.clip == null || !SoundOn.Value) return;

            bool moving = !Mathf.Approximately(currentPos, targetPos);

            if (moving)
            {
                float prevPos = currentPos;
                currentPos = Mathf.MoveTowards(currentPos, targetPos, segmentSpeed * Time.deltaTime);

                float clipLen = aSource.clip.length;
                float maxTime = Mathf.Max(0f, clipLen - 0.01f);
                aSource.time = Mathf.Clamp(currentPos * maxTime, 0f, maxTime);

                float direction = (currentPos >= prevPos) ? 1f : -1f;
                aSource.pitch = direction * segmentPitch;
            }
            else
            {
                aSource.pitch = minPitch;
            }

            float targetVolume = moving ? maxVolume : 0f;
            aSource.volume = Mathf.MoveTowards(aSource.volume, targetVolume, volumeFadeSpeed * Time.deltaTime);
        }
    }
}
