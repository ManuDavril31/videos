#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
using UnityEditor.SceneManagement;
using UnityEngine;
using Video01.Core;

namespace Video01.EditorTools
{
    /// <summary>
    /// Graba automaticamente la escena "Short_DineroVsConocimiento.unity" a MP4 vertical
    /// 1080x1920 (9:16) a 30 FPS con audio usando Unity Recorder (com.unity.recorder).
    /// </summary>
    [InitializeOnLoad]
    public static class MoneyVsKnowledgeRecorder
    {
        private const string PendingKey = "MVK_PendingAutoRecord";
        private static RecorderController _recorderController;
        private static MoneyVsKnowledgeDirector _activeDirector;

        static MoneyVsKnowledgeRecorder()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        [MenuItem("Video 01/Short Dinero vs Conocimiento/2. Grabar Video MP4 (1080x1920)")]
        public static void StartAutoRecordMp4()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MVK Recorder] Deten Play Mode antes de iniciar la grabacion automatica.");
                return;
            }

            if (!File.Exists(MoneyVsKnowledgeSceneBuilder.ScenePath))
            {
                MoneyVsKnowledgeSceneBuilder.BuildScene();
            }
            else
            {
                EditorSceneManager.OpenScene(MoneyVsKnowledgeSceneBuilder.ScenePath, OpenSceneMode.Single);
            }

            SessionState.SetBool(PendingKey, true);
            EditorApplication.isPlaying = true;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(PendingKey, false))
            {
                SessionState.SetBool(PendingKey, false);
                BeginRecording();
            }
            else if (state == PlayModeStateChange.ExitingPlayMode)
            {
                StopRecording();
            }
        }

        private static void BeginRecording()
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outDir = Path.Combine(projectRoot, "Recordings");
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

            string outputFileNoExt = Path.Combine(outDir, "Short_DineroVsConocimiento");

            RecorderControllerSettings controllerSettings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
            controllerSettings.SetRecordModeToManual();
            controllerSettings.FrameRate = 30.0f;
            controllerSettings.FrameRatePlayback = FrameRatePlayback.Constant;
            controllerSettings.CapFrameRate = true;

            MovieRecorderSettings movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
            movie.name = "Short 9:16 MP4";
            movie.Enabled = true;
            movie.OutputFile = outputFileNoExt;
            movie.CaptureAudio = true;
            movie.EncoderSettings = new CoreEncoderSettings
            {
                Codec = CoreEncoderSettings.OutputCodec.MP4,
                EncodingQuality = CoreEncoderSettings.VideoEncodingQuality.High
            };
            movie.ImageInputSettings = new CameraInputSettings
            {
                Source = ImageSource.MainCamera,
                OutputWidth = 1080,
                OutputHeight = 1920
            };

            controllerSettings.AddRecorderSettings(movie);
            RecorderOptions.VerboseMode = false;

            _recorderController = new RecorderController(controllerSettings);
            _recorderController.PrepareRecording();
            _recorderController.StartRecording();

            _activeDirector = Object.FindAnyObjectByType<MoneyVsKnowledgeDirector>();
            if (_activeDirector != null)
            {
                _activeDirector.OnShortFinished += OnShortFinished;
            }

            Debug.Log($"[MVK Recorder] Grabando MP4 vertical 1080x1920 en: {outputFileNoExt}.mp4");
        }

        private static void OnShortFinished()
        {
            StopRecording();
            EditorApplication.isPlaying = false;
            Debug.Log("[MVK Recorder] ¡Listo! Video guardado en Recordings/Short_DineroVsConocimiento.mp4");
        }

        private static void StopRecording()
        {
            if (_activeDirector != null)
            {
                _activeDirector.OnShortFinished -= OnShortFinished;
                _activeDirector = null;
            }

            if (_recorderController != null)
            {
                if (_recorderController.IsRecording())
                {
                    _recorderController.StopRecording();
                }
                _recorderController = null;
            }
        }
    }
}
#endif
