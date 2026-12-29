using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FoodPickup : MonoBehaviour
{
    [SerializeField] private FoodType foodType = FoodType.Normal;
    [SerializeField] private int basePoints = 1;
    [SerializeField] private float effectDuration = 6f;
    [SerializeField] private float minScaleMultiplier = 0.65f;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private AudioSource pickupSound;

    [Header("Effects Targets")]
    [SerializeField] private SnakeEffectManager p1Effects;
    [SerializeField] private SnakeEffectManager p2Effects;

    private bool isConsumed;
    private Vector3 baseScale = Vector3.one;
    private bool scaleCached;

    private void Awake()
    {
        CacheBaseScale();

        if (scoreManager == null)
        {
            scoreManager = FindObjectOfType<ScoreManager>();
        }
    }

    private void CacheBaseScale()
    {
        if (!scaleCached)
        {
            baseScale = transform.localScale;
            scaleCached = true;
        }
    }

    public void Setup(ScoreManager manager)
    {
        scoreManager = manager;
    }

    public void Configure(
        FoodType type,
        Color color,
        float scaleMultiplier,
        ScoreManager manager,
        SnakeEffectManager p1,
        SnakeEffectManager p2)
    {
        CacheBaseScale();

        foodType = type;
        scoreManager = manager;
        p1Effects = p1;
        p2Effects = p2;

        float safeMultiplier = Mathf.Max(minScaleMultiplier, scaleMultiplier);
        transform.localScale = baseScale * safeMultiplier;

        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null && renderers[i].material != null)
            {
                renderers[i].material.color = color;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isConsumed)
        {
            return;
        }

        SnakeIdentity identity = other.GetComponentInParent<SnakeIdentity>();
        if (identity == null)
        {
            return;
        }

        isConsumed = true;

        if (scoreManager != null)
        {
            scoreManager.AddScore(identity.PlayerId, basePoints);
        }

        SnakeBodyFollower follower = other.GetComponentInParent<SnakeBodyFollower>();
        if (follower != null)
        {
            follower.AddSegment();
        }

        ApplyFoodEffect(identity.PlayerId);

        if (pickupSound != null && pickupSound.clip != null)
        {
            pickupSound.Play();
        }

        Destroy(gameObject);
    }

    private void ApplyFoodEffect(int eaterPlayerId)
    {
        SnakeEffectManager enemyEffects = (eaterPlayerId == 1) ? p2Effects : p1Effects;

        if (enemyEffects == null)
        {
            return;
        }

        // كلا التأثيرين يُطبّقان على الدودة الخصم فقط
        if (foodType == FoodType.ReverseControls || foodType == FoodType.SlowDown)
        {
            enemyEffects.ApplyTimedEffect(foodType, effectDuration);
        }
    }
}
