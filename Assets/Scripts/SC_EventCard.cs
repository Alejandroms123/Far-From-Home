using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SC_EventCard : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("References")]
    [SerializeField] private RectTransform _card;
    [SerializeField] private Canvas _canvas;

    [Header("Event UI")]
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private Image _image;
    [SerializeField] private Image _background;

    [Header("Consequence Panel")]
    [SerializeField] private GameObject _consequencePanel;
    [SerializeField] private RectTransform _consequencePanelRect;
    [SerializeField] private CanvasGroup _consequenceCanvasGroup;
    [SerializeField] private TMP_Text _choiceText;
    [SerializeField] private TMP_Text _consequenceText;

    [Header("Scale")]
    [SerializeField] private float _hoverScale = 1.03f;
    [SerializeField] private float _grabScale = 1.10f;
    [SerializeField] private float _scaleDuration = 0.15f;

    [Header("Movement")]
    [SerializeField] private float _rotationAmount = 12f;
    [SerializeField] private float _dragThreshold = 200f;
    [SerializeField] private float _previewThreshold = 10f;

    [Header("Animations")]
    [SerializeField] private float _returnDuration = 0.25f;
    [SerializeField] private float _exitDuration = 0.35f;

    [Header("Entry Animation")]
    [SerializeField] private float _entryDuration = 0.5f;
    [SerializeField] private float _entryRotation = 8f;
    [SerializeField] private float _entryScaleX = -1f;

    [Header("Audio")]
    [SerializeField] private AudioSource _entryAudioSource;
    [SerializeField] private AudioSource _exitAudioSource;

    public SC_EventData CurrentEvent { get; private set; }

    private Action<bool> _onDecision;

    private Vector2 _initialPosition;
    private Vector3 _initialScale;

    private Vector2 _imageInitialPosition;
    private Vector2 _imageInitialSize;

    private float _dragStartPointerX;
    private float _dragStartCardX;

    private bool _isPointerOver;
    private bool _isPressed;
    private bool _isDragging;
    private bool _isLocked;

    private bool _exitSoundPlayed;

    private Coroutine _animationCoroutine;
    private Coroutine _scaleCoroutine;

    private void Awake()
    {
        _initialPosition = _card.anchoredPosition;
        _initialScale = _card.localScale;

        _imageInitialPosition = _image.rectTransform.anchoredPosition;
        _imageInitialSize = _image.rectTransform.sizeDelta;

        _consequencePanel.SetActive(false);
        _consequenceCanvasGroup.alpha = 0f;

        ConfigureAudio(_entryAudioSource);
        ConfigureAudio(_exitAudioSource);
    }

    private void ConfigureAudio(AudioSource audioSource)
    {
        if (audioSource == null)
            return;

        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    public void Show(SC_EventData eventData, Action<bool> onDecision)
    {
        CurrentEvent = eventData;
        _onDecision = onDecision;

        _isPointerOver = false;
        _isPressed = false;
        _isDragging = false;
        _isLocked = true;

        _exitSoundPlayed = false;

        if (_scaleCoroutine != null)
            StopCoroutine(_scaleCoroutine);

        if (_animationCoroutine != null)
            StopCoroutine(_animationCoroutine);

        _card.anchoredPosition = _initialPosition;
        _card.localScale = _initialScale;
        _card.localRotation = Quaternion.identity;

        _consequencePanelRect.localRotation = Quaternion.identity;
        _consequenceCanvasGroup.alpha = 0f;
        _consequencePanel.SetActive(false);

        _titleText.text = eventData.Title;
        _descriptionText.text = eventData.Description;

        ApplyAppearance(eventData);

        _animationCoroutine = StartCoroutine(EnterCard());
    }

    private void ApplyAppearance(SC_EventData eventData)
    {
        _titleText.color = eventData.TextColor;
        _descriptionText.color = eventData.TextColor;
        _choiceText.color = eventData.TextColor;
        _consequenceText.color = eventData.TextColor;

        _background.color = eventData.BackgroundColor;

        _image.sprite = eventData.Image;
        _image.enabled = eventData.Image != null;

        RectTransform imageRect = _image.rectTransform;

        Vector2 position = _imageInitialPosition;
        position.y += eventData.ImageYOffset;

        imageRect.anchoredPosition = position;

        Vector2 size = _imageInitialSize;

        if (eventData.ImageHeight > 0f)
            size.y = eventData.ImageHeight;

        imageRect.sizeDelta = size;
    }

    private IEnumerator EnterCard()
    {
        // Sonido común de entrada: Random Container.
        if (_entryAudioSource != null)
            _entryAudioSource.Play();

        // Sonido específico del evento.
        if (CurrentEvent != null &&
            CurrentEvent.EntrySound != null &&
            _entryAudioSource != null)
        {
            _entryAudioSource.PlayOneShot(CurrentEvent.EntrySound);
        }

        RectTransform parentRect = _card.parent as RectTransform;

        Vector2 startPosition = new Vector2(
            _initialPosition.x,
            -parentRect.rect.height * parentRect.pivot.y
            - _card.rect.height / 2f
        );

        Vector3 startScale = new Vector3(
            _initialScale.x * _entryScaleX,
            _initialScale.y,
            _initialScale.z
        );

        Quaternion startRotation = Quaternion.Euler(
            0f,
            0f,
            -_entryRotation
        );

        _card.anchoredPosition = startPosition;
        _card.localScale = startScale;
        _card.localRotation = startRotation;

        float elapsed = 0f;

        while (elapsed < _entryDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / _entryDuration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            _card.anchoredPosition = Vector2.Lerp(
                startPosition,
                _initialPosition,
                smoothT
            );

            _card.localScale = Vector3.Lerp(
                startScale,
                _initialScale,
                smoothT
            );

            _card.localRotation = Quaternion.Slerp(
                startRotation,
                Quaternion.identity,
                smoothT
            );

            yield return null;
        }

        _card.anchoredPosition = _initialPosition;
        _card.localScale = _initialScale;
        _card.localRotation = Quaternion.identity;

        _isLocked = false;
        _animationCoroutine = null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isPointerOver = true;

        if (!_isPressed && !_isLocked)
            UpdateScale();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isPointerOver = false;

        if (!_isPressed && !_isLocked)
            UpdateScale();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_isLocked)
            return;

        _isPressed = true;
        UpdateScale();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isPressed = false;

        if (!_isDragging && !_isLocked)
            UpdateScale();
    }

    private void UpdateScale()
    {
        float scale = 1f;

        if (_isPressed)
            scale = _grabScale;
        else if (_isPointerOver)
            scale = _hoverScale;

        if (_scaleCoroutine != null)
            StopCoroutine(_scaleCoroutine);

        _scaleCoroutine = StartCoroutine(
            AnimateScale(_initialScale * scale, _scaleDuration)
        );
    }

    private void UpdateConsequenceRotation()
    {
        _consequencePanelRect.localRotation =
            Quaternion.Inverse(_card.localRotation);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!_isPressed || _isLocked)
            return;

        _isDragging = true;

        _dragStartPointerX = eventData.position.x;
        _dragStartCardX = _card.anchoredPosition.x;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!_isDragging || _isLocked)
            return;

        float deltaX = (eventData.position.x - _dragStartPointerX)
                       / _canvas.scaleFactor;

        float newX = _dragStartCardX + deltaX;

        _card.anchoredPosition = new Vector2(
            newX,
            _initialPosition.y
        );

        float normalizedX = Mathf.Clamp(
            newX / _dragThreshold,
            -1f,
            1f
        );

        float rotation = -normalizedX * _rotationAmount;

        _card.localRotation = Quaternion.Euler(0f, 0f, rotation);

        UpdateConsequenceRotation();
        UpdateConsequence(newX);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!_isDragging || _isLocked)
            return;

        _isDragging = false;
        _isPressed = false;

        float distance = _card.anchoredPosition.x;

        if (Mathf.Abs(distance) >= _dragThreshold)
        {
            bool left = distance < 0f;

            _isLocked = true;

            _animationCoroutine = StartCoroutine(ExitCard(left));
        }
        else
        {
            UpdateScale();

            _animationCoroutine = StartCoroutine(ReturnToCenter());
        }
    }

    private void UpdateConsequence(float positionX)
    {
        float distance = Mathf.Abs(positionX);

        if (distance < _previewThreshold)
        {
            _consequenceCanvasGroup.alpha = 0f;
            _consequencePanel.SetActive(false);
            return;
        }

        _consequencePanel.SetActive(true);

        bool left = positionX < 0f;

        EventChoice choice = left
            ? CurrentEvent.Left
            : CurrentEvent.Right;

        _choiceText.text = choice.Text;
        _consequenceText.text = "";

        float alpha = Mathf.InverseLerp(
            _previewThreshold,
            _dragThreshold,
            distance
        );

        _consequenceCanvasGroup.alpha = alpha;
    }

    private IEnumerator ReturnToCenter()
    {
        Vector2 startPosition = _card.anchoredPosition;
        Quaternion startRotation = _card.localRotation;
        float startAlpha = _consequenceCanvasGroup.alpha;

        float elapsed = 0f;

        while (elapsed < _returnDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / _returnDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            _card.anchoredPosition = Vector2.Lerp(
                startPosition,
                _initialPosition,
                t
            );

            _card.localRotation = Quaternion.Slerp(
                startRotation,
                Quaternion.identity,
                t
            );

            _consequenceCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                0f,
                t
            );

            UpdateConsequenceRotation();

            yield return null;
        }

        _card.anchoredPosition = _initialPosition;
        _card.localRotation = Quaternion.identity;
        _consequencePanelRect.localRotation = Quaternion.identity;

        _consequenceCanvasGroup.alpha = 0f;
        _consequencePanel.SetActive(false);
    }

    private IEnumerator ExitCard(bool left)
    {
        if (!_exitSoundPlayed)
        {
            _exitSoundPlayed = true;

            // Sonido común de salida: Random Container.
            if (_exitAudioSource != null)
                _exitAudioSource.Play();

            // Sonidos específicos de la decisión.
            EventChoice choice = left
                ? CurrentEvent.Left
                : CurrentEvent.Right;

            PlayExitSounds(choice);
        }

        Vector2 startPosition = _card.anchoredPosition;
        Quaternion startRotation = _card.localRotation;

        float direction = left ? -1f : 1f;

        RectTransform parentRect = _card.parent as RectTransform;

        float exitDistance =
            parentRect.rect.width / 2f + _card.rect.width;

        Vector2 targetPosition = new Vector2(
            direction * exitDistance,
            _initialPosition.y
        );

        Quaternion targetRotation = Quaternion.Euler(
            0f,
            0f,
            direction * -_rotationAmount
        );

        float elapsed = 0f;

        while (elapsed < _exitDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / _exitDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            _card.anchoredPosition = Vector2.Lerp(
                startPosition,
                targetPosition,
                t
            );

            _card.localRotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                t
            );

            UpdateConsequenceRotation();

            yield return null;
        }

        _card.anchoredPosition = targetPosition;
        _card.localRotation = targetRotation;
        UpdateConsequenceRotation();

        _consequenceCanvasGroup.alpha = 0f;
        _consequencePanel.SetActive(false);

        _onDecision?.Invoke(left);
    }

    private void PlayExitSounds(EventChoice choice)
    {
        if (_exitAudioSource == null ||
            choice == null ||
            choice.ExitSounds == null ||
            choice.ExitSounds.Count == 0)
            return;

        foreach (AudioClip clip in choice.ExitSounds)
        {
            if (clip != null)
                _exitAudioSource.PlayOneShot(clip);
        }
    }

    private IEnumerator AnimateScale(Vector3 targetScale, float duration)
    {
        Vector3 startScale = _card.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = Mathf.SmoothStep(0f, 1f, t);

            _card.localScale = Vector3.Lerp(
                startScale,
                targetScale,
                t
            );

            yield return null;
        }

        _card.localScale = targetScale;
        _scaleCoroutine = null;
    }
}