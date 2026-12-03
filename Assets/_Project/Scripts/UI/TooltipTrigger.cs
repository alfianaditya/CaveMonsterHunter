using DeepDelve.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DeepDelve.UI
{
    /// <summary>On hover, explains every rules term that appears in <c>source</c>.</summary>
    public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private TMP_Text source;

        private bool showing;

        // Editor-only Unity callback: fills the field when the component is added to a text object.
        private void Reset() => source = GetComponent<TMP_Text>();

        public void OnPointerEnter(PointerEventData eventData)
        {
            string explanation = RulesGlossary.ExplainTermsIn(source.text);
            if (explanation.Length == 0)
                return;

            showing = true;
            TooltipView.Show(explanation);
        }

        public void OnPointerExit(PointerEventData eventData) => HideIfShowing();

        // A hovered card can be destroyed by a hand rebuild, in which case no exit event arrives.
        private void OnDisable() => HideIfShowing();

        private void HideIfShowing()
        {
            if (!showing)
                return;
            showing = false;
            TooltipView.Hide();
        }
    }
}
