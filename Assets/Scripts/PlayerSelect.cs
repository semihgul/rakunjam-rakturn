using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerSelect : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{

    public Outline outline;
    [Header("Character Type vvvv bunu kesin doldur")]
    [SerializeField] public enumCharacterType enumCharacterTypeWillSelect;
    void Start()
    {
        outline = GetComponent<Outline>();
        outline.enabled = false;

    }
    public void OnPointerClick(PointerEventData eventData)
    {

        EvntManager.TriggerEvent("CharacterChoosed", enumCharacterTypeWillSelect);

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        outline.enabled = true;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        outline.enabled = false;
    }

}