using System.Collections.Generic;
using UnityEngine;

namespace Video01.Characters
{
    public enum AnimalMood
    {
        Idle,
        Walk,
        Run,
        Jump,
        Talk,
        Dance,
        Slide
    }

    /// <summary>
    /// Animador natural y fluido para animales 3D:
    /// - Reproduce automaticamente los clips esqueleticos reales de modelos .glb (tanto Legacy Animation
    ///   importados por glTFast como Mecanim AnimatorController).
    /// - Mapea cada estado (Idle, Walk, Run, Jump, Talk, Dance, Slide) al clip correspondiente con CrossFade suave.
    /// - Si un modelo no tiene clips esqueleticos, usa animacion procedural organica de respaldo.
    /// </summary>
    public class CartoonAnimalAnimator : MonoBehaviour
    {
        public Transform visualRoot;
        public AnimalMood currentMood = AnimalMood.Idle;
        public float animSpeed = 1f;

        [Header("Clips Esqueleticos (.glb / Legacy Animation)")]
        public string clipIdle;
        public string clipWalk;
        public string clipRun;
        public string clipJump;
        public string clipTalk;
        public string clipDance;
        public string clipSlide;

        /// <summary>Se dispara en cada pisada natural al caminar/correr (para reproducir SFX de pasos).</summary>
        public System.Action OnFootstep;

        private Vector3 _baseLocalPos;
        private Quaternion _baseLocalRot;
        private Vector3 _baseLocalScale;
        private Animator _animator;
        private Animation _legacyAnim;
        private bool _hasSkeletalAnim;
        private string _activeLegacyClip;
        private float _phaseOffset;
        private bool _initialized;

        private Vector3 _curPosOff;
        private Vector3 _curEulerOff;
        private Vector3 _curScaleMult = Vector3.one;
        private float _lastStepSign = 1f;

        private void Awake()
        {
            InitializeIfNeeded();
        }

        private void Start()
        {
            // Arrancar la animacion esqueletica inicial (Idle) inmediatamente al iniciar Play Mode
            SetMood(currentMood);
        }

        public void InitializeIfNeeded()
        {
            if (_initialized) return;
            if (visualRoot == null && transform.childCount > 0)
            {
                visualRoot = transform.GetChild(0);
            }
            if (visualRoot != null)
            {
                _baseLocalPos = visualRoot.localPosition;
                _baseLocalRot = visualRoot.localRotation;
                _baseLocalScale = visualRoot.localScale;
            }

            _legacyAnim = GetComponentInChildren<Animation>(true);
            _animator = GetComponentInChildren<Animator>(true);

            if (_legacyAnim != null && _legacyAnim.GetClipCount() > 0)
            {
                _hasSkeletalAnim = true;
                _legacyAnim.playAutomatically = false;
                AutoPopulateMissingLegacyClipNames();
            }
            else if (_animator != null && _animator.runtimeAnimatorController != null)
            {
                _hasSkeletalAnim = true;
            }

            _phaseOffset = Random.Range(0f, 6.28f);
            _initialized = true;
        }

        public void SetMood(AnimalMood mood)
        {
            InitializeIfNeeded();
            currentMood = mood;

            // 1. Prioridad: Legacy Animation (formato por defecto de glTFast para archivos .glb)
            if (_legacyAnim != null && _legacyAnim.GetClipCount() > 0)
            {
                string clipName = ResolveLegacyClipForMood(mood);
                if (!string.IsNullOrEmpty(clipName) && _legacyAnim.GetClip(clipName) != null)
                {
                    AnimationState st = _legacyAnim[clipName];
                    if (st != null)
                    {
                        st.wrapMode = WrapMode.Loop;
                        st.speed = animSpeed;
                    }

                    if (_activeLegacyClip != clipName || !_legacyAnim.isPlaying)
                    {
                        _legacyAnim.CrossFade(clipName, 0.22f, PlayMode.StopAll);
                        _activeLegacyClip = clipName;
                    }
                    return;
                }
            }

            // 2. Mecanim AnimatorController (si el modelo fue importado como Generic/Humanoid)
            if (_animator != null && _animator.runtimeAnimatorController != null)
            {
                _animator.speed = animSpeed;
                int moodHash = Animator.StringToHash(mood.ToString());
                if (_animator.HasState(0, moodHash))
                {
                    _animator.CrossFadeInFixedTime(moodHash, 0.22f, 0);
                    return;
                }

                // Compatibilidad con controladores previos basados en parametro entero "AnimState"
                int state = 0;
                switch (mood)
                {
                    case AnimalMood.Idle:  state = 0; break;
                    case AnimalMood.Walk:  state = 1; break;
                    case AnimalMood.Run:   state = 1; break;
                    case AnimalMood.Jump:  state = 2; break;
                    case AnimalMood.Talk:  state = 5; break;
                    case AnimalMood.Dance: state = 5; break;
                    case AnimalMood.Slide: state = 2; break;
                }
                foreach (AnimatorControllerParameter p in _animator.parameters)
                {
                    if (p.name == "AnimState" && p.type == AnimatorControllerParameterType.Int)
                    {
                        _animator.SetInteger("AnimState", state);
                        break;
                    }
                }
            }
        }

        private void AutoPopulateMissingLegacyClipNames()
        {
            List<string> names = new List<string>();
            foreach (AnimationState st in _legacyAnim)
            {
                if (st != null && !string.IsNullOrEmpty(st.name)) names.Add(st.name);
            }
            if (names.Count == 0) return;

            if (string.IsNullOrEmpty(clipIdle))  clipIdle  = FindBestClip(names, new[] { "idle", "stand_00", "stand", "breath" }, names[0]);
            if (string.IsNullOrEmpty(clipWalk))  clipWalk  = FindBestClip(names, new[] { "walkslow", "walk", "trot", "run" }, clipIdle);
            if (string.IsNullOrEmpty(clipRun))   clipRun   = FindBestClip(names, new[] { "runing", "loco_run", "run", "sprint", "walk" }, clipWalk);
            if (string.IsNullOrEmpty(clipJump))  clipJump  = FindBestClip(names, new[] { "jump", "attackjump", "run", "walk" }, clipRun);
            if (string.IsNullOrEmpty(clipTalk))  clipTalk  = FindBestClip(names, new[] { "roar", "stomp", "yawn", "growl", "attack", "stand_01" }, clipIdle);
            if (string.IsNullOrEmpty(clipDance)) clipDance = FindBestClip(names, new[] { "stomp", "roar", "jump", "attack", "run" }, clipTalk);
            if (string.IsNullOrEmpty(clipSlide)) clipSlide = FindBestClip(names, new[] { "jump", "stand_01", "idle", "run" }, clipIdle);
        }

        private string ResolveLegacyClipForMood(AnimalMood mood)
        {
            switch (mood)
            {
                case AnimalMood.Idle:  return clipIdle;
                case AnimalMood.Walk:  return clipWalk;
                case AnimalMood.Run:   return clipRun;
                case AnimalMood.Jump:  return clipJump;
                case AnimalMood.Talk:  return clipTalk;
                case AnimalMood.Dance: return clipDance;
                case AnimalMood.Slide: return clipSlide;
                default:               return clipIdle;
            }
        }

        private static string FindBestClip(List<string> names, string[] keywords, string fallback)
        {
            foreach (string kw in keywords)
            {
                for (int i = 0; i < names.Count; i++)
                {
                    string low = names[i].ToLowerInvariant();
                    if (low.Contains("death") || low.Contains("die") || low.Contains("back")) continue;
                    if (low.Contains(kw)) return names[i];
                }
            }
            return fallback;
        }

        private void LateUpdate()
        {
            if (!_initialized || visualRoot == null) return;

            // Si el animal ya esta reproduciendo animaciones esqueleticas reales (.glb),
            // NO sobreescribimos con rebotes artificiales para que sus patas y cuerpo se muevan natural.
            if (_hasSkeletalAnim)
            {
                // Garantizar bucle continuo si un clip Mecanim fue importado sin loopTime
                if (_legacyAnim == null && _animator != null && _animator.runtimeAnimatorController != null)
                {
                    AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);
                    if (!info.loop && info.normalizedTime >= 0.98f && !_animator.IsInTransition(0))
                    {
                        _animator.Play(info.fullPathHash, 0, 0f);
                    }
                }

                float tReal = Time.time * animSpeed + _phaseOffset;
                if (currentMood == AnimalMood.Walk || currentMood == AnimalMood.Run)
                {
                    float freq = currentMood == AnimalMood.Run ? 9.0f : 6.0f;
                    float s = Mathf.Sign(Mathf.Sin(tReal * freq));
                    if (s != _lastStepSign)
                    {
                        _lastStepSign = s;
                        OnFootstep?.Invoke();
                    }
                }
                return;
            }

            float t = Time.time * animSpeed + _phaseOffset;
            Vector3 targetPos = Vector3.zero;
            Vector3 targetEuler = Vector3.zero;
            Vector3 targetScale = Vector3.one;

            switch (currentMood)
            {
                case AnimalMood.Idle:
                    float breath = Mathf.Sin(t * 2.0f);
                    targetScale = new Vector3(1f - breath * 0.018f, 1f + breath * 0.024f, 1f - breath * 0.018f);
                    targetEuler = new Vector3(
                        Mathf.Sin(t * 1.1f) * 1.6f,
                        Mathf.Sin(t * 0.65f) * 4.5f,
                        Mathf.Cos(t * 0.9f) * 1.2f
                    );
                    targetPos.y = Mathf.Max(0f, breath) * 0.025f;
                    break;

                case AnimalMood.Walk:
                    float stepWave = Mathf.Sin(t * 6.2f);
                    float stepLift = Mathf.Abs(stepWave);
                    targetPos.y = stepLift * 0.14f;
                    targetEuler = new Vector3(
                        3.5f + Mathf.Sin(t * 12.4f) * 1.8f,
                        stepWave * 2.5f,
                        stepWave * 3.8f
                    );
                    targetScale = new Vector3(1f - stepLift * 0.022f, 1f + stepLift * 0.032f, 1f - stepLift * 0.022f);

                    if (Mathf.Sign(stepWave) != _lastStepSign)
                    {
                        _lastStepSign = Mathf.Sign(stepWave);
                        OnFootstep?.Invoke();
                    }
                    break;

                case AnimalMood.Run:
                    float runWave = Mathf.Sin(t * 9.5f);
                    float runLift = Mathf.Abs(runWave);
                    targetPos.y = runLift * 0.22f;
                    targetEuler = new Vector3(
                        6.5f + Mathf.Sin(t * 19.0f) * 2.5f,
                        runWave * 3.5f,
                        runWave * 5.2f
                    );
                    targetScale = new Vector3(1f - runLift * 0.035f, 1f + runLift * 0.05f, 1f - runLift * 0.035f);

                    if (Mathf.Sign(runWave) != _lastStepSign)
                    {
                        _lastStepSign = Mathf.Sign(runWave);
                        OnFootstep?.Invoke();
                    }
                    break;

                case AnimalMood.Jump:
                    targetScale = new Vector3(0.94f, 1.09f, 0.94f);
                    targetEuler = new Vector3(-6.5f, 0f, Mathf.Sin(t * 4f) * 2.5f);
                    break;

                case AnimalMood.Talk:
                    float nod = Mathf.Sin(t * 7.5f);
                    targetPos.y = Mathf.Abs(nod) * 0.08f;
                    targetEuler = new Vector3(
                        nod * 6.5f,
                        Mathf.Sin(t * 2.4f) * 7.0f,
                        Mathf.Cos(t * 3.8f) * 3.2f
                    );
                    targetScale = new Vector3(1f - Mathf.Abs(nod) * 0.025f, 1f + Mathf.Abs(nod) * 0.045f, 1f - Mathf.Abs(nod) * 0.025f);
                    break;

                case AnimalMood.Dance:
                    float beat = t * 6.8f;
                    float hop = Mathf.Abs(Mathf.Sin(beat));
                    targetPos.y = hop * 0.34f;
                    targetEuler = new Vector3(
                        Mathf.Sin(beat * 2f) * 4.5f,
                        Mathf.Sin(beat * 0.5f) * 12.0f,
                        Mathf.Sin(beat) * 6.5f
                    );
                    targetScale = new Vector3(1f - hop * 0.04f, 1f + hop * 0.07f, 1f - hop * 0.04f);
                    break;

                case AnimalMood.Slide:
                    targetEuler = new Vector3(-9f, Mathf.Sin(t * 3.5f) * 5f, Mathf.Sin(t * 5f) * 4f);
                    targetScale = new Vector3(1.03f, 0.97f, 1.03f);
                    break;
            }

            float blend = Mathf.Clamp01(Time.deltaTime * 10f);
            _curPosOff = Vector3.Lerp(_curPosOff, targetPos, blend);
            _curEulerOff = Vector3.Lerp(_curEulerOff, targetEuler, blend);
            _curScaleMult = Vector3.Lerp(_curScaleMult, targetScale, blend);

            visualRoot.localPosition = _baseLocalPos + _curPosOff;
            visualRoot.localRotation = _baseLocalRot * Quaternion.Euler(_curEulerOff);
            visualRoot.localScale = Vector3.Scale(_baseLocalScale, _curScaleMult);
        }
    }
}
