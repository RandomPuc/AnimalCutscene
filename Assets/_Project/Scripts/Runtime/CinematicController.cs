using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

namespace AnimalCutscene
{
    /// <summary>
    /// Shows a start screen, plays the cinematic Timeline and offers Replay / Quit at the end.
    /// Setup: add this component to a "CinematicController" GameObject and assign the scene's
    /// PlayableDirector. Turn OFF "Play On Awake" on the PlayableDirector.
    /// Keys: Enter/Space = play, R = replay, Esc = skip to end screen (or quit from a menu).
    /// </summary>
    public class CinematicController : MonoBehaviour
    {
        private enum State { StartMenu, Playing, EndMenu }

        [Header("References")]
        [SerializeField] private PlayableDirector director;

        [Header("Texts")]
        [SerializeField] private string title = "Boxing Showdown";
        [Tooltip("Optional line under the title. Left empty, the names move up.")]
        [SerializeField] private string subtitle = "";
        [SerializeField] private string startHint = "Press Enter to start";
        [SerializeField] private string endTitle = "K.O.!";
        [SerializeField] private string endSubtitle = "Thanks for watching!";
        [SerializeField] private string endHint = "Press Enter to watch again";
        [Tooltip("Team names, shown under the subtitle on both screens.")]
        [SerializeField] private string credits = "Christian Purcariu  ·  Daria Sifer  ·  Eliana Talotta";

        [Header("Behaviour")]
        [Tooltip("Skip the start menu and play immediately (useful while testing in the editor).")]
        [SerializeField] private bool playImmediately = false;
        [Tooltip("Hide the mouse cursor while the cinematic is playing.")]
        [SerializeField] private bool hideCursorWhilePlaying = true;

        private State state = State.StartMenu;
        private GUIStyle titleStyle;
        private GUIStyle subtitleStyle;
        private GUIStyle buttonStyle;
        private Texture2D overlayTexture;

        private void Awake()
        {
            if (director == null)
            {
                director = FindAnyObjectByType<PlayableDirector>();
            }

            if (director == null)
            {
                Debug.LogError("CinematicController: no PlayableDirector assigned or found in the scene.", this);
                enabled = false;
                return;
            }

            director.playOnAwake = false;
            // Hold keeps the last frame on screen behind the end menu (with None the scene would snap back to its edit pose).
            director.extrapolationMode = DirectorWrapMode.Hold;
            director.stopped += OnDirectorStopped;
        }

        private void Start()
        {
            if (playImmediately)
            {
                PlayCinematic();
            }
            else
            {
                ShowStartMenu();
            }
        }

        private void OnDestroy()
        {
            if (director != null)
            {
                director.stopped -= OnDirectorStopped;
            }
        }

        private void Update()
        {
            // With Hold extrapolation the director never stops by itself, so detect the end here.
            if (state == State.Playing && director.time >= director.duration - 0.01)
            {
                ShowEndMenu();
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (state != State.Playing &&
                (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame))
            {
                PlayCinematic();
            }
            else if (keyboard.rKey.wasPressedThisFrame)
            {
                PlayCinematic();
            }
            else if (keyboard.escapeKey.wasPressedThisFrame)
            {
                if (state == State.Playing)
                {
                    // Skip: jump to the last frame and show the end menu.
                    director.time = director.duration;
                    director.Evaluate();
                    ShowEndMenu();
                }
                else
                {
                    QuitApplication();
                }
            }
        }

        /// <summary>Starts (or restarts) the cinematic from the beginning.</summary>
        public void PlayCinematic()
        {
            // Stop first: if it was playing, Stop() fires OnDirectorStopped, so set the state afterwards.
            director.Stop();

            state = State.Playing;
            Time.timeScale = 1f;
            SetCursorVisible(!hideCursorWhilePlaying);

            // Put scripted crowd behaviour back to its start state so a replay looks the same.
            foreach (CrowdCheer cheer in FindObjectsByType<CrowdCheer>(FindObjectsSortMode.None))
            {
                cheer.ResetCheer();
            }

            director.time = 0d;
            director.Evaluate();
            director.Play();
        }

        public void QuitApplication()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void ShowStartMenu()
        {
            state = State.StartMenu;
            SetCursorVisible(true);

            // Show the first frame of the cinematic behind the menu.
            director.time = 0d;
            director.Evaluate();
        }

        private void OnDirectorStopped(PlayableDirector stoppedDirector)
        {
            if (state != State.Playing)
            {
                return;
            }

            ShowEndMenu();
        }

        private void ShowEndMenu()
        {
            state = State.EndMenu;
            Time.timeScale = 1f;
            SetCursorVisible(true);
        }

        private static void SetCursorVisible(bool visible)
        {
            Cursor.visible = visible;
            Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
        }

        // ---------- Simple menu UI (IMGUI, needs no Canvas setup) ----------

        private void OnGUI()
        {
            if (state == State.Playing)
            {
                return;
            }

            EnsureStyles();

            float scale = Screen.height / 1080f;
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), overlayTexture);

            titleStyle.fontSize = Mathf.RoundToInt(110 * scale);
            subtitleStyle.fontSize = Mathf.RoundToInt(36 * scale);
            buttonStyle.fontSize = Mathf.RoundToInt(40 * scale);

            float centerX = Screen.width * 0.5f;
            float buttonWidth = 380f * scale;
            float buttonHeight = 80f * scale;
            float spacing = 24f * scale;
            float y = Screen.height * 0.28f;

            bool isStart = state == State.StartMenu;
            GUI.Label(new Rect(0f, y, Screen.width, 140f * scale), isStart ? title : endTitle, titleStyle);
            y += 140f * scale;
            string line = isStart ? subtitle : endSubtitle;
            if (!string.IsNullOrEmpty(line))
            {
                GUI.Label(new Rect(0f, y, Screen.width, 60f * scale), line, subtitleStyle);
                y += 60f * scale;
            }

            GUI.Label(new Rect(0f, y, Screen.width, 60f * scale), credits, subtitleStyle);
            y += 110f * scale;

            if (GUI.Button(new Rect(centerX - buttonWidth * 0.5f, y, buttonWidth, buttonHeight),
                    isStart ? "Play" : "Replay", buttonStyle))
            {
                PlayCinematic();
            }

            y += buttonHeight + spacing;
            if (GUI.Button(new Rect(centerX - buttonWidth * 0.5f, y, buttonWidth, buttonHeight), "Quit", buttonStyle))
            {
                QuitApplication();
            }

            y += buttonHeight + spacing;
            GUI.Label(new Rect(0f, y, Screen.width, 60f * scale), isStart ? startHint : endHint, subtitleStyle);
        }

        private void EnsureStyles()
        {
            if (titleStyle != null)
            {
                return;
            }

            overlayTexture = new Texture2D(1, 1);
            overlayTexture.SetPixel(0, 0, new Color(0f, 0f, 0f, 0.55f));
            overlayTexture.Apply();

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            titleStyle.normal.textColor = new Color(1f, 0.85f, 0.2f);

            subtitleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            subtitleStyle.normal.textColor = Color.white;

            buttonStyle = new GUIStyle(GUI.skin.button) { fontStyle = FontStyle.Bold };
        }
    }
}
