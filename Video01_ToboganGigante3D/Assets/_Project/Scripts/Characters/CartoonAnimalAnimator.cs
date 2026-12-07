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
    /// - Transiciones suaves (Lerp) entre estados para evitar saltos bruscos.
    /// - Movimientos naturales y proporcionales (respiracion sutil, trote organico sin tambaleo exagerado,
    ///   inclinacion realista al saltar y baile alegre).
    /// - Sincroniza automaticamente AnimState del Animator real (ej. Gorila) y dispara evento de paso
    ///   para reproducir sonidos de pisadas al caminar.
    /// </summary>
    public class CartoonAnimalAnimator : MonoBehaviour
    {
        public Transform visualRoot;
        public AnimalMood currentMood = AnimalMood.Idle;
        public float animSpeed = 1f;

        /// <summary>Se dispara en cada pisada natural al caminar/correr (para reproducir SFX de pasos).</summary>
        public System.Action OnFootstep;

        private Vector3 _baseLocalPos;
        private Quaternion _baseLocalRot;
        private Vector3 _baseLocalScale;
        private Animator _animator;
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
            _animator = GetComponentInChildren<Animator>();
            _phaseOffset = Random.Range(0f, 6.28f);
            _initialized = true;
        }

        public void SetMood(AnimalMood mood)
        {
            InitializeIfNeeded();
            currentMood = mood;

            if (_animator != null && _animator.runtimeAnimatorController != null)
            {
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
                _animator.SetInteger("AnimState", state);
            }
        }

        private void LateUpdate()
        {
            if (!_initialized || visualRoot == null) return;

            float t = Time.time * animSpeed + _phaseOffset;
            Vector3 targetPos = Vector3.zero;
            Vector3 targetEuler = Vector3.zero;
            Vector3 targetScale = Vector3.one;

            switch (currentMood)
            {
                case AnimalMood.Idle:
                    // Respiracion suave y mirada natural (sin balanceo artificial)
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
                    // Trote suave y natural: leve inclinacion frontal, rebote organico y pisadas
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
                    // Gestos expresivos y naturales al saludar o hablar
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
                    // Baile alegre y ritmico pero natural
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

            // Suavizado continuo para transiciones organicas entre estados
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
