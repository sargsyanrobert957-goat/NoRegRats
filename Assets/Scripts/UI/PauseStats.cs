using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// The strip across the top of the pause screen: ATK (punch damage, 2 with the brass knuckles),
    /// HP (hearts now / most) and ITEMS (the knuckles, the skateboard and the cheese carried, "NONE"
    /// without any), written in the hand-drawn capitals next to the artist's labels. Brought up to
    /// date each time the pause screen opens and while it's open.
    /// </summary>
    public class PauseStats : MonoBehaviour
    {
        [SerializeField] DrawnText attackValue;
        [SerializeField] DrawnText healthValue;
        [Tooltip("Where the item icons start, in this strip's units from its left edge.")]
        [SerializeField] float itemsLeft = 900f;
        [Tooltip("Space between item icons.")]
        [SerializeField] float itemGap = 18f;
        [SerializeField] RectTransform knucklesIcon;
        [SerializeField] RectTransform skateboardIcon;
        [SerializeField] RectTransform cheeseIcon;
        [Tooltip("\"×N\" after the cheese.")]
        [SerializeField] DrawnText cheeseCount;
        [Tooltip("Shown when no item is carried.")]
        [SerializeField] DrawnText none;

        Health heroHealth;
        PlayerPunch punch;
        readonly List<RectTransform> shown = new List<RectTransform>();

        void OnEnable()
        {
            var hero = FindAnyObjectByType<PlayerMovement>();
            if (hero != null)
            {
                heroHealth = hero.GetComponent<Health>();
                punch = hero.GetComponent<PlayerPunch>();
                heroHealth.Changed += Refresh;
            }
            GameSession.ItemsChanged += Refresh;
            Refresh();
        }

        void OnDisable()
        {
            if (heroHealth != null)
                heroHealth.Changed -= Refresh;
            GameSession.ItemsChanged -= Refresh;
        }

        void Refresh()
        {
            attackValue.SetText(punch != null ? punch.Damage.ToString() : "1");
            healthValue.SetText(heroHealth != null ? $"{heroHealth.Current}/{heroHealth.Max}" : "-");

            knucklesIcon.gameObject.SetActive(GameSession.HasKnuckles);
            skateboardIcon.gameObject.SetActive(GameSession.HasSkateboard);
            bool cheese = GameSession.Cheese > 0;
            cheeseIcon.gameObject.SetActive(cheese);
            cheeseCount.gameObject.SetActive(cheese);
            if (cheese)
                cheeseCount.SetText("x" + GameSession.Cheese);
            bool any = GameSession.HasKnuckles || GameSession.HasSkateboard || cheese;
            none.gameObject.SetActive(!any);

            // Side by side from itemsLeft, only those carried.
            shown.Clear();
            if (GameSession.HasKnuckles) shown.Add(knucklesIcon);
            if (GameSession.HasSkateboard) shown.Add(skateboardIcon);
            if (cheese) shown.Add(cheeseIcon);
            float x = itemsLeft;
            foreach (RectTransform icon in shown)
            {
                icon.anchoredPosition = new Vector2(x + icon.sizeDelta.x * 0.5f, icon.anchoredPosition.y);
                x += icon.sizeDelta.x + itemGap;
            }
            if (cheese)
            {
                var count = (RectTransform)cheeseCount.transform;
                count.anchoredPosition = new Vector2(x - itemGap * 0.5f, count.anchoredPosition.y);
            }
        }
    }
}
