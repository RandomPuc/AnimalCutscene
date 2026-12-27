using UnityEngine;

/// <summary>
/// Keeps this object at a fixed world-space offset from a target, with a little lag.
/// Used by the KO stars, so they stay over Blue's head when he falls.
/// Runs in Play mode only, after the Timeline has posed the characters.
/// </summary>
public class FollowTarget : MonoBehaviour
{
    public Transform target;
    [Tooltip("World-space offset from the target in metres.")]
    public Vector3 offset = new Vector3(0f, 0.5f, 0f);
    [Tooltip("Seconds the follow lags behind the target (0 = rigid).")]
    public float smoothTime = 0.12f;

    Vector3 velocity;
    bool snap;

    void OnEnable() { snap = true; }

    void LateUpdate()
    {
        if (target == null) return;
        var goal = target.position + offset;
        if (snap || smoothTime <= 0f)
        {
            transform.position = goal;
            velocity = Vector3.zero;
            snap = false;
            return;
        }
        transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime);
    }
}
