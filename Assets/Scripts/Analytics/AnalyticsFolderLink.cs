using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// The small "Playtest data" link in the title's corner: opens the folder with the run logs
    /// (RunLog), to copy them off a showcase laptop. Mouse only, so it's never in the way of the
    /// keyboard's menu navigation. Darkens while the mouse is over it.
    /// </summary>
    [RequireComponent(typeof(Text))]
    public class AnalyticsFolderLink : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] Color hoverColor = new Color(0.1f, 0.1f, 0.1f, 1f);

        Text label;
        Color normal;

        void Awake()
        {
            label = GetComponent<Text>();
            normal = label.color;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Sfx.Play(Sfx.Sound.Click);
            RunLog.OpenFolder();
        }

        public void OnPointerEnter(PointerEventData eventData) => label.color = hoverColor;
        public void OnPointerExit(PointerEventData eventData) => label.color = normal;
    }
}
