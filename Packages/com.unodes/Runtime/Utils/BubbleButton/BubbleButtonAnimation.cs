using NaughtyAttributes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UNodes
{
    [RequireComponent(typeof(Button))]
    public class BubbleButtonAnimation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private enum State { Idle, Hovered, Clicking } 


        [SerializeField, Expandable] private BubbleButtonAnimationPreset _preset;

        [HideIf(nameof(UsePreset)), Space, SerializeField] private AudioUnit _clickSound;
        [HideIf(nameof(UsePreset)), SerializeField] private AudioUnit _pointerEnterSound;
        [HideIf(nameof(UsePreset)), SerializeField] private AudioUnit _pointerExitSound;

        [HideIf(nameof(UsePreset)), Space, SerializeField] private float _hoverScale;
        [HideIf(nameof(UsePreset)), SerializeField] private float _hoverDuration;

        [HideIf(nameof(UsePreset)), Space, SerializeField] private float _clickScale;
        [HideIf(nameof(UsePreset)), SerializeField] private float _clickDuration;

        private Button _button;
        private CanvasGroup _buttonCanvasGroup;

        private State _currentState;
        private float _stateProgress;
        private float _fromScaleState;
        private bool _isHovered = false;


        private bool UsePreset => _preset != null;


        private AudioUnit ClickSound => UsePreset ? _preset.ClickSound : _clickSound;
        private AudioUnit PointerEnterSound => UsePreset ? _preset.PointerEnterSound : _pointerEnterSound;
        private AudioUnit PointerExitSound => UsePreset ? _preset.PointerExitSound : _pointerExitSound;
        private float HoverScale => UsePreset ? _preset.HoverScale : _hoverScale;
        private float HoverDuration => UsePreset ? _preset.HoverDuration : _hoverDuration;
        private float ClickScale => UsePreset ? _preset.ClickScale : _clickScale;
        private float ClickDuration => UsePreset ? _preset.ClickDuration : _clickDuration;

        private void OnEnable()
        {
            transform.localScale = Vector3.one;
            _currentState = State.Idle;
            _fromScaleState = 1f;
            _stateProgress = 1f;
            _isHovered = false;
        }


        private void Start()
        {
            if (TryGetComponent(out _buttonCanvasGroup))
                Debug.LogWarning($"[BubbleButtonAnimation] Canvas group on button \"{name}\" already exists!");

            else _buttonCanvasGroup = gameObject.AddComponent<CanvasGroup>();

            _button = GetComponent<Button>();
            _button.onClick.AddListener(OnButtonClick);
        }

        void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
        {
            if (!_button.interactable) return;

            PointerEnterSound?.Play();
            _isHovered = true;

            if (_currentState == State.Idle)
                SetState(State.Hovered);
        }

        void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
        {
            if (!_button.interactable) return;

            PointerExitSound?.Play();
            _isHovered = false;

            if (_currentState == State.Hovered)
                SetState(State.Idle);
        }


        private void OnButtonClick()
        {
            ClickSound?.Play();
            SetState(State.Clicking);
        }


        private void Update()
        {
            if (!_button.interactable) _isHovered = false;

            if (_stateProgress < 1f)
            {
                switch (_currentState)
                {
                    case State.Idle:
                        _stateProgress += Time.unscaledDeltaTime / HoverDuration;
                        SetButtonScale(Mathf.Lerp(_fromScaleState, 1f, EaseOutQuad(_stateProgress)));
                        break;

                    case State.Hovered:
                        _stateProgress += Time.unscaledDeltaTime / HoverDuration;
                        SetButtonScale(Mathf.Lerp(_fromScaleState, HoverScale, EaseOutQuad(_stateProgress)));
                        break;

                    case State.Clicking:
                        _stateProgress += Time.unscaledDeltaTime / ClickDuration;
                        SetButtonScale(GetClickScaleByProgress(_stateProgress));

                        if (_stateProgress >= 1f)
                        {
                            if (_isHovered) SetState(State.Hovered);
                            else SetState(State.Idle);
                        }

                        break;
                }
            }
        }



        private float GetClickScaleByProgress(float progress)
        {
            if (progress <= 0.5f)
            {
                float localProgress = progress * 2f;
                return Mathf.Lerp(_fromScaleState, ClickScale, EaseOutQuad(localProgress));
            }
            else
            {
                float toScale = _isHovered ? HoverScale : 1f;
                float localProgress = (progress - 0.5f) * 2f;
                return Mathf.Lerp(ClickScale, toScale, EaseInQuad(localProgress));
            }
        }


        private float EaseInQuad(float t) => t * t;
        private float EaseOutQuad(float t) => t * (2f - t);



        private void SetState(State state)
        {
            _currentState = state;
            _fromScaleState = transform.localScale.x;
            _stateProgress = 0f;

            _buttonCanvasGroup.interactable = state != State.Clicking;
        }


        private void SetButtonScale(float value) => transform.localScale = Vector3.one * value;



    }
}
