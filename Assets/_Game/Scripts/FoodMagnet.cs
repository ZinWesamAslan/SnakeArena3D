using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodMagnet : MonoBehaviour
{
    [SerializeField] private SnakeEffectManager effectManager;
    [SerializeField] private float magnetRadius = 6f;
    [SerializeField] private float pullSpeed = 8f;
    [SerializeField] private LayerMask foodLayerMask = ~0;
    [SerializeField] private bool magnetEnabled;

    private void Awake()
    {
        if (effectManager == null)
        {
            effectManager = GetComponentInParent<SnakeEffectManager>();
        }
    }

    private void FixedUpdate()
    {
        if (!magnetEnabled || effectManager == null)
        {
            return;
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, magnetRadius, foodLayerMask);
        for (int i = 0; i < hits.Length; i++)
        {
            FoodPickup food = hits[i].GetComponentInParent<FoodPickup>();
            if (food == null)
            {
                continue;
            }

            Vector3 displacement = transform.position - food.transform.position;
            float distance = displacement.magnitude;
            if (distance > 0.05f)
            {
                Vector3 direction = displacement.normalized;
                food.transform.position += direction * pullSpeed * Time.fixedDeltaTime;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, magnetRadius);
    }
}
