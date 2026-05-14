using System.Collections.Generic;
using UnityEngine;

namespace GameCore.Mole
{
    public class PeekingMolePool : MonoBehaviour
    {
        [SerializeField] private PeekingMole _peekingMolePrefab;
        [SerializeField] private RectTransform _parent;
        [SerializeField] private int _poolSize = 4;

        private readonly List<PeekingMole> _pool = new();

        public void Init()
        {
            if (_pool.Count > 0)
            {
                foreach (var m in _pool) Destroy(m.gameObject);
                _pool.Clear();
            }

            for (int i = 0; i < _poolSize; i++)
            {
                PeekingMole mole = Instantiate(_peekingMolePrefab, _parent);
                mole.gameObject.SetActive(true);
                mole.Hide();
                mole.OnPeekingMoleHidden = ReturnMole;
                _pool.Add(mole);
            }
        }

        public PeekingMole GetFreeMole()
        {
            foreach (var m in _pool)
            {
                if (m.IsHidden()) return m;
            }
            return null;
        }

        private void ReturnMole(PeekingMole mole)
        {
            mole.Hide();
        }
    }
}