using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnakeEffectManager : MonoBehaviour
{
    [System.Serializable]
    public class ActiveEffect
    {
        public FoodType type;
        public float remainingTime;
    }

    [SerializeField] private float slowMultiplierValue = 0.6f;

    private readonly List<ActiveEffect> activeEffects = new List<ActiveEffect>();

    public IReadOnlyList<ActiveEffect> ActiveEffects { get { return activeEffects; } }

    public bool IsReversed
    {
        get { return HasEffect(FoodType.ReverseControls); }
    }

    public float GetSpeedMultiplier()
    {
        float mult = 1f;
        if (HasEffect(FoodType.SlowDown))
        {
            mult *= slowMultiplierValue;
        }
        return mult;
    }

    public void ApplyTimedEffect(FoodType type, float duration)
    {
        if (duration <= 0f)
        {
            return;
        }

        for (int i = 0; i < activeEffects.Count; i++)
        {
            if (activeEffects[i].type == type)
            {
                activeEffects[i].remainingTime += duration;
                return;
            }
        }

        ActiveEffect entry = new ActiveEffect();
        entry.type = type;
        entry.remainingTime = duration;
        activeEffects.Add(entry);
    }

    public bool HasEffect(FoodType type)
    {
        for (int i = 0; i < activeEffects.Count; i++)
        {
            if (activeEffects[i].type == type && activeEffects[i].remainingTime > 0f)
            {
                return true;
            }
        }
        return false;
    }

    private void Update()
    {
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            activeEffects[i].remainingTime -= Time.deltaTime;
            if (activeEffects[i].remainingTime <= 0f)
            {
                activeEffects.RemoveAt(i);
            }
        }
    }
}
