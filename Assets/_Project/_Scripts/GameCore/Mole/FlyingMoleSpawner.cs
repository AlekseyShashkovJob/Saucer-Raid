using System.Collections;
using UnityEngine;

namespace GameCore.Mole
{
    public class FlyingMoleSpawner : MonoBehaviour
    {
        [SerializeField] private FlyingMolePool _flyingPool;
        [SerializeField] private RectTransform _fieldParent;

        [Header("Y Positions (above/below static field)")]
        [SerializeField] private float _topY = 750f;
        [SerializeField] private float _bottomY = -750f;

        // Скорость полёта (пикселей в секунду)
        private const float _easySpeed = 400f;
        private const float _mediumSpeed = 650f;
        private const float _hardSpeed = 900f;

        // Интервал спавна
        private const float _easyInterval = 3.5f;
        private const float _mediumInterval = 2.5f;
        private const float _hardInterval = 1.5f;

        private Coroutine _spawnRoutine;

        public void Init()
        {
            _flyingPool.Init();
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
                SpawnFlyingMole();
            }
        }

        private void SpawnFlyingMole()
        {
            FlyingMole mole = _flyingPool.GetFreeMole();
            if (mole == null) return;

            bool moveRight = Random.value > 0.5f;
            bool spawnTop = Random.value > 0.5f;
            float yPos = spawnTop ? _topY : _bottomY;

            mole.StartFlight(GetSpeed(), yPos, moveRight);
        }

        private float GetSpeed()
        {
            switch (Core.GameManager.Instance.CurrentDifficulty)
            {
                case Core.GameDifficulty.Medium: return _mediumSpeed;
                case Core.GameDifficulty.Hard: return _hardSpeed;
                default: return _easySpeed;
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