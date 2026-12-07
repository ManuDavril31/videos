using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Video01.Core
{
    /// <summary>
    /// Cartel 2D emergente estilo "Mr Zoo TV" que muestra el nombre del color en pantalla
    /// (AZUL, VERDE, ROJO, ROSA, AMARILLO) con borde grueso y animacion elastica al transformarse el animal.
    /// Usa RenderMode.ScreenSpaceCamera para capturarse siempre en Unity Recorder (CameraInputSettings).
    /// </summary>
    public class ColorPopupBannerUI : MonoBehaviour
    {
        private Canvas _canvas;
        private Text _label;
        private RectTransform _labelRect;
        private Coroutine _activeRoutine;

        private void Awake()
        {
            EnsureBuilt();
        }

        private void EnsureBuilt()
        {
            if (_canvas != null) return;

            GameObject canvasGo = new GameObject("_ColorPopupCanvas");
            canvasGo.transform.SetParent(transform, false);
            _canvas = canvasGo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceCamera;
            _canvas.worldCamera = Camera.main;
            _canvas.planeDistance = 2.0f;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            GameObject txtGo = new GameObject("ColorWordText");
            txtGo.transform.SetParent(canvasGo.transform, false);
            _labelRect = txtGo.AddComponent<RectTransform>();
            _labelRect.anchorMin = new Vector2(0.5f, 0.80f);
            _labelRect.anchorMax = new Vector2(0.5f, 0.80f);
            _labelRect.sizeDelta = new Vector2(1100f, 220f);
            _labelRect.anchoredPosition = Vector2.zero;

            _label = txtGo.AddComponent<Text>();
            _label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _label.fontSize = 148;
            _label.fontStyle = FontStyle.Bold;
            _label.alignment = TextAnchor.MiddleCenter;
            _label.text = "";

            Outline outline = txtGo.AddComponent<Outline>();
            outline.effectColor = new Color(0.08f, 0.08f, 0.12f, 0.95f);
            outline.effectDistance = new Vector2(7f, -7f);

            Shadow shadow = txtGo.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            shadow.effectDistance = new Vector2(10f, -10f);

            txtGo.SetActive(false);
        }

        public void ShowColorWord(string word, Color color, float holdSeconds = 2.2f)
        {
            EnsureBuilt();
            if (_canvas != null && _canvas.worldCamera == null) _canvas.worldCamera = Camera.main;
            if (_activeRoutine != null) StopCoroutine(_activeRoutine);
            _activeRoutine = StartCoroutine(PopBannerRoutine(word, color, holdSeconds));
        }

        private IEnumerator PopBannerRoutine(string word, Color color, float holdSec)
        {
            _label.text = word;
            _label.color = color;
            _label.gameObject.SetActive(true);

            // Pop elastico de entrada
            float t = 0f;
            while (t < 0.35f)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / 0.35f);
                float s = p < 0.7f ? Mathf.Lerp(0.05f, 1.22f, p / 0.7f) : Mathf.Lerp(1.22f, 1.0f, (p - 0.7f) / 0.3f);
                _labelRect.localScale = Vector3.one * s;
                yield return null;
            }
            _labelRect.localScale = Vector3.one;

            yield return new WaitForSeconds(holdSec);

            // Salida suave
            t = 0f;
            while (t < 0.25f)
            {
                t += Time.deltaTime;
                _labelRect.localScale = Vector3.one * Mathf.Lerp(1.0f, 0.01f, t / 0.25f);
                yield return null;
            }
            _label.gameObject.SetActive(false);
        }
    }
}
