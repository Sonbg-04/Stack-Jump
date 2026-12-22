using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sonn.StackJump
{
    public class CamShake : MonoBehaviour
    {
        public static CamShake Ins;

        // Transform of the camera to shake. Grabs the gameObject's transform
        // if null.
        public Transform camTransform;

        // How long the object should shake for.
        public float shakeDuration = 0f;

        // Amplitude of the shake. A larger value shakes the camera harder.
        public float shakeAmount = 0.7f,
                     decreaseFactor = 1.0f;

        private bool m_canShake;
        private float m_defaultShakeDuration;
        private Vector3 originalPos;

        public void Awake()
        {
            Ins = this;
            m_defaultShakeDuration = shakeDuration;
            if (camTransform == null)
            {
                camTransform = transform;
            }
        }

        void OnEnable()
        {
            if (camTransform != null)
            {
                originalPos = camTransform.localPosition;
            }
        }

        void Update()
        {
            if (!m_canShake || camTransform == null) return;

            if (shakeDuration > 0)
            {
                Vector2 randomOffset = Random.insideUnitCircle * shakeAmount;
                camTransform.localPosition = new Vector3(
                    originalPos.x + randomOffset.x,
                    originalPos.y + randomOffset.y,
                    originalPos.z);

                shakeDuration -= Time.deltaTime * decreaseFactor;
            }
            else
            {
                shakeDuration = 0f;
                camTransform.localPosition = originalPos;
                m_canShake = false;
            }
        }

        public void ShakeTrigger(float _dur, float _amount, float _decreaseFactor = 1.0f)
        {
            m_canShake = true;
            shakeDuration = _dur;
            shakeAmount = _amount;
            decreaseFactor = _decreaseFactor;
        }

        public void ShakeTrigger(bool isTrigger = true)
        {
            m_canShake = isTrigger;
            if (isTrigger)
            {
                shakeDuration = m_defaultShakeDuration;
            }
            if (camTransform != null)
            {
                camTransform.localPosition = originalPos;
            }
        }
    }

}
