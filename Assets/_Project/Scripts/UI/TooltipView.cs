using TMPro;
using UnityEngine;

namespace DeepDelve.UI
{
    /// <summary>
    /// The single tooltip box. Static access lets card prefabs use it without a scene reference.
    /// Must be active in the scene so Awake can register it; it then hides itself.
    /// </summary>
    public class TooltipView : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;

        private static TooltipView instance;

        private void Awake()
        {
            instance = this;
            gameObject.SetActive(false);
        }

        public static void Show(string content)
        {
            instance.text.text = content;
            instance.gameObject.SetActive(true);
        }

        public static void Hide()
        {
            if (instance != null) // may already be destroyed when the scene closes
                instance.gameObject.SetActive(false);
        }
    }
}
