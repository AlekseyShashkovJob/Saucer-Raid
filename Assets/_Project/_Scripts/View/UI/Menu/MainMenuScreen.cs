using UnityEngine;
using View.Button;

namespace View.UI.Menu
{
    public class MainMenuScreen : UIScreen
    {
        [SerializeField] private UIScreen _difficultyScreen;
        [SerializeField] private UIScreen _optionsScreen;
        [SerializeField] private UIScreen _privacyScreen;
        [SerializeField] private UIScreen _leaderboardScreen;

        [SerializeField] private Misc.SceneManagment.SceneLoader _sceneLoader;

        [Space, Header("Buttons")]
        [SerializeField] private CustomButton _startGame;
        [SerializeField] private CustomButton _settings;
        [SerializeField] private CustomButton _privacy;
        [SerializeField] private CustomButton _leaderboard;

        private void OnEnable()
        {
            _startGame.AddListener(OpenDifficulty);
            _settings.AddListener(OpenOptions);
            _privacy.AddListener(OpenPrivacy);
            _leaderboard.AddListener(OpenLeaderboard);
        }

        private void OnDisable()
        {
            _startGame.RemoveListener(OpenDifficulty);
            _settings.RemoveListener(OpenOptions);
            _privacy.RemoveListener(OpenPrivacy);
            _leaderboard.RemoveListener(OpenLeaderboard);
        }

        private void OpenDifficulty() => _difficultyScreen.StartScreen();
        private void OpenOptions() => _optionsScreen.StartScreen();
        private void OpenPrivacy() => _privacyScreen.StartScreen();
        private void OpenLeaderboard() => _leaderboardScreen.StartScreen();
    }
}