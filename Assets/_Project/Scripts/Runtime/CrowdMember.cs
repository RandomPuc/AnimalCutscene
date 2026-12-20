using UnityEngine;

/// <summary>
/// Gives a crowd character its own timing: starts its looping idle at a random
/// point in the cycle and plays it at a slightly different speed, so a group of
/// identical animals doesn't move in lockstep.
/// </summary>
[RequireComponent(typeof(Animator))]
public class CrowdMember : MonoBehaviour
{
    [Tooltip("Animator state to play on start.")]
    public string stateName = "Fox_Idle_Loop";

    [Tooltip("Random playback speed range.")]
    public Vector2 speedRange = new Vector2(0.85f, 1.2f);

    [Tooltip("Fixed seed per character (0 = use the object's name).")]
    public int seed;

    void Start()
    {
        var animator = GetComponent<Animator>();
        var rng = new System.Random(seed != 0 ? seed : name.GetHashCode());
        animator.speed = Mathf.Lerp(speedRange.x, speedRange.y, (float)rng.NextDouble());
        animator.Play(stateName, 0, (float)rng.NextDouble());
    }
}
