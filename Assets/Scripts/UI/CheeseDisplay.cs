using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// The cheese carried, under the lives count: the drawn cheese and "× N" (the lives screen's
    /// digits). Hidden with none. It pops when the count changes and shakes when Eat does nothing.
    /// </summary>
    public class CheeseDisplay : MonoBehaviour
    {
        [Tooltip("The icon and count, hidden while no cheese is carried.")]
        [SerializeField] GameObject group;
        [SerializeField] Image digit;
        [Tooltip("Drawn numbers: element 0 is 1, element 1 is 2, and so on.")]
        [SerializeField] Sprite[] numbers;
        [SerializeField] float popTime = 0.25f;
        [SerializeField] float shakeTime = 0.3f;

        int shown = -1;
        Vector3 home;

        void Awake() => home = group.transform.localPosition;

        void OnEnable()
        {
            GameSession.ItemsChanged += Refresh;
            CheeseEater.Refused += Shake;
            Refresh();
        }

        void OnDisable()
        {
            GameSession.ItemsChanged -= Refresh;
            CheeseEater.Refused -= Shake;
        }

        void Refresh()
        {
            int count = GameSession.Cheese;
            group.SetActive(count > 0);
            if (count > 0 && count <= numbers.Length)
                digit.sprite = numbers[count - 1];
            if (shown >= 0 && count != shown && isActiveAndEnabled && group.activeSelf)
                StartCoroutine(Pop());
            shown = count;
        }

        void Shake()
        {
            if (group.activeSelf && isActiveAndEnabled)
                StartCoroutine(ShakeRoutine());
        }

        IEnumerator Pop()
        {
            for (float t = 0f; t < popTime; t += Time.unscaledDeltaTime)
            {
                float k = t / popTime;
                group.transform.localScale = Vector3.one * (1f + Mathf.Sin(k * Mathf.PI) * 0.35f);
                yield return null;
            }
            group.transform.localScale = Vector3.one;
        }

        IEnumerator ShakeRoutine()
        {
            for (float t = 0f; t < shakeTime; t += Time.unscaledDeltaTime)
            {
                float strength = 1f - t / shakeTime;
                group.transform.localPosition = home + new Vector3(Mathf.Sin(t * 70f) * 8f * strength, 0f, 0f);
                yield return null;
            }
            group.transform.localPosition = home;
        }
    }
}
