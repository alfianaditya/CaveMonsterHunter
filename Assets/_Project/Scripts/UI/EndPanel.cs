using DeepDelve.Run;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeepDelve.UI
{
    /// <summary>
    /// Victory/Defeat screen with the Mining Report and the New Run button.
    /// Must be active in the scene so Awake can subscribe; it then hides itself.
    /// </summary>
    public class EndPanel : MonoBehaviour
    {
        [SerializeField] private GameController game;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text reportText;
        [SerializeField] private Button newRunButton;

        private void Awake()
        {
            game.Run.RunEnded += Show;
            newRunButton.onClick.AddListener(StartNewRun);
            gameObject.SetActive(false);
        }

        private void OnDestroy() => game.Run.RunEnded -= Show;

        private void Show(bool won)
        {
            RunManager run = game.Run;
            titleText.text = won ? "You reached the Heart of the Mountain!" : "The mountain claims another miner...";
            reportText.text =
                "Mining Report\n\n" +
                $"Depth reached: {run.Depth}/{run.MaxDepth}\n" +
                $"Total damage dealt: {run.TotalDamageDealt}\n" +
                $"Cards added: {run.CardsAdded}";
            gameObject.SetActive(true);
        }

        private void StartNewRun()
        {
            gameObject.SetActive(false);
            game.Run.StartNewRun();
        }
    }
}
