#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
using UnityEngine;
#pragma warning disable CS0618 // Type or member is obsolete

namespace _01_Scripts.Helpers
{
    public class AutoRecorderBehaviour : MonoBehaviour
    {
        [Header("Recording Settings")]
        public bool enableAutoRecord = true;

        [Tooltip("Output folder inside project or absolute path")]
        public string outputFolder = "Temp";

        public int width = 1920;
        public int height = 1080;
        public int frameRate = 30;

        public MovieRecorderSettings.VideoRecorderOutputFormat format = MovieRecorderSettings.VideoRecorderOutputFormat.MP4;
        public VideoBitrateMode bitrate = VideoBitrateMode.High;

        private RecorderController _recorderController;
        private RecorderControllerSettings _controllerSettings;
        private MovieRecorderSettings _movieRecorderSettings;

        private void Awake()
        {
            if (!Application.isEditor) return;
            
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }
        }
        
        private void OnEnable()
        {
            if (!Application.isEditor) return;

            // subscribe once
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private void OnDisable()
        {
            if (!Application.isEditor) return;

            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        }

        private void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (!enableAutoRecord) return;

            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                StartRecording();
            }
            else if (state == PlayModeStateChange.ExitingPlayMode)
            {
                StopRecording();
            }
        }

        private void StartRecording()
        {
            _controllerSettings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
            _recorderController = new RecorderController(_controllerSettings);

            _movieRecorderSettings = ScriptableObject.CreateInstance<MovieRecorderSettings>();
            _movieRecorderSettings.name = "Auto Recorder";
            _movieRecorderSettings.Enabled = true;

            _movieRecorderSettings.OutputFormat = format;
            _movieRecorderSettings.VideoBitRateMode = bitrate;
            _movieRecorderSettings.ImageInputSettings = new GameViewInputSettings
            {
                OutputWidth = width,
                OutputHeight = height
            };
            
            // Disable audio capture so Editor sound still plays
            _movieRecorderSettings.CaptureAudio = false;

            string fileName = "AutoRecord_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            _movieRecorderSettings.OutputFile = $"{outputFolder}/{fileName}";

            _controllerSettings.AddRecorderSettings(_movieRecorderSettings);
            _controllerSettings.SetRecordModeToManual();
            _controllerSettings.FrameRate = frameRate;

            _recorderController.PrepareRecording();
            _recorderController.StartRecording();

            Debug.Log("[AutoRecorder] Recording started.");
        }

        private void StopRecording()
        {
            if (_recorderController == null || !_recorderController.IsRecording())
                return;

            _recorderController.StopRecording();

            bool save = EditorUtility.DisplayDialog(
                "Save Recording?",
                "Do you want to save the recording?",
                "Save",
                "Discard"
            );

            string filePath = _movieRecorderSettings.OutputFile + ".mp4";

            if (!save)
            {
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);

                Debug.Log("[AutoRecorder] Recording discarded.");
            }
            else
            {
                Debug.Log("[AutoRecorder] Recording saved at: " + filePath);
            }
        }
    }
}
#endif
