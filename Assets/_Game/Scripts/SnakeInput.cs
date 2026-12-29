using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnakeInput : MonoBehaviour
{
    public enum ControlScheme
    {
        WASD,
        Arrows
    }

    [SerializeField] private ControlScheme scheme = ControlScheme.WASD;
    [SerializeField] private int maxBufferedTurns = 2;
    [SerializeField] private SnakeEffectManager effectManager;

    private readonly Queue<Vector3> turnQueue = new Queue<Vector3>();

    public Vector3 CurrentDirection { get; private set; }

    private void Awake()
    {
        if (effectManager == null)
        {
            effectManager = GetComponentInParent<SnakeEffectManager>();
        }

        if (CurrentDirection.sqrMagnitude < 0.001f)
        {
            CurrentDirection = Vector3.forward;
        }
    }

    public void InitializeDirection(Vector3 dir)
    {
        CurrentDirection = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector3.forward;
        turnQueue.Clear();
    }

    public Vector3 ConsumeNextDirection()
    {
        while (turnQueue.Count > 0)
        {
            Vector3 candidate = turnQueue.Dequeue();
            if (!IsOpposite(candidate, CurrentDirection) && candidate != CurrentDirection)
            {
                CurrentDirection = candidate;
                break;
            }
        }
        return CurrentDirection;
    }

    private void Update()
    {
        Vector3 requested = ReadCardinalInput();
        if (requested == Vector3.zero)
        {
            return;
        }

        if (effectManager != null && effectManager.IsReversed)
        {
            requested = new Vector3(-requested.x, 0f, -requested.z);
        }

        Vector3 referenceDir = turnQueue.Count > 0 ? PeekLastQueueDir() : CurrentDirection;
        if (requested == referenceDir || IsOpposite(requested, referenceDir))
        {
            return;
        }

        if (turnQueue.Count < maxBufferedTurns)
        {
            turnQueue.Enqueue(requested);
        }
    }

    private Vector3 ReadCardinalInput()
    {
        if (scheme == ControlScheme.WASD)
        {
            if (Input.GetKeyDown(KeyCode.W)) return Vector3.forward;
            if (Input.GetKeyDown(KeyCode.S)) return Vector3.back;
            if (Input.GetKeyDown(KeyCode.A)) return Vector3.left;
            if (Input.GetKeyDown(KeyCode.D)) return Vector3.right;
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.UpArrow)) return Vector3.forward;
            if (Input.GetKeyDown(KeyCode.DownArrow)) return Vector3.back;
            if (Input.GetKeyDown(KeyCode.LeftArrow)) return Vector3.left;
            if (Input.GetKeyDown(KeyCode.RightArrow)) return Vector3.right;
        }
        return Vector3.zero;
    }

    private Vector3 PeekLastQueueDir()
    {
        Vector3 last = CurrentDirection;
        foreach (Vector3 d in turnQueue)
        {
            last = d;
        }
        return last;
    }

    private bool IsOpposite(Vector3 a, Vector3 b)
    {
        return Vector3.Dot(a, b) < -0.9f;
    }
}
