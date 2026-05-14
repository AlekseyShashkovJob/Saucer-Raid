using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace GameCore.Mole
{
    public class HitCrosshair : MonoBehaviour
    {
        public static HitCrosshair Instance { get; private set; }

        [SerializeField] private Image _crosshairImage;
        [SerializeField] private float _displayTime = 0.3f;

        private RectTransform _rectTransform;
        private Coroutine _routine;

        private void Awake()
        {
            Instance = this;
            _rectTransform = GetComponent<RectTransform>();
            _crosshairImage.enabled = false;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void ShowAt(Vector3 worldPosition)
        {
            if (_routine != null) StopCoroutine(_routine);

            _rectTransform.position = worldPosition;
            _crosshairImage.enabled = true;
            _routine = StartCoroutine(HideAfterDelay());
        }

        private IEnumerator HideAfterDelay()
        {
            yield return new WaitForSeconds(_displayTime);
            _crosshairImage.enabled = false;
        }
    }
}