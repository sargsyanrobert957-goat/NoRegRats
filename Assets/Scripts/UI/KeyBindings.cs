using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NoRegRats
{
    /// <summary>
    /// The player's own keyboard keys: two keys per control (slot 0 and slot 1, e.g. A and the left
    /// arrow), each changed on the controls screen, saved between launches (PlayerPrefs) and put
    /// back to the defaults by Reset. Choosing a key another control (or the other slot) already
    /// uses swaps the two. Mouse and gamepad bindings are left as they are.
    /// </summary>
    public static class KeyBindings
    {
        // Saved by number on the key boxes, so new controls go at the end.
        // Saved by number on the key boxes, so new controls go at the end.
        public enum Control { RunLeft, RunRight, Jump, Crouch, Punch, Pause, Skate, Eat }

        /// <summary>Keys per control: the keyboard bindings each action has in the input actions asset, in order.</summary>
        public const int SlotCount = 2;

        const string SaveKey = "NoRegRats.KeyBindings";
        // After a key press finishes a change, menus ignore that press (it could also be Submit or Pause).
        const float SettleTime = 0.25f;

        static readonly Control[] All = (Control[])Enum.GetValues(typeof(Control));

        /// <summary>Raised whenever a key changes (a new key, a swap or Reset).</summary>
        public static event Action Changed;

        public static bool IsRebinding => operation != null;

        /// <summary>True while waiting for a key, and just after: menus shouldn't react to that press.</summary>
        public static bool BlocksMenuKeys => IsRebinding || Time.unscaledTime < settleUntil;

        public static Control? Rebinding { get; private set; }
        /// <summary>Which of <see cref="Rebinding"/>'s keys is being changed.</summary>
        public static int RebindingSlot { get; private set; }

        public static bool IsWaitingFor(Control control, int slot) => Rebinding == control && RebindingSlot == slot;

        static InputActionRebindingExtensions.RebindingOperation operation;
        static InputAction rebindingAction;
        static bool reenableAfter;
        static float settleUntil;
        static bool cancelledFromCode;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Load()
        {
            operation = null;
            Rebinding = null;
            settleUntil = 0f;
            InputActionAsset actions = InputSystem.actions;
            if (actions == null)
                return;
            // In the editor the asset keeps the last play's keys, so start from the defaults.
            actions.RemoveAllBindingOverrides();
            string saved = PlayerPrefs.GetString(SaveKey, "");
            if (saved.Length > 0)
            {
                try
                {
                    actions.LoadBindingOverridesFromJson(saved);
                }
                catch (Exception e)
                {
                    Debug.LogWarning("KeyBindings: couldn't read the saved keys, using the defaults. " + e.Message);
                    actions.RemoveAllBindingOverrides();
                }
            }
        }

        /// <summary>The key's name as shown on the key box ("A", "Space", "L Shift").</summary>
        public static string KeyName(Control control, int slot = 0)
        {
            (InputAction action, int index) = Find(control, slot);
            if (action == null)
                return "-";
            return Shorten(action.GetBindingDisplayString(index, InputBinding.DisplayStringOptions.DontIncludeInteractions));
        }

        /// <summary>Waits for the next key press and gives it to the control's key in that slot; Esc cancels (click away for Pause).</summary>
        public static void Rebind(Control control, int slot = 0)
        {
            CancelRebind();
            (InputAction action, int index) = Find(control, slot);
            if (action == null)
                return;

            string before = action.bindings[index].effectivePath;
            // Bindings can only change while their action is off.
            reenableAfter = action.enabled;
            if (reenableAfter)
                action.Disable();
            rebindingAction = action;
            Rebinding = control;
            RebindingSlot = slot;

            var rebind = action.PerformInteractiveRebinding(index)
                .WithControlsHavingToMatchPath("<Keyboard>")
                .WithControlsExcluding("<Keyboard>/anyKey")
                .WithMatchingEventsBeingSuppressed()
                .OnComplete(_ => Finish(control, slot, before, true))
                .OnCancel(_ => Finish(control, slot, before, false));
            // Esc is the cancel key, except when choosing the pause key, which may be Esc itself.
            if (control != Control.Pause)
                rebind.WithCancelingThrough("<Keyboard>/escape");
            operation = rebind;
            operation.Start();
            Changed?.Invoke();
        }

        /// <summary>Stops waiting for a key, keeping the old one.</summary>
        public static void CancelRebind()
        {
            if (operation == null)
                return;
            cancelledFromCode = true;
            operation.Cancel();
            cancelledFromCode = false;
        }

        /// <summary>Back to A / D, Space, S, K and Esc, and the arrows, Right Ctrl and P.</summary>
        public static void ResetToDefaults()
        {
            CancelRebind();
            foreach (Control control in All)
                for (int slot = 0; slot < SlotCount; slot++)
                {
                    (InputAction action, int index) = Find(control, slot);
                    action?.RemoveBindingOverride(index);
                }
            Save();
            Changed?.Invoke();
        }

        static void Finish(Control control, int slot, string before, bool chosen)
        {
            operation.Dispose();
            operation = null;
            Rebinding = null;
            if (reenableAfter)
                rebindingAction.Enable();
            rebindingAction = null;
            // Only a key press needs ignoring afterwards, not a click or a menu closing.
            if (!cancelledFromCode)
                settleUntil = Time.unscaledTime + SettleTime;

            if (chosen)
            {
                // The key's old owner (another control, or this control's other slot) gets this key's old key.
                string now = Path(control, slot);
                foreach (Control other in All)
                    for (int otherSlot = 0; otherSlot < SlotCount; otherSlot++)
                    {
                        if ((other == control && otherSlot == slot) || !string.Equals(Path(other, otherSlot), now, StringComparison.OrdinalIgnoreCase))
                            continue;
                        (InputAction action, int index) = Find(other, otherSlot);
                        action.ApplyBindingOverride(index, before);
                    }
                Save();
            }
            Changed?.Invoke();
        }

        static string Path(Control control, int slot)
        {
            (InputAction action, int index) = Find(control, slot);
            return action == null ? "" : action.bindings[index].effectivePath;
        }

        static void Save()
        {
            PlayerPrefs.SetString(SaveKey, InputSystem.actions.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
        }

        // The control's keyboard binding in that slot (the first, second... keyboard binding of its
        // action, or of its composite part for Run left / right): its action, and the binding's index.
        static (InputAction, int) Find(Control control, int slot)
        {
            InputActionAsset actions = InputSystem.actions;
            if (actions == null)
                return (null, -1);
            string actionName = control switch
            {
                Control.RunLeft or Control.RunRight => "Player/Move",
                Control.Jump => "Player/Jump",
                Control.Crouch => "Player/Crouch",
                Control.Punch => "Player/Attack",
                Control.Skate => "Player/Skate",
                Control.Eat => "Player/Eat",
                _ => "UI/Pause",
            };
            string part = control == Control.RunLeft ? "left" : control == Control.RunRight ? "right" : null;
            InputAction action = actions.FindAction(actionName, throwIfNotFound: true);
            int found = 0;
            for (int i = 0; i < action.bindings.Count; i++)
            {
                InputBinding binding = action.bindings[i];
                if (binding.isComposite || binding.isPartOfComposite != (part != null))
                    continue;
                if (part != null && binding.name != part)
                    continue;
                if (!binding.path.StartsWith("<Keyboard>", StringComparison.Ordinal))
                    continue;
                if (found == slot)
                    return (action, i);
                found++;
            }
            Debug.LogError($"KeyBindings: {actionName} has no keyboard binding number {slot + 1}{(part != null ? " for " + part : "")}.");
            return (null, -1);
        }

        static string Shorten(string name) => name switch
        {
            "Escape" => "Esc",
            "Left Control" or "Control" => "L Ctrl",
            "Right Control" => "R Ctrl",
            "Left Shift" or "Shift" => "L Shift",
            "Right Shift" => "R Shift",
            "Left Alt" or "Alt" => "L Alt",
            "Right Alt" => "R Alt",
            "Up Arrow" => "Up",
            "Down Arrow" => "Down",
            "Left Arrow" => "Left",
            "Right Arrow" => "Right",
            "Left System" or "Left Windows" or "Left Command" => "L Win",
            "Right System" or "Right Windows" or "Right Command" => "R Win",
            "Context Menu" => "Menu",
            _ => name,
        };
    }
}
