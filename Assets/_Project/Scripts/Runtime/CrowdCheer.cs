using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Makes the fox crowd cheer for the winner. Call StartCheer() from a Timeline Signal.
/// The foxes closest to the plaza walk a few steps toward the centre, then everybody
/// hops up and down, each with its own rhythm so the crowd doesn't move in sync.
/// Runs in Play mode only (the Signal fires when the Timeline reaches the cue).
/// </summary>
public class CrowdCheer : MonoBehaviour
{
    [Tooltip("Centre of the plaza the walkers head toward.")]
    public Transform center;
    [Tooltip("How many of the closest foxes walk in.")]
    public int walkers = 6;
    [Tooltip("Metres each walker covers (stops early at minDistance from the centre).")]
    public float walkDistance = 1.6f;
    public float minDistance = 4f;
    public float walkSpeed = 0.8f;
    [Tooltip("Hop height in metres for a fox of scale 1.")]
    public float hopHeight = 0.28f;
    public Vector2 hopPeriod = new Vector2(0.42f, 0.6f);
    public string walkState = "Fox_Walk_Loop";
    public string idleState = "Fox_Idle_Loop";
    public string skipName = "Fox_Referee";

    class Fox
    {
        public Transform t; public Animator anim;
        public Vector3 basePos, target, origin; public Quaternion baseRot;
        public bool walker, walking; public float delay, period, phase, height;
    }

    readonly List<Fox> foxes = new List<Fox>();
    float startTime = -1f;

    public void StartCheer()
    {
        if (!Application.isPlaying || startTime >= 0f) return;
        startTime = Time.time;
        foxes.Clear();
        var c = center ? center.position : transform.position;
        var members = new List<CrowdMember>(GetComponentsInChildren<CrowdMember>());
        members.RemoveAll(m => m.name.StartsWith(skipName));
        members.Sort((a, b) => Flat(a.transform.position - c).CompareTo(Flat(b.transform.position - c)));
        for (int i = 0; i < members.Count; i++)
        {
            var m = members[i];
            var rng = new System.Random((m.seed != 0 ? m.seed : m.name.GetHashCode()) + 7);
            var f = new Fox
            {
                t = m.transform, anim = m.GetComponent<Animator>(),
                basePos = m.transform.position, origin = m.transform.position, baseRot = m.transform.rotation,
                walker = i < walkers,
                delay = (float)rng.NextDouble() * 0.6f,
                period = Mathf.Lerp(hopPeriod.x, hopPeriod.y, (float)rng.NextDouble()),
                phase = (float)rng.NextDouble(),
                height = hopHeight * m.transform.lossyScale.y,
            };
            var to = c - f.basePos; to.y = 0f;
            float dist = to.magnitude;
            float step = Mathf.Clamp(dist - minDistance, 0f, walkDistance);
            f.target = f.basePos + (dist > 0.01f ? to / dist : Vector3.zero) * step;
            if (f.walker && step > 0.2f)
            {
                f.walking = true;
                f.t.rotation = Quaternion.LookRotation(to);
                if (f.anim) f.anim.Play(walkState, 0, f.phase);
            }
            foxes.Add(f);
        }
    }

    /// <summary>Puts every fox back where it stood before the cheer (used on replay).</summary>
    public void ResetCheer()
    {
        foreach (var f in foxes)
        {
            if (f.t == null) continue;
            f.t.SetPositionAndRotation(f.origin, f.baseRot);
            if (f.anim) f.anim.Play(idleState, 0, f.phase);
        }
        foxes.Clear();
        startTime = -1f;
    }

    static float Flat(Vector3 v) { v.y = 0f; return v.sqrMagnitude; }

    void LateUpdate()
    {
        if (startTime < 0f) return;
        float t = Time.time - startTime;
        foreach (var f in foxes)
        {
            if (f.walking)
            {
                f.basePos = Vector3.MoveTowards(f.basePos, f.target, walkSpeed * Time.deltaTime);
                if ((f.basePos - f.target).sqrMagnitude < 0.0004f)
                {
                    f.walking = false;
                    f.delay = t; f.phase = 0f; // start hopping now
                    if (f.anim) f.anim.Play(idleState, 0, f.phase);
                }
                f.t.position = f.basePos;
                continue;
            }
            float h = t - f.delay;
            float hop = h > 0f ? Mathf.Abs(Mathf.Sin((h / f.period + f.phase) * Mathf.PI)) : 0f;
            f.t.position = f.basePos + Vector3.up * hop * f.height;
        }
    }
}
