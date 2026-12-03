using DeepDelve.Battle;
using DeepDelve.Run;
using UnityEngine;
using UnityEngine.UI;

namespace DeepDelve.UI
{
    /// <summary>Swaps the full-screen background whenever a new stage's battle starts.</summary>
    [RequireComponent(typeof(Image))]
    public class StageBackground : MonoBehaviour
    {
        [SerializeField] private GameController game;

        private Image image;

        private void Awake()
        {
            image = GetComponent<Image>();
            game.Run.BattleStarted += Show;
        }

        private void OnDestroy() => game.Run.BattleStarted -= Show;

        private void Show(BattleStateMachine battle)
        {
            Sprite background = battle.Enemy.Data.Background;
            image.sprite = background;
            image.enabled = background != null; // no art assigned: show the camera colour instead
        }
    }
}
