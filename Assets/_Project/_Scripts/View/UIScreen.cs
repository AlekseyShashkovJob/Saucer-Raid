using System.Collections;
using UnityEngine;

namespace View.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class UIScreen : MonoBehaviour
    {
        [Header("Animation")]
        [SerializeField] private float _duration = 0.3f;
        [SerializeField] private AnimationCurve _openCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] private AnimationCurve _closeCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
        [SerializeField] private bool _animateScale = true;
        [SerializeField] private bool _animateFade = true;

        private CanvasGroup _canvasGroup;
        private RectTransform _rectTransform;
        private Coroutine _currentAnimation;
        private bool _isAnimating;

        protected virtual void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            _rectTransform = GetComponent<RectTransform>();
        }

        public virtual void StartScreen()
        {
            gameObject.SetActive(true);
            SetInteractable(false);
            _isAnimating = true;

            PlayAnimation(_openCurve, () =>
            {
                _isAnimating = false;
                SetInteractable(true);
            });
        }

        public virtual void CloseScreen()
        {
            if (_isAnimating) return;

            _isAnimating = true;
            SetInteractable(false);

            PlayAnimation(_closeCurve, () =>
            {
                _isAnimating = false;
                gameObject.SetActive(false);
            });
        }

        public void CloseScreenImmediate()
        {
            if (_currentAnimation != null)
                StopCoroutine(_currentAnimation);

            _isAnimating = false;
            gameObject.SetActive(false);
        }

        private void PlayAnimation(AnimationCurve curve, System.Action callback)
        {
            if (_currentAnimation != null)
                StopCoroutine(_currentAnimation);

            _currentAnimation = StartCoroutine(AnimateRoutine(curve, callback));
        }

        private IEnumerator AnimateRoutine(AnimationCurve curve, System.Action callback)
        {
            float elapsed = 0f;
            ApplyValue(curve.Evaluate(0f));

            while (elapsed < _duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / _duration);
                ApplyValue(curve.Evaluate(t));
                yield return null;
            }

            ApplyValue(curve.Evaluate(1f));
            _currentAnimation = null;
            callback?.Invoke();
        }

        private void ApplyValue(float value)
        {
            if (_animateScale)
                _rectTransform.localScale = Vector3.one * value;

            if (_animateFade && _canvasGroup != null)
                _canvasGroup.alpha = value;
        }

        private void SetInteractable(bool value)
        {
            if (_canvasGroup == null) return;
            _canvasGroup.interactable = value;
            _canvasGroup.blocksRaycasts = value;
        }
    }
}