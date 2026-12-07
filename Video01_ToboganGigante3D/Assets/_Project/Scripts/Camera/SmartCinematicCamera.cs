using UnityEngine;

namespace Video01.CameraSystem
{
    /// <summary>
    /// Camara cinematica inteligente que:
    /// 1. NUNCA pierde de vista al personaje activo (lo sigue en LateUpdate cada frame).
    /// 2. Evita obstaculos automaticamente con SphereCast: si un arco, pilar o pared se interpone
    ///    entre la camara y el personaje, se acerca/eleva suavemente para mantener la vista 100% limpia.
    /// 3. Permite seguir un heroe, el centro de un grupo, orbitar o enfocar un punto fijo.
    /// </summary>
    public class SmartCinematicCamera : MonoBehaviour
    {
        public float positionSmoothTime = 0.45f;
        public float rotationSmoothSpeed = 6.5f;
        public float obstacleCheckRadius = 0.65f;
        public float obstacleBuffer = 0.85f;
        public LayerMask obstacleMask = ~0;

        private enum Mode { Hero, Group, Static }
        private Mode _mode = Mode.Static;

        private Transform _heroTarget;
        private Transform[] _groupTargets;
        private Vector3 _followOffset = new Vector3(0f, 6.5f, -14f);
        private float _lookHeight = 2.2f;

        private Vector3 _staticCamPos;
        private Vector3 _staticLookPos;

        private Vector3 _posVel;
        private Vector3 _smoothedLook;
        private bool _initialized;

        public void FollowHero(Transform hero, Vector3 offset, float lookHeight = 2.2f, bool snapImmediate = false)
        {
            _mode = Mode.Hero;
            _heroTarget = hero;
            _followOffset = offset;
            _lookHeight = lookHeight;
            if (snapImmediate && hero != null) SnapToCurrentDesired();
        }

        public void FollowGroup(Transform[] group, Vector3 offset, float lookHeight = 2.2f, bool snapImmediate = false)
        {
            _mode = Mode.Group;
            _groupTargets = group;
            _followOffset = offset;
            _lookHeight = lookHeight;
            if (snapImmediate) SnapToCurrentDesired();
        }

        public void SetStaticShot(Vector3 camPos, Vector3 lookPos, bool snapImmediate = false)
        {
            _mode = Mode.Static;
            _staticCamPos = camPos;
            _staticLookPos = lookPos;
            if (snapImmediate) SnapToCurrentDesired();
        }

        private void SnapToCurrentDesired()
        {
            ComputeDesired(out Vector3 desiredPos, out Vector3 desiredLook);
            transform.position = ResolveObstacles(desiredLook, desiredPos);
            _smoothedLook = desiredLook;
            transform.LookAt(_smoothedLook);
            _posVel = Vector3.zero;
            _initialized = true;
        }

        private void LateUpdate()
        {
            ComputeDesired(out Vector3 desiredPos, out Vector3 desiredLook);
            Vector3 safePos = ResolveObstacles(desiredLook, desiredPos);

            if (!_initialized)
            {
                transform.position = safePos;
                _smoothedLook = desiredLook;
                _initialized = true;
            }
            else
            {
                transform.position = Vector3.SmoothDamp(transform.position, safePos, ref _posVel, positionSmoothTime);
                _smoothedLook = Vector3.Lerp(_smoothedLook, desiredLook, Mathf.Clamp01(Time.deltaTime * rotationSmoothSpeed));
            }

            Vector3 dir = _smoothedLook - transform.position;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Mathf.Clamp01(Time.deltaTime * rotationSmoothSpeed));
            }
        }

        private void ComputeDesired(out Vector3 desiredPos, out Vector3 desiredLook)
        {
            if (_mode == Mode.Hero && _heroTarget != null)
            {
                desiredLook = _heroTarget.position + Vector3.up * _lookHeight;
                desiredPos = _heroTarget.position + _followOffset;
                return;
            }

            if (_mode == Mode.Group && _groupTargets != null && _groupTargets.Length > 0)
            {
                Vector3 sum = Vector3.zero;
                int count = 0;
                for (int i = 0; i < _groupTargets.Length; i++)
                {
                    if (_groupTargets[i] != null && _groupTargets[i].gameObject.activeInHierarchy)
                    {
                        sum += _groupTargets[i].position;
                        count++;
                    }
                }
                Vector3 center = count > 0 ? sum / count : Vector3.zero;
                desiredLook = center + Vector3.up * _lookHeight;
                desiredPos = center + _followOffset;
                return;
            }

            desiredPos = _staticCamPos;
            desiredLook = _staticLookPos;
        }

        private Vector3 ResolveObstacles(Vector3 lookOrigin, Vector3 desiredCamPos)
        {
            Vector3 toCam = desiredCamPos - lookOrigin;
            float dist = toCam.magnitude;
            if (dist < 0.5f) return desiredCamPos;

            Vector3 dir = toCam / dist;
            if (Physics.SphereCast(lookOrigin, obstacleCheckRadius, dir, out RaycastHit hit, dist, obstacleMask, QueryTriggerInteraction.Ignore))
            {
                float safeDist = Mathf.Max(2.8f, hit.distance - obstacleBuffer);
                Vector3 pulled = lookOrigin + dir * safeDist;
                // Elevar ligeramente si hay obstaculo para mantener encuadre limpio
                pulled.y = Mathf.Max(pulled.y, lookOrigin.y + 1.8f);
                return pulled;
            }

            return desiredCamPos;
        }
    }
}
