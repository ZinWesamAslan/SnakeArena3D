using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CollectibleSpawner : MonoBehaviour
{
    [System.Serializable]
    public class FoodVisualConfig
    {
        public FoodType type;
        public Color color = Color.red;
        public float scaleMultiplier = 1f;
        [Range(0f, 100f)] public float spawnWeight = 10f;
    }

    [SerializeField] private GameObject collectiblePrefab;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private SnakeEffectManager p1Effects;
    [SerializeField] private SnakeEffectManager p2Effects;
    [SerializeField] private Vector2 areaSize = new Vector2(10f, 10f);
    [SerializeField] private float spawnHeight = 0.3f;

    [Header("Food Types & Visuals (Weights: 80 / 10 / 10)")]
    [SerializeField] private List<FoodVisualConfig> foodConfigs = new List<FoodVisualConfig>()
    {
        new FoodVisualConfig { type = FoodType.Normal,          color = new Color(0.95f, 0.15f, 0.15f), scaleMultiplier = 1.0f,  spawnWeight = 80f },
        new FoodVisualConfig { type = FoodType.SlowDown,        color = new Color(0.12f, 0.12f, 0.12f), scaleMultiplier = 0.75f, spawnWeight = 10f },
        new FoodVisualConfig { type = FoodType.ReverseControls, color = new Color(0.65f, 0.20f, 0.90f), scaleMultiplier = 0.85f, spawnWeight = 10f }
    };

    public void Spawn()
    {
        if (collectiblePrefab == null)
        {
            return;
        }

        float randomX = Random.Range(-areaSize.x * 0.5f, areaSize.x * 0.5f);
        float randomZ = Random.Range(-areaSize.y * 0.5f, areaSize.y * 0.5f);
        Vector3 spawnPos = new Vector3(randomX, spawnHeight, randomZ);

        GameObject clone = Instantiate(collectiblePrefab, spawnPos, Quaternion.identity);
        FoodPickup pickup = clone.GetComponent<FoodPickup>();

        if (pickup != null)
        {
            FoodVisualConfig cfg = PickWeightedConfig();
            if (cfg != null)
            {
                pickup.Configure(cfg.type, cfg.color, cfg.scaleMultiplier, scoreManager, p1Effects, p2Effects);
            }
            else if (scoreManager != null)
            {
                pickup.Setup(scoreManager);
            }
        }
    }

    private FoodVisualConfig PickWeightedConfig()
    {
        if (foodConfigs == null || foodConfigs.Count == 0)
        {
            return null;
        }

        float totalWeight = 0f;
        for (int i = 0; i < foodConfigs.Count; i++)
        {
            if (foodConfigs[i] != null && foodConfigs[i].spawnWeight > 0f)
            {
                totalWeight += foodConfigs[i].spawnWeight;
            }
        }

        if (totalWeight <= 0f)
        {
            return foodConfigs[Random.Range(0, foodConfigs.Count)];
        }

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < foodConfigs.Count; i++)
        {
            FoodVisualConfig cfg = foodConfigs[i];
            if (cfg == null || cfg.spawnWeight <= 0f)
            {
                continue;
            }

            cumulative += cfg.spawnWeight;
            if (roll <= cumulative)
            {
                return cfg;
            }
        }

        return foodConfigs[foodConfigs.Count - 1];
    }
}
