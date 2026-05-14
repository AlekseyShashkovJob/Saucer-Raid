using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace GameCore.Mole
{
    public class PeekingMole : MonoBehaviour, IPointerClickHandler
    {
        public enum PeekingState { Hidden, Emerging, Idle, Returning, Hit }
        public System.Action<PeekingMole> OnPeekingMoleHidden;

        [Header("Sprites")]
        [SerializeField] private Sprite[] _emergeSprites; // 3 кадра появления
        [SerializeField] private Sprite[] _hitSprites;
        [SerializeField] private Image _moleImage;

        private const float _hitAnimTime = 0.25f;
        private PeekingState _state = PeekingState.Hidden;
        private Coroutine _routine;
        private bool _alreadyHit = false;
        private bool _canBeHit = false;
        private bool _isRightSide = false;

        private RectTransform _rectTransform;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Appear(float emergeSpeed, float idleTime, float returnSpeed, bool rightSide, float yPosition, float screenHalfWidth)
        {
            if (_routine != null) StopCoroutine(_routine);

            _alreadyHit = false;
            _canBeHit = false;
            _isRightSide = rightSide;
            _state = PeekingState.Emerging;
            _moleImage.enabled = true;

            _rectTransform.pivot = new Vector2(0.5f, 0.5f);

            float moleHalfWidth = _rectTransform.rect.width / 2f;
            float xPos = rightSide ? screenHalfWidth - moleHalfWidth + 200f : -screenHalfWidth + moleHalfWidth - 200f;
            _rectTransform.anchoredPosition = new Vector2(xPos, yPosition);

            Vector3 scale = _rectTransform.localScale;
            scale.x = rightSide ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
            _rectTransform.localScale = scale;

            _routine = StartCoroutine(PeekRoutine(emergeSpeed, idleTime, returnSpeed));
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Hit();
        }

        public bool IsHidden() => _state == PeekingState.Hidden;

        public void Hide()
        {
            _moleImage.enabled = false;
            _state = PeekingState.Hidden;
        }

        private void Hit()
        {
            if (!_canBeHit || _state != PeekingState.Idle || _alreadyHit) return;

            _canBeHit = false;
            _alreadyHit = true;
            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(HitAnimation());

            HitCrosshair.Instance?.ShowAt(transform.position);
            Misc.Services.VibroManager.Vibrate();
        }

        private IEnumerator PeekRoutine(float emergeSpeed, float idleTime, float returnSpeed)
        {
            _state = PeekingState.Emerging;
            _canBeHit = false;

            for (int i = 0; i < _emergeSprites.Length; i++)
            {
                _moleImage.sprite = _emergeSprites[i];
                yield return new WaitForSeconds(emergeSpeed / _emergeSprites.Length);
            }

            _state = PeekingState.Idle;
            _canBeHit = true;

            yield return new WaitForSeconds(idleTime);

            if (!_alreadyHit)
            {
                _state = PeekingState.Returning;
                _canBeHit = false;

                for (int i = _emergeSprites.Length - 1; i >= 0; i--)
                {
                    _moleImage.sprite = _emergeSprites[i];
                    yield return new WaitForSeconds(returnSpeed / _emergeSprites.Length);
                }

                Hide();
                OnPeekingMoleHidden?.Invoke(this);
            }
        }

        private IEnumerator HitAnimation()
        {
            _state = PeekingState.Hit;

            for (int i = 0; i < _hitSprites.Length; i++)
            {
                _moleImage.sprite = _hitSprites[i];
                yield return new WaitForSeconds(_hitAnimTime / _hitSprites.Length);
            }

            Hide();
            OnPeekingMoleHidden?.Invoke(this);
            Core.GameManager.Instance.AddScore(1);
        }
    }
}