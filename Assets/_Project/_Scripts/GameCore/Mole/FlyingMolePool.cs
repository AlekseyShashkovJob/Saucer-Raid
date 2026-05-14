using System.Collections.Generic;
using UnityEngine;

namespace GameCore.Mole
{
    public class FlyingMolePool : MonoBehaviour
    {
        [SerializeField] private FlyingMole _flyingMolePrefab;
        [SerializeField] private RectTransform _flyingParent;
        [SerializeField] private int _poolSize = 3;

        private readonly List<FlyingMole> _pool = new();

        public void Init()
        {
            if (_pool.Count > 0)
            {
                foreach (var m in _pool) Destroy(m.gameObject);
                _pool.Clear();
            }

            for (int i = 0; i < _poolSize; i++)
            {
                FlyingMole mole = Instantiate(_flyingMolePrefab, _flyingParent);
                mole.Init(_flyingParent);
                mole.gameObject.SetActive(true);
                mole.Hide();
                mole.OnFlyingMoleHidden = ReturnMole;
                _pool.Add(mole);
            }
        }

        public FlyingMole GetFreeMole()
        {
            foreach (var m in _pool)
            {
                if (m.IsHidden()) return m;
            }
            return null;
        }

        private void ReturnMole(FlyingMole mole)
        {
            mole.Hide();
        }
    }
}