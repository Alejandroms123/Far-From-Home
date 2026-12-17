using UnityEngine;
using UnityEngine.EventSystems;

public class SC_ButtonHoverSound : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private AudioSource _audioSource;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_audioSource != null)
            _audioSource.Play();
    }
}