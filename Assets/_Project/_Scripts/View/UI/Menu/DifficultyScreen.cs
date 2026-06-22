using UnityEngine;
using View.Button;

namespace View.UI.Menu
{
    public class DifficultyScreen : UIScreen
    {
        [SerializeField] private Misc.SceneManagment.SceneLoader _sceneLoader;

        [Space, Header("Buttons")]
        [SerializeField] private CustomButton _back;
        [SerializeField] private CustomButton _easy;
        [SerializeField] private CustomButton _medium;
        [SerializeField] private CustomButton _hard;

        private void OnEnable()
        {
            _back.AddListener(Back);
            _easy.AddListener(SelectEasy);
            _medium.AddListener(SelectMedium);
            _hard.AddListener(SelectHard);
        }

        private void OnDisable()
        {
            _back.RemoveListener(Back);
            _easy.RemoveListener(SelectEasy);
            _medium.RemoveListener(SelectMedium);
            _hard.RemoveListener(SelectHard);
        }

        private void Back()
        {
            CloseScreen();
        }

        private void SelectEasy() => StartWithDifficulty(GameCore.Core.GameDifficulty.Easy);
        private void SelectMedium() => StartWithDifficulty(GameCore.Core.GameDifficulty.Medium);
        private void SelectHard() => StartWithDifficulty(GameCore.Core.GameDifficulty.Hard);

        private void StartWithDifficulty(GameCore.Core.GameDifficulty difficulty)
        {
            GameCore.Core.GameSettings.SelectedDifficulty = difficulty;
            _sceneLoader.ChangeScene(Misc.Data.SceneConstants.GAME_SCENE);
            CloseScreenImmediate();
        }
    }
}