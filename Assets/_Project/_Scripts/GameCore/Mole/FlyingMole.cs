using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace GameCore.Mole
{
    public class FlyingMole : MonoBehaviour, IPointerClickHandler
    {
        public enum FlyingMoleState { Hidden, Flying, Hit }
        public System.Action<FlyingMole> OnFlyingMoleHidden;

        [Header("Sprites")]
        [SerializeField] private Sprite _flySprite;
        [SerializeField] private Sprite[] _hitSprites;
        [SerializeField] private Image _moleImage;

        private const float _hitAnimTime = 0.25f;
        private FlyingMoleState _state = FlyingMoleState.Hidden;
        private Coroutine _flyRoutine;
        private bool _alreadyHit = false;

        private RectTransform _rectTransform;
        private RectTransform _parentRect;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Init(RectTransform parentRect)
        {
            _parentRect = parentRect;
        }

        public void StartFlight(float speed, float yPosition, bool moveRight)
        {
            if (_flyRoutine != null) StopCoroutine(_flyRoutine);

            _alreadyHit = false;
            _state = FlyingMoleState.Flying;
            _moleImage.enabled = true;
            _moleImage.sprite = _flySprite;

            Vector3 scale = _rectTransform.localScale;
            scale.x = moveRight ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
            _rectTransform.localScale = scale;

            float halfWidth = _parentRect.rect.width / 2f + 150f;
            float startX = moveRight ? -halfWidth : halfWidth;
            float endX = moveRight ? halfWidth : -halfWidth;

            _rectTransform.anchoredPosition = new Vector2(startX, yPosition);

            _flyRoutine = StartCoroutine(FlyRoutine(startX, endX, yPosition, speed));
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Hit();
        }

        public bool IsHidden() => _state == FlyingMoleState.Hidden;

        public void Hide()
        {
            _moleImage.enabled = false;
            _state = FlyingMoleState.Hidden;
        }

        private void Hit()
        {
            if (_state != FlyingMoleState.Flying || _alreadyHit) return;

            _alreadyHit = true;
            if (_flyRoutine != null) StopCoroutine(_flyRoutine);
            _flyRoutine = StartCoroutine(HitAnimation());

            HitCrosshair.Instance?.ShowAt(transform.position);
            Misc.Services.VibroManager.Vibrate();
        }

        private IEnumerator FlyRoutine(float startX, float endX, float y, float speed)
        {
            float distance = Mathf.Abs(endX - startX);
            float duration = distance / speed;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float currentX = Mathf.Lerp(startX, endX, t);
                _rectTransform.anchoredPosition = new Vector2(currentX, y);
                yield return null;
            }

            // Долетел до конца — исчезает
            Hide();
            OnFlyingMoleHidden?.Invoke(this);
        }

        private IEnumerator HitAnimation()
        {
            _state = FlyingMoleState.Hit;

            for (int i = 0; i < _hitSprites.Length; i++)
            {
                _moleImage.sprite = _hitSprites[i];
                yield return new WaitForSeconds(_hitAnimTime / _hitSprites.Length);
            }

            Hide();
            OnFlyingMoleHidden?.Invoke(this);
            Core.GameManager.Instance.AddScore(1);
        }
    }
}