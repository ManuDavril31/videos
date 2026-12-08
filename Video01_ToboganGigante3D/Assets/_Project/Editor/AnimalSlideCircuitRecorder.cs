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
    /// Grabador automatico 16:9 Full HD (1920x1080, 30 FPS constantes, MP4 H.264 EN SILENCIO)
    /// siguiendo la regla estricta de PROCEDIMIENTO_CREACION_VIDEOS.md (exportar limpio y montar
    /// musica + SFX cartoon reales en el editor de video).
    /// </summary>
    [InitializeOnLoad]
    public static class AnimalSlideCircuitRecorder
    {
        private const string PendingKey = "SlideCircuitV1_PendingRecord";
        private const string OutputNameKey = "SlideCircuitV1_OutputName";

        private static RecorderController _recorder;
        private static AnimalSlideCircuitDirector _director;

        static AnimalSlideCircuitRecorder()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        [MenuItem("Video 01/Circuito 5 Toboganes (Ref v1.mp4)/2. Grabar MP4 Silencioso (1920x1080 30FPS)")]
        public static void RecordSlideCircuitMp4()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[SlideCircuit Recorder] Deten Play Mode antes de iniciar la grabacion.");
                return;
            }

            if (!File.Exists(AnimalSlideCircuitSceneBuilder.ScenePath))
            {
                AnimalSlideCircuitSceneBuilder.BuildScene();
            }
            else
            {
                EditorSceneManager.OpenScene(AnimalSlideCircuitSceneBuilder.ScenePath, OpenSceneMode.Single);
            }

            SessionState.SetString(OutputNameKey, "Circuito_5_Toboganes_v1_1080p_30fps");
            SessionState.SetBool(PendingKey, true);
            EditorApplication.isPlaying = true;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(PendingKey, false))
            {
                SessionState.SetBool(PendingKey, false);
                string outName = SessionState.GetString(OutputNameKey, "Circuito_5_Toboganes_v1_1080p_30fps");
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
            movie.name = "Circuito 5 Toboganes 16:9 1080p MP4 (Silencio)";
            movie.Enabled = true;
            movie.OutputFile = outputFileNoExt;
            movie.CaptureAudio = false; // Regla estricta: exportar limpio en silencio para postproduccion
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

            _director = Object.FindAnyObjectByType<AnimalSlideCircuitDirector>();
            if (_director != null)
            {
                _director.OnMovieFinished += OnAutoFinished;
            }

            Debug.Log($"[SlideCircuit Recorder] Grabando MP4 16:9 (1920x1080, 30 FPS constantes, silencio) en: {outputFileNoExt}.mp4");
        }

        private static void OnAutoFinished()
        {
            StopRecording();
            EditorApplication.isPlaying = false;
            Debug.Log("[SlideCircuit Recorder] Video terminado y guardado en Recordings/!");
        }

        private static void StopRecording()
        {
            if (_director != null)
            {
                _director.OnMovieFinished -= OnAutoFinished;
                _director = null;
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
