using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// The title screen: Start (a new game: the story intro, then the run), Continue, Controls and Exit. It shows on launch and after Quit from the
    /// pause, win or lose screens, with the game frozen behind it. Continue is greyed out when there is
    /// no run to return to. Controls opens the controls screen over it (keys can be changed there);
    /// Return or the pause key closes it.
    /// </summary>
    public class TitleMenu : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] Button startButton;
        [SerializeField] Button continueButton;
        [SerializeField] Button exitButton;
        [SerializeField] Button controlsButton;
        [Tooltip("The controls screen opened by Controls.")]
        [SerializeField] GameObject controlsPanel;
        [SerializeField] Button returnButton;

        static bool shownThisLaunch;
        static bool showAfterReload;
        static TitleMenu instance;

        bool runInProgress;
        InputAction pauseAction;
        ControlsSheet controlsSheet;

        /// <summary>The title is up (on launch, or after Quit).</summary>
        public static bool IsShowing => instance != null && instance.panel.activeSelf;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnLaunch()
        {
            shownThisLaunch = false;
            showAfterReload = false;
        }

        /// <summary>Shows the title over the frozen game, keeping the run so Continue can return to it.</summary>
        public static void ShowOverRun()
        {
            if (instance != null)
                instance.Show(canContinue: true);
        }

        /// <summary>Reloads the level and shows the title over it (the run is over).</summary>
        public static void ReturnAfterRun()
        {
            showAfterReload = true;
            // Cleared before the reload so the level behind the title starts fresh (the Rat King
            // back, no Heart bonus).
            GameSession.StartNewRun();
            GamePause.Unfreeze();
            ScreenFader.ReloadScene();
        }

        // The HUD canvas (this object) has no GraphicRaycaster in the scene, and without one the
        // mouse can't reach any of the menus' buttons.
        void Awake()
        {
            instance = this;
            if (!TryGetComponent(out GraphicRaycaster _))
                gameObject.AddComponent<GraphicRaycaster>();
            pauseAction = InputSystem.actions.FindAction("UI/Pause", throwIfNotFound: true);
            if (controlsPanel != null)
            {
                controlsPanel.SetActive(false);
                // Navigation stays inside the Controls screen: down from its last button is Return.
                controlsSheet = controlsPanel.GetComponentInChildren<ControlsSheet>(true);
                if (controlsSheet != null)
                    controlsSheet.SetNeighbours(null, returnButton);
            }
        }

        void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }

        void Start()
        {
            startButton.onClick.AddListener(StartRun);
            continueButton.onClick.AddListener(Continue);
            exitButton.onClick.AddListener(GamePause.QuitGame);
            if (controlsButton != null)
            {
                controlsButton.onClick.AddListener(OpenControls);
                returnButton.onClick.AddListener(CloseControls);
            }
            if (shownThisLaunch && !showAfterReload)
            {
                panel.SetActive(false);
                return;
            }
            shownThisLaunch = true;
            showAfterReload = false;
            Show(canContinue: false);
        }

        void Show(bool canContinue)
        {
            runInProgress = canContinue;
            continueButton.interactable = canContinue;
            LinkButtons();
            panel.SetActive(true);
            Music.PlayMenu();
            GamePause.Freeze();
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(canContinue ? continueButton.gameObject : startButton.gameObject);
        }

        // Up / down through Start, Continue, Controls, Exit in that order, skipping a greyed-out
        // Continue. Explicit, because the buttons zig-zag across the screen and Unity's automatic
        // navigation, which takes the closest button, went back and forth between Continue and
        // Exit and never reached Start or Controls.
        void LinkButtons()
        {
            var order = new System.Collections.Generic.List<Button>();
            foreach (Button button in new[] { startButton, continueButton, controlsButton, exitButton })
                if (button != null && button.interactable)
                    order.Add(button);
            for (int i = 0; i < order.Count; i++)
                order[i].navigation = new Navigation
                {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = i > 0 ? order[i - 1] : null,
                    selectOnDown = i < order.Count - 1 ? order[i + 1] : null,
                };
        }

        void Update()
        {
            if (controlsPanel != null && controlsPanel.activeSelf && !KeyBindings.BlocksMenuKeys && pauseAction.WasPressedThisFrame())
                CloseControls();
        }

        void OpenControls()
        {
            controlsPanel.SetActive(true);
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(controlsSheet != null ? controlsSheet.FirstKey.gameObject : returnButton.gameObject);
        }

        void CloseControls()
        {
            controlsPanel.SetActive(false);
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(controlsButton.gameObject);
        }

        void StartRun()
        {
            panel.SetActive(false);
            GamePause.Unfreeze();
            GameSession.StartNewRun();
            // A new game opens with the story intro, then the lives screen. Over a run in
            // progress the level has to be put back to its start first (the reload restarts the
            // music too), and the intro plays after it.
            if (runInProgress)
            {
                IntroComic.PlayAfterReload();
                ScreenFader.ReloadScene();
            }
            else
            {
                Music.ResumeGame();
                if (!IntroComic.Play())
                    LivesScreen.ShowNewRun();
            }
        }

        void Continue()
        {
            panel.SetActive(false);
            GamePause.Unfreeze();
            Music.ResumeGame();
        }
    }
}
