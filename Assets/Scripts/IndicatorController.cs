using UnityEngine;
using System.Collections.Generic;

public class IndicatorController : MonoBehaviour
{
    [Header("References")]
    public TurnManager turnManager;

    [Header("Settings")]
    [Tooltip("Hedefe dönüş hızı (derece/saniye)")]
    public float rotationSpeed = 90f;

    [Tooltip("Sürekli Y ekseni dönüş hızı (estetik)")]
    public float idleSpinSpeed = 0f;

    private CharacterEntity currentTarget;

    void Start()
    {
        if (turnManager == null)
            turnManager = FindAnyObjectByType<TurnManager>();
    }

    void Update()
    {
        if (turnManager == null) return;

        CharacterEntity target = GetTarget();
        currentTarget = target;

        if (currentTarget != null)
        {
            float targetAngleZ = 0f;
            switch (currentTarget.race)
            {
                case enumCharacterType.Mage:
                    targetAngleZ = 225f; // Eskiden 45'ti, ters gösterdiği için 225 yapıldı
                    break;
                case enumCharacterType.Healer:
                    targetAngleZ = 135f;
                    break;
                case enumCharacterType.Orc:
                    targetAngleZ = 45f;  // Eskiden 225'ti, ters gösterdiği için 45 yapıldı
                    break;
                case enumCharacterType.Paladin:
                    targetAngleZ = 315f;
                    break;
            }

            // X eksenini -90'da tutarak Z ekseni üzerinden rotasyon veriyoruz
            Quaternion targetRot = Quaternion.Euler(-90f, 0f, targetAngleZ);
            
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRot,
                rotationSpeed * Time.deltaTime
            );
        }
        else if (idleSpinSpeed > 0f)
        {
            // Hedef yokken idle dönüş
            transform.Rotate(Vector3.up, idleSpinSpeed * Time.deltaTime, Space.World);
        }
    }

    private CharacterEntity GetTarget()
    {
        return turnManager.ActiveCharacter;
    }
}
