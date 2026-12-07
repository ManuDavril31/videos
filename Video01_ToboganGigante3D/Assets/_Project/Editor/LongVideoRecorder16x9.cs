#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Video01.Core;

namespace Video01.EditorTools
{
    /// <summary>
    /// Grabador automatico 16:9 Full HD (1920x1080, 30 FPS constantes, MP4) para videos largos de YouTube.
    /// </summary>
    [InitializeOnLoad]
    public static class LongVideoRecorder16x9
    {
        private const string PendingKey = "LongVideo16x9_PendingRecord";
        private const string OutputNameKey = "LongVideo16x9_OutputName";

        private static RecorderController _recorder;
        private static ColorRescueZooDirector _zooDir;

        static LongVideoRecorder16x9()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        [MenuItem("Video 01/Pelicula Larga: Rescate de Colores (Estilo Mr Zoo TV)/2. Grabar Pelicula MP4 (1920x1080)")]
        public static void RecordColorRescueZooMp4()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[Long Recorder] Deten Play Mode antes de iniciar la grabacion.");
                return;
            }

            if (!File.Exists(ColorRescueZooSceneBuilder.ScenePath))
            {
                ColorRescueZooSceneBuilder.BuildScene();
            }
            else
            {
                EditorSceneManager.OpenScene(ColorRescueZooSceneBuilder.ScenePath, OpenSceneMode.Single);
            }

            StartRecordingPlayMode("Pelicula_RescateColores_MrZoo_1080p");
        }

        [MenuItem("Video 01/Videos Largos (16:9)/Grabar Escena Actual MP4 (1920x1080)")]
        public static void RecordActiveSceneMp4()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[Long Recorder] Deten Play Mode antes de iniciar la grabacion.");
                return;
            }

            string sceneName = SceneManager.GetActiveScene().name;
            if (string.IsNullOrEmpty(sceneName)) sceneName = "VideoLargo_Escena";
            StartRecordingPlayMode($"{sceneName}_1080p");
        }

        private static void StartRecordingPlayMode(string fileNameNoExt)
        {
            SessionState.SetString(OutputNameKey, fileNameNoExt);
            SessionState.SetBool(PendingKey, true);
            EditorApplication.isPlaying = true;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(PendingKey, false))
            {
                SessionState.SetBool(PendingKey, false);
                string outName = SessionState.GetString(OutputNameKey, "VideoLargo_1080p");
                BeginRecording(outName);
            }
            else if (state == PlayModeStateChange.ExitingPlayMode)
            {
                StopRecording();
            }
        }

        private static void BeginRecording(string fileNameNoExt)
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outDir = Path.Combine(projectRoot, "Recordings");
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

            string outputFileNoExt = Path.Combine(outDir, fileNameNoExt);

            RecorderControllerSettings settings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
            settings.SetRecordModeToManual();
            settings.FrameRate = 30.0f;
            settings.FrameRatePlayback = FrameRatePlayback.Constant;
            settings.CapFrameRate = true;

            MovieRecorderSettings movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
            movie.name = "Long Video 16:9 1080p MP4";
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
                OutputWidth = 1920,
                OutputHeight = 1080
            };

            settings.AddRecorderSettings(movie);
            RecorderOptions.VerboseMode = false;

            _recorder = new RecorderController(settings);
            _recorder.PrepareRecording();
            _recorder.StartRecording();

            _zooDir = Object.FindAnyObjectByType<ColorRescueZooDirector>();
            if (_zooDir != null)
            {
                _zooDir.OnMovieFinished += OnAutoFinished;
            }

            Debug.Log($"[Long Recorder] Grabando MP4 16:9 Full HD (1920x1080) en: {outputFileNoExt}.mp4");
        }

        private static void OnAutoFinished()
        {
            StopRecording();
            EditorApplication.isPlaying = false;
            Debug.Log("[Long Recorder] ¡Video largo terminado y guardado en la carpeta Recordings/!");
        }

        private static void StopRecording()
        {
            if (_zooDir != null)
            {
                _zooDir.OnMovieFinished -= OnAutoFinished;
                _zooDir = null;
            }

            if (_recorder != null)
            {
                if (_recorder.IsRecording())
                {
                    _recorder.StopRecording();
                }
                _recorder = null;
            }
        }
    }
}
#endif
