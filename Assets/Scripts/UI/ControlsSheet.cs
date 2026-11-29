using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// The controls window (title's Controls screen and the pause screen): the key boxes
    /// (<see cref="KeyButton"/>, two per control), a line saying how to pick a key while one is
    /// being changed, and Reset. A click anywhere else stops waiting for a key, and so does closing
    /// the window.
    ///
    /// Arrow-key / gamepad navigation is set here, explicitly, so it never leaves the window for a
    /// button hidden behind it (the title's buttons stay active under its Controls screen): up and
    /// down go row to row in the same column, left and right between a control's two keys, down from
    /// the last row to Reset and on to the button below the window (Return), and left from the first
    /// column to the button beside the window (the pause menu's).
    /// </summary>
    public class ControlsSheet : MonoBehaviour
    {
        [Tooltip("Shown while waiting for a key. Can be empty.")]
        [SerializeField] Text prompt;
        [Tooltip("Puts every key back to its default. Can be empty.")]
        [SerializeField] Button resetButton;
        [SerializeField] string pressKeyText = "Press a key  (Esc to cancel)";
        [SerializeField] string pressPauseKeyText = "Press a key  (click to cancel)";

        Selectable beside;
        Selectable below;
        // Rows in KeyBindings.Control order, columns by slot; empty where a box is missing.
        Selectable[,] grid;

        /// <summary>The first key box (top row, first key): select it when the window opens.</summary>
        public Selectable FirstKey
        {
            get
            {
                BuildGrid();
                for (int row = 0; row < grid.GetLength(0); row++)
                    for (int slot = 0; slot < grid.GetLength(1); slot++)
                        if (grid[row, slot] != null)
                            return grid[row, slot];
                return resetButton;
            }
        }

        /// <summary>
        /// The buttons navigation may lead to outside the window: <paramref name="besideLeft"/> to
        /// its left (from the first column), <paramref name="belowReset"/> under it (from Reset).
        /// Either can be null.
        /// </summary>
        public void SetNeighbours(Selectable besideLeft, Selectable belowReset)
        {
            beside = besideLeft;
            below = belowReset;
            Wire();
        }

        void Awake()
        {
            if (resetButton != null)
                resetButton.onClick.AddListener(KeyBindings.ResetToDefaults);
        }

        void OnEnable()
        {
            KeyBindings.Changed += Refresh;
            Refresh();
            Wire();
        }

        void OnDisable()
        {
            KeyBindings.Changed -= Refresh;
            KeyBindings.CancelRebind();
        }

        void Update()
        {
            // The press cancels; if it lands on a key box, that box starts waiting on release.
            if (KeyBindings.IsRebinding && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                KeyBindings.CancelRebind();
        }

        void Refresh()
        {
            if (prompt == null)
                return;
            KeyBindings.Control? waiting = KeyBindings.Rebinding;
            prompt.text = waiting == null ? "" : waiting == KeyBindings.Control.Pause ? pressPauseKeyText : pressKeyText;
        }

        void BuildGrid()
        {
            if (grid != null)
                return;
            // Rows in the order they're drawn, top to bottom (not the order of the Control list:
            // Skate and Eat, added last, sit above Pause).
            KeyButton[] keys = GetComponentsInChildren<KeyButton>(true);
            var controls = new System.Collections.Generic.List<KeyBindings.Control>();
            var heights = new System.Collections.Generic.Dictionary<KeyBindings.Control, float>();
            foreach (KeyButton key in keys)
                if (!heights.ContainsKey(key.Control))
                {
                    heights[key.Control] = ((RectTransform)key.transform).anchoredPosition.y;
                    controls.Add(key.Control);
                }
            controls.Sort((a, b) => heights[b].CompareTo(heights[a]));
            grid = new Selectable[controls.Count, KeyBindings.SlotCount];
            foreach (KeyButton key in keys)
                if (key.TryGetComponent(out Selectable selectable))
                    grid[controls.IndexOf(key.Control), key.Slot] = selectable;
        }

        void Wire()
        {
            BuildGrid();
            int rows = grid.GetLength(0), slots = grid.GetLength(1);
            for (int row = 0; row < rows; row++)
                for (int slot = 0; slot < slots; slot++)
                {
                    Selectable key = grid[row, slot];
                    if (key == null)
                        continue;
                    Selectable left = slot > 0 ? InRow(row, slot - 1, -1) : beside;
                    Selectable right = slot < slots - 1 ? InRow(row, slot + 1, 1) : null;
                    Selectable up = Column(row - 1, slot, -1);
                    Selectable down = Column(row + 1, slot, 1);
                    if (down == null)
                        down = resetButton;
                    key.navigation = Explicit(up, down, left, right);
                }

            Selectable lastRow = Column(rows - 1, 0, -1);
            if (resetButton != null)
                resetButton.navigation = Explicit(lastRow, below, beside, null);
            if (below != null)
                below.navigation = Explicit(resetButton != null ? resetButton : lastRow, null, null, null);
        }

        // The nearest box in this row, from slot onwards in direction step.
        Selectable InRow(int row, int slot, int step)
        {
            for (int s = slot; s >= 0 && s < grid.GetLength(1); s += step)
                if (grid[row, s] != null)
                    return grid[row, s];
            return null;
        }

        // The nearest row from row onwards in direction step that has a box, preferring this slot.
        Selectable Column(int row, int slot, int step)
        {
            for (int r = row; r >= 0 && r < grid.GetLength(0); r += step)
            {
                if (grid[r, slot] != null)
                    return grid[r, slot];
                Selectable other = InRow(r, 0, 1);
                if (other != null)
                    return other;
            }
            return null;
        }

        static Navigation Explicit(Selectable up, Selectable down, Selectable left, Selectable right) => new Navigation
        {
            mode = Navigation.Mode.Explicit,
            selectOnUp = up,
            selectOnDown = down,
            selectOnLeft = left,
            selectOnRight = right,
        };
    }
}
