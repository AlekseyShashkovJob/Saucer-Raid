using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GameCore.Mole
{
    public class MoleFieldConstructor : MonoBehaviour
    {
        [SerializeField] private RectTransform _fieldParent;
        [SerializeField] private MolePool _molePool;
        [SerializeField] private Sprite _frontHoleSprite;
        [SerializeField] private Sprite _backHoleSprite;

        [Header("Grid")]
        [SerializeField] private Vector2Int _gridSize = new Vector2Int(3, 3);

        [Header("Random Y Offset")]
        [Tooltip("Доля высоты ячейки, в пределах которой крот смещается по Y (0..0.5)")]
        [Range(0f, 0.45f)]
        [SerializeField] private float _randomOffsetRatio = 0.35f;

        [Header("Scale")]
        [SerializeField] private float _imageScaleX = 1.25f;
        [SerializeField] private float _imageScaleY = 1.25f;

        private readonly List<GameObject> _createdHoles = new();

        public void BuildField()
        {
            ClearField();

            int count = _gridSize.x * _gridSize.y;
            _molePool.Init(count);

            // Размер всего поля
            float fieldWidth = _fieldParent.rect.width;
            float fieldHeight = _fieldParent.rect.height;

            // Размер одной ячейки
            float cellWidth = fieldWidth / _gridSize.x;
            float cellHeight = fieldHeight / _gridSize.y;

            // Максимальное смещение по Y внутри ячейки
            float maxYOffset = cellHeight * _randomOffsetRatio;

            Vector2 scale = new Vector2(_imageScaleX, _imageScaleY);
            var moles = _molePool.GetAllMoles();

            // Сортировка: сначала верхние строки (рисуются позади)
            int idx = 0;
            for (int y = _gridSize.y - 1; y >= 0; y--)
            {
                for (int x = 0; x < _gridSize.x; x++)
                {
                    // Центр ячейки (относительно центра fieldParent)
                    float centerX = -fieldWidth / 2f + cellWidth * (x + 0.5f);
                    float centerY = -fieldHeight / 2f + cellHeight * (y + 0.5f);

                    // Случайное смещение по Y
                    float randomY = Random.Range(-maxYOffset, maxYOffset);

                    Vector2 pos = new Vector2(centerX, centerY + randomY);

                    Mole mole = moles[idx];

                    // ===== Root =====
                    GameObject holeRoot = new GameObject($"Hole_{idx}_[{x},{y}]", typeof(RectTransform));
                    var rootRect = holeRoot.GetComponent<RectTransform>();
                    holeRoot.transform.SetParent(_fieldParent, false);
                    rootRect.anchorMin = rootRect.anchorMax = new Vector2(0.5f, 0.5f);
                    rootRect.pivot = new Vector2(0.5f, 0.5f);
                    rootRect.anchoredPosition = pos;
                    rootRect.localScale = Vector3.one;

                    _createdHoles.Add(holeRoot);

                    // ===== Back Hole =====
                    GameObject backGo = new GameObject($"HoleBack_{idx}", typeof(RectTransform), typeof(Image));
                    backGo.transform.SetParent(holeRoot.transform, false);
                    var backImg = backGo.GetComponent<Image>();
                    backImg.sprite = _backHoleSprite;
                    backImg.SetNativeSize();
                    backImg.raycastTarget = false;
                    var backRect = backGo.GetComponent<RectTransform>();
                    backRect.anchoredPosition = Vector2.zero;
                    backRect.sizeDelta = Vector2.Scale(backRect.sizeDelta, scale);

                    // ===== Mole =====
                    mole.transform.SetParent(holeRoot.transform, false);
                    var moleRect = mole.GetComponent<RectTransform>();
                    moleRect.anchorMin = moleRect.anchorMax = new Vector2(0.5f, 0.5f);
                    moleRect.pivot = new Vector2(0.5f, 0.5f);
                    moleRect.anchoredPosition = Vector2.zero;
                    moleRect.localScale = Vector3.one;
                    moleRect.sizeDelta = Vector2.Scale(moleRect.sizeDelta, scale);

                    // ===== Front Hole =====
                    GameObject frontGo = new GameObject($"HoleFront_{idx}", typeof(RectTransform), typeof(Image));
                    frontGo.transform.SetParent(holeRoot.transform, false);
                    var frontImg = frontGo.GetComponent<Image>();
                    frontImg.sprite = _frontHoleSprite;
                    frontImg.SetNativeSize();
                    frontImg.raycastTarget = false;
                    var frontRect = frontGo.GetComponent<RectTransform>();
                    frontRect.anchoredPosition = Vector2.zero;
                    frontRect.sizeDelta = Vector2.Scale(frontRect.sizeDelta, scale);

                    mole.HideOnlyMole();
                    mole.OnMoleHidden = (m) => _molePool.ReturnMole(m);

                    idx++;
                }
            }
        }

        public void ClearField()
        {
            foreach (var hole in _createdHoles)
            {
                if (hole != null) Destroy(hole);
            }
            _createdHoles.Clear();
        }
    }
}