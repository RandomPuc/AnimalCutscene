using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace AnimalCutscene
{
    /// <summary>
    /// Keeps a character's feet on uneven ground while Timeline / root motion moves it.
    /// Every frame (also while scrubbing the Timeline in the editor) it casts a ray straight down
    /// and sets the Y position to the ground height. X/Z movement is left untouched.
    /// Setup: add to Fighter_Red / Fighter_Blue and drag the ground objects (e.g. Terrain, Path)
    /// into "Ground Roots". Missing MeshColliders are added to those objects automatically
    /// (not saved in the scene, recreated on load).
    /// </summary>
    [ExecuteAlways]
    public class GroundSnapper : MonoBehaviour
    {
        [Tooltip("Parent objects whose meshes count as walkable ground (e.g. Terrain, Path).")]
        [SerializeField] private Transform[] groundRoots;
        [Tooltip("Extra height above the ground (use if the feet sink in or float).")]
        [SerializeField] private float heightOffset = 0f;
        [Tooltip("How far above the character the ray starts.")]
        [SerializeField] private float rayStartHeight = 10f;
        [SerializeField] private float maxRayDistance = 100f;

        private readonly RaycastHit[] hits = new RaycastHit[16];

        private void OnEnable()
        {
            EnsureGroundColliders();
            RenderPipelineManager.beginContextRendering += OnBeginRendering;
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginContextRendering -= OnBeginRendering;
        }

        private void LateUpdate()
        {
            SnapToGround();
        }

        // Runs after Timeline has posed the character and right before anything is drawn,
        // so it also works while scrubbing the Timeline in edit mode.
        private void OnBeginRendering(ScriptableRenderContext context, List<Camera> cameras)
        {
            SnapToGround();
        }

        private void SnapToGround()
        {
            if (groundRoots == null || groundRoots.Length == 0)
            {
                return;
            }

            Vector3 position = transform.position;
            Vector3 origin = position + Vector3.up * rayStartHeight;
            int count = Physics.RaycastNonAlloc(origin, Vector3.down, hits, maxRayDistance,
                Physics.AllLayers, QueryTriggerInteraction.Ignore);

            float bestDistance = float.MaxValue;
            float groundY = 0f;
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (hits[i].distance < bestDistance && IsGround(hits[i].collider.transform))
                {
                    bestDistance = hits[i].distance;
                    groundY = hits[i].point.y;
                    found = true;
                }
            }

            if (found)
            {
                float targetY = groundY + heightOffset;
                if (!Mathf.Approximately(position.y, targetY))
                {
                    position.y = targetY;
                    transform.position = position;
                }
            }
        }

        private bool IsGround(Transform candidate)
        {
            foreach (Transform root in groundRoots)
            {
                if (root != null && candidate.IsChildOf(root))
                {
                    return true;
                }
            }

            return false;
        }

        private void EnsureGroundColliders()
        {
            if (groundRoots == null)
            {
                return;
            }

            foreach (Transform root in groundRoots)
            {
                if (root == null)
                {
                    continue;
                }

                foreach (MeshFilter meshFilter in root.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (meshFilter.sharedMesh == null || meshFilter.GetComponent<Collider>() != null)
                    {
                        continue;
                    }

                    MeshCollider meshCollider = meshFilter.gameObject.AddComponent<MeshCollider>();
                    meshCollider.sharedMesh = meshFilter.sharedMesh;
                    meshCollider.hideFlags = HideFlags.DontSave | HideFlags.NotEditable;
                }
            }
        }

        private void OnValidate()
        {
            if (isActiveAndEnabled)
            {
                EnsureGroundColliders();
            }
        }
    }
}
