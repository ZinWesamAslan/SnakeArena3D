using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnakeBodyFollower : MonoBehaviour
{
    [SerializeField] private Transform headTarget; // Reference to the snake head Transform being followed
    [SerializeField] private GameObject segmentPrefab; // Prefab instantiated for each body segment
    [SerializeField] private int initialSegments = 3; // Number of segments spawned at match start
    [SerializeField] private float segmentSpacing = 0.45f; // Distance along the path between consecutive segments
    [SerializeField] private float followSpeed = 12f; // Interpolation speed for smoothing segment movement
    [SerializeField] private float sampleStep = 0.05f; // Minimum head displacement before recording a new path point

    private readonly List<Vector3> pathHistory = new List<Vector3>(); // Ordered history of head positions (index 0 = newest)
    private readonly List<Transform> segments = new List<Transform>(); // Active spawned segment Transforms

    public IReadOnlyList<Transform> Segments => segments; // Read-only exposure of segments for collision checks

    // Seeds the path history with the starting head position and spawns the initial body segments.
    private void Start()
    {
        if (headTarget == null || segmentPrefab == null) // Guard against missing Inspector references
        {
            return; // Exit early without spawning
        }

        pathHistory.Add(headTarget.position); // Record initial head position as the first history node

        for (int i = 0; i < initialSegments; i++) // Spawn configured starting length
        {
            AddSegment(); // Instantiate and register one segment
        }
    }

    // Records new head checkpoints, moves and rotates each segment along the path, and trims excess history.
    private void FixedUpdate()
    {
        if (headTarget == null || segments.Count == 0 || pathHistory.Count == 0) // Guard against uninitialized state
        {
            return; // Skip physics-step update
        }

        Vector3 currentHeadPos = headTarget.position; // Cache current head world position
        if (Vector3.Distance(pathHistory[0], currentHeadPos) >= sampleStep) // Check if head moved far enough to sample
        {
            pathHistory.Insert(0, currentHeadPos); // Prepend new checkpoint at the front of the history
        }

        for (int i = 0; i < segments.Count; i++) // Update every body segment in order
        {
            float targetDistance = (i + 1) * segmentSpacing; // Cumulative path distance behind the head for segment i
            Vector3 targetPos = GetPointAtDistance(targetDistance); // Interpolated point along pathHistory
            targetPos.y = currentHeadPos.y; // Keep segment height aligned with the head plane

            Transform seg = segments[i]; // Cache segment Transform
            seg.position = Vector3.Lerp(seg.position, targetPos, followSpeed * Time.fixedDeltaTime); // Smoothly move toward target

            Vector3 lookTarget = i == 0 ? currentHeadPos : segments[i - 1].position; // Face the head or previous segment
            lookTarget.y = seg.position.y; // Flatten look target Y to prevent vertical tilting
            if ((lookTarget - seg.position).sqrMagnitude > 0.0001f) // Avoid degenerate LookAt when overlapping
            {
                seg.LookAt(lookTarget); // Orient segment local +Z toward the preceding part
            }
        }

        int maxHistory = Mathf.CeilToInt((segments.Count + 2) * segmentSpacing / Mathf.Max(0.01f, sampleStep)) + 10; // Compute needed buffer size
        if (pathHistory.Count > maxHistory) // Trim old points beyond what any segment can reach
        {
            pathHistory.RemoveRange(maxHistory, pathHistory.Count - maxHistory); // Remove tail history entries
        }
    }

    // Instantiates a new body segment behind the head or tail and appends it to the segments list.
    public void AddSegment()
    {
        if (segmentPrefab == null || headTarget == null) // Guard against missing prefab or head reference
        {
            return; // Abort spawning
        }

        Vector3 spawnPos = segments.Count == 0 // Choose spawn position based on whether segments already exist
            ? headTarget.position - headTarget.forward * segmentSpacing // Place first segment behind the head
            : segments[segments.Count - 1].position; // Place subsequent segment at the current tail position

        GameObject clone = Instantiate(segmentPrefab, spawnPos, Quaternion.identity, transform); // Spawn segment under this follower
        segments.Add(clone.transform); // Register the new segment Transform
    }

    // Destroys all active segment GameObjects and clears both the segment list and recorded path history.
    public void ClearSegments()
    {
        for (int i = 0; i < segments.Count; i++) // Iterate through all spawned segments
        {
            if (segments[i] != null) // Guard against already-destroyed references
            {
                Destroy(segments[i].gameObject); // Destroy the segment GameObject
            }
        }
        segments.Clear(); // Empty the segments list
        pathHistory.Clear(); // Reset recorded path history
    }

    // Walks pathHistory from newest to oldest and returns the interpolated position at the requested arc distance.
    private Vector3 GetPointAtDistance(float distance)
    {
        float traveled = 0f; // Accumulated distance along sampled segments

        for (int i = 0; i < pathHistory.Count - 1; i++) // Iterate over consecutive history pairs
        {
            Vector3 a = pathHistory[i]; // Newer point
            Vector3 b = pathHistory[i + 1]; // Older point
            float step = Vector3.Distance(a, b); // Segment length between a and b

            if (traveled + step >= distance) // Check if target distance falls inside this interval
            {
                float t = step > 0.0001f ? (distance - traveled) / step : 0f; // Normalized interpolation factor
                return Vector3.Lerp(a, b, t); // Return interpolated world position
            }

            traveled += step; // Advance accumulated distance
        }

        return pathHistory[pathHistory.Count - 1]; // Fallback to oldest recorded point if distance exceeds history
    }
}
