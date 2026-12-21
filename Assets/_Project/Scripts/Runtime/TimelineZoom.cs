using UnityEngine;
using UnityEngine.Playables;
using Unity.Cinemachine;

/// <summary>
/// Cinemachine extension that zooms the camera's lens (field of view) between two
/// Timeline times. It reads the Director's time directly every camera update, so it
/// works in Play mode and when scrubbing the Timeline, without an Animation track.
/// </summary>
[ExecuteAlways]
[AddComponentMenu("Cinemachine/Extensions/Timeline Zoom")]
public class TimelineZoom : CinemachineExtension
{
    public PlayableDirector director;
    [Tooltip("Timeline time (s) where the zoom starts.")]
    public float startTime = 30f;
    [Tooltip("Timeline time (s) where the zoom ends.")]
    public float endTime = 32f;
    public float fromFov = 38f;
    public float toFov = 22f;
    [Tooltip("0..1 progress -> 0..1 zoom amount. Default eases in (speeds up).")]
    public AnimationCurve ease = new AnimationCurve(new Keyframe(0, 0, 0, 0), new Keyframe(1, 1, 2.2f, 0));

    protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (stage != CinemachineCore.Stage.Finalize || director == null) return;
        float t = (float)director.time;
        float p = Mathf.InverseLerp(startTime, endTime, t);
        var lens = state.Lens;
        lens.FieldOfView = Mathf.LerpUnclamped(fromFov, toFov, ease.Evaluate(p));
        state.Lens = lens;
    }
}
