using UnityEngine;

namespace DeepDelve.Run
{
    /// <summary>
    /// The scene's entry point: creates the <see cref="RunManager"/> from the config and starts the
    /// first run. UI scripts subscribe to <see cref="Run"/> in their Awake.
    /// </summary>
    [DefaultExecutionOrder(-100)] // this Awake runs first, so Run exists when the UI subscribes
    public class GameController : MonoBehaviour
    {
        [SerializeField] private RunConfig config;

        public RunManager Run { get; private set; }

        private void Awake() => Run = new RunManager(config, new System.Random());

        // Start runs after every Awake in the scene, so all views are already subscribed.
        private void Start() => Run.StartNewRun();
    }
}
