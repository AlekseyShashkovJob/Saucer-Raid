using System.Collections;
using UnityEngine;

namespace GameCore.Mole
{
    public class PeekingMoleSpawner : MonoBehaviour
    {
        [SerializeField] private PeekingMolePool _peekingPool;
        [SerializeField] private RectTransform _screenRect;

        [Header("Y позиции для выглядывания")]
        [SerializeField] private float _minY = -600f;
        [SerializeField] private float _maxY = 600f;

        // Скорости анимации
        private const float _easyEmerge = 0.3f, _mediumEmerge = 0.2f, _hardEmerge = 0.12f;
        private const float _easyIdle = 1.0f, _mediumIdle = 0.7f, _hardIdle = 0.45f;
        private const float _easyReturn = 0.25f, _mediumReturn = 0.18f, _hardReturn = 0.1f;

        // Интервал спавна
        private const float _easyInterval = 3.0f;
        private const float _mediumInterval = 2.0f;
        private const float _hardInterval = 1.2f;

        private Coroutine _spawnRoutine;

        public void Init()
        {
            _peekingPool.Init();
        }

        public void StartSpawning()
        {
            if (_spawnRoutine != null) StopCoroutine(_spawnRoutine);
            _spawnRoutine = StartCoroutine(SpawnLoop());
        }

        public void StopSpawning()
        {
            if (_spawnRoutine != null)
            {
                StopCoroutine(_spawnRoutine);
                _spawnRoutine = null;
            }
        }

        private IEnumerator SpawnLoop()
        {
            while (true)
            {
                yield return new WaitForSeconds(GetInterval());
                SpawnPeekingMole();
            }
        }

        private void SpawnPeekingMole()
        {
            PeekingMole mole = _peekingPool.GetFreeMole();
            if (mole == null) return;

            bool rightSide = Random.value > 0.5f;
            float yPos = Random.Range(_minY, _maxY);
            float screenHalfWidth = _screenRect.rect.width / 2f;

            (float emerge, float idle, float ret) = GetAnimTimes();
            mole.Appear(emerge, idle, ret, rightSide, yPos, screenHalfWidth);
        }

        private (float, float, float) GetAnimTimes()
        {
            switch (Core.GameManager.Instance.CurrentDifficulty)
            {
                case Core.GameDifficulty.Medium: return (_mediumEmerge, _mediumIdle, _mediumReturn);
                case Core.GameDifficulty.Hard: return (_hardEmerge, _hardIdle, _hardReturn);
                default: return (_easyEmerge, _easyIdle, _easyReturn);
            }
        }

        private float GetInterval()
        {
            switch (Core.GameManager.Instance.CurrentDifficulty)
            {
                case Core.GameDifficulty.Medium: return _mediumInterval;
                case Core.GameDifficulty.Hard: return _hardInterval;
                default: return _easyInterval;
            }
        }
    }
}