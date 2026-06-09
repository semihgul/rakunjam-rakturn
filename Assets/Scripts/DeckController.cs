using UnityEngine;
using System.Collections.Generic;

public class DeckController : MonoBehaviour
{
    [Header("Stacking")]
    public float cardYOffset = 0.05f; // Her kart arasındaki dikey (Y) offset
    private void OnDrawGizmos()
    {

        Gizmos.color = new Color(1, 1, 1, 0.5f);
        Gizmos.DrawSphere(transform.position, 0.1f);
    }
    private List<GameObject> cardsInDeck = new List<GameObject>();

    /// <summary>
    /// Destenin şu anki kart sayısını döndürür.
    /// </summary>
    public int CardCount => cardsInDeck.Count;

    /// <summary>
    /// Yeni bir kart destenin üstüne eklenir. 
    /// Kartın hedef pozisyonunu ve parent'ını döndürür.
    /// </summary>
    public Vector3 GetNextCardPosition()
    {
        float yOffset = cardsInDeck.Count * cardYOffset;
        return transform.position + transform.up * yOffset;
    }

    /// <summary>
    /// Kartı desteye kaydeder.
    /// </summary>
    public void RegisterCard(GameObject card)
    {
        if (!cardsInDeck.Contains(card))
        {
            cardsInDeck.Add(card);
        }
    }

    /// <summary>
    /// Tüm kartları temizler (yeni tur başında).
    /// </summary>
    public void ClearDeck()
    {
        foreach (var card in cardsInDeck)
        {
            if (card != null) Destroy(card);
        }
        cardsInDeck.Clear();
    }
}
