/*Copyright © Spoiled Unknown*/
/*2024*/

using System.Collections;
using UnityEngine;
using XtremeFPS.Interfaces;

namespace XtremeFPS.Targets
{
    [AddComponentMenu("Spoiled Unknown/XtremeFPS/Target")]
    public class Target : MonoBehaviour, IShootableObject
    {
        public enum TargetBehavior
        {
            Persistent,
            HideOnHit,
            FallOnHit
        }

        public TargetBehavior behavior = TargetBehavior.HideOnHit;
        public int pointValue = 10;
        public float fallForce = 200f;
        public float respawnAfterSeconds = 0f;

        private bool alreadyHit;
        private Rigidbody targetRigidbody;
        private Collider targetCollider;
        private Renderer[] renderers;

        private void Awake()
        {
            targetRigidbody = GetComponent<Rigidbody>();
            targetCollider = GetComponent<Collider>();
            renderers = GetComponentsInChildren<Renderer>(true);

            if (targetRigidbody != null)
            {
                targetRigidbody.isKinematic = true;
            }
        }

        public void OnHit(RaycastHit hit, float impactForce)
        {
            if (behavior != TargetBehavior.Persistent && alreadyHit)
                return;

            if (behavior != TargetBehavior.Persistent)
                alreadyHit = true;

            ScoreManager.Instance?.AddScore(pointValue);

            switch (behavior)
            {
                case TargetBehavior.HideOnHit:
                    HideTarget();
                    break;
                case TargetBehavior.FallOnHit:
                    FallTarget(hit, impactForce);
                    break;
                case TargetBehavior.Persistent:
                default:
                    break;
            }
        }

        private void HideTarget()
        {
            if (respawnAfterSeconds > 0f)
            {
                StartCoroutine(HideAndRespawn());
                return;
            }

            gameObject.SetActive(false);
        }

        private IEnumerator HideAndRespawn()
        {
            SetRenderersEnabled(false);
            if (targetCollider != null)
                targetCollider.enabled = false;

            yield return new WaitForSeconds(respawnAfterSeconds);

            SetRenderersEnabled(true);
            if (targetCollider != null)
                targetCollider.enabled = true;

            alreadyHit = false;
        }

        private void FallTarget(RaycastHit hit, float impactForce)
        {
            if (targetRigidbody == null)
            {
                targetRigidbody = gameObject.AddComponent<Rigidbody>();
            }

            targetRigidbody.isKinematic = false;
            Vector3 forceDirection = hit.normal * -1f + Vector3.up * 0.35f;
            targetRigidbody.AddForceAtPosition(forceDirection.normalized * (fallForce + Mathf.Abs(impactForce)), hit.point, ForceMode.Impulse);
        }

        private void SetRenderersEnabled(bool enabled)
        {
            foreach (Renderer rend in renderers)
            {
                if (rend != null)
                    rend.enabled = enabled;
            }
        }
    }
}
