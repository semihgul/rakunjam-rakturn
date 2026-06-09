using UnityEngine;
using TMPro;

public class CardController : MonoBehaviour, IInteractable
{
    public SO_Card cardData;
    public int cardIndexInHand;

    [Header("UI Elements & 3D Visuals")]
    public TMP_Text cardNameText;
    
    [Header("3D Card Renderers")]
    public MeshRenderer frontRenderer;      // Kartın ön yüzünü çizen obje
    public MeshRenderer backRenderer;       // Kartın arka yüzünü çizen obje

    private Vector3 originalWorldPos;
    private Quaternion originalWorldRot;
    private bool isHovered = false;
    private bool isPlayed = false;
    private bool isSelected = false; // Targeting mode'da seçili kart
    private bool isPosInitialized = false;

    // Oynandığında kartın gideceği hedef
    private Vector3 playTargetPos;
    private Quaternion playTargetRot;

    private void Update()
    {
        if (!isPosInitialized)
        {
            originalWorldPos = transform.position;
            originalWorldRot = transform.rotation;
            isPosInitialized = true;
        }

        if (!isPlayed)
        {
            // Selected (targeting mode) veya hovered olunca biraz yukarı çıkar
            Vector3 targetPos;
            if (isSelected)
            {
                targetPos = originalWorldPos + transform.up * 0.06f; // Seçili kart daha fazla yukarı
            }
            else if (isHovered)
            {
                targetPos = originalWorldPos + transform.up * 0.03f;
            }
            else
            {
                targetPos = originalWorldPos;
            }
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 10f);
        }
        else
        {
            // Oynandığında DeckController pozisyonuna gider
            transform.position = Vector3.Lerp(transform.position, playTargetPos, Time.deltaTime * 8f);
            transform.rotation = Quaternion.Slerp(transform.rotation, playTargetRot, Time.deltaTime * 8f);
        }
    }

    public void SetupCard(SO_Card data, int index)
    {
        cardData = data;
        cardIndexInHand = index;

        if (data != null)
        {
            if (cardNameText != null)
            {
                cardNameText.text = data.cardName;
            }

            // Ön ve arka yüzlerin Texture ataması (URP ve Built-in destekli)
            ApplyTextureToRenderer(frontRenderer, data.cardFrontTexture);
            ApplyTextureToRenderer(backRenderer, data.cardBackTexture);
        }
    }

    private void ApplyTextureToRenderer(MeshRenderer renderer, Texture2D texture)
    {
        if (renderer != null && texture != null && renderer.material != null)
        {
            // Standart (Built-in) Shader için
            renderer.material.mainTexture = texture;
            
            // Universal Render Pipeline (URP) kullanıyorsanız ana doku genelde _BaseMap'tir.
            // Eğer URP kullanıyorsanız bu satır texture'ı değiştirmeyi sağlayacaktır.
            if (renderer.material.HasProperty("_BaseMap"))
            {
                renderer.material.SetTexture("_BaseMap", texture);
            }
        }
    }

    /// <summary>
    /// Kartın "home" pozisyonunu günceller (kalan kartlar yeniden konumlandırıldığında).
    /// Kart, Update'te bu yeni pozisyona doğru smooth lerp yapar.
    /// </summary>
    public void SetNewHomePosition(Vector3 newPos)
    {
        originalWorldPos = newPos;
    }

    /// <summary>
    /// Kartı oynandı olarak işaretle ve DeckController'a gönder.
    /// </summary>
    public void PlayToDeck(DeckController deck)
    {
        if (isPlayed) return;

        isPlayed = true;
        isSelected = false;
        isHovered = false;
        playTargetPos = deck.GetNextCardPosition();
        playTargetRot = deck.transform.rotation;
        deck.RegisterCard(gameObject);
    }

    /// <summary>
    /// Kartı "seçili" duruma getirir (targeting mode'dayken).
    /// </summary>
    public void SetSelected(bool selected)
    {
        isSelected = selected;
    }

    // ========== IInteractable Implementation ==========

    public void OnHoverEnter()
    {
        if (isPlayed) return;
        isHovered = true;
    }

    public void OnHoverExit()
    {
        if (isPlayed) return;
        isHovered = false;
    }

    public void OnClick()
    {
        if (isPlayed) return;

        BattleUIManager uiManager = FindAnyObjectByType<BattleUIManager>();
        if (uiManager != null)
        {
            uiManager.OnCardClicked(cardIndexInHand);
        }
    }
}
