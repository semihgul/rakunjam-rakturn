using UnityEngine;
using UnityEngine.InputSystem;

public class CursorAimTarget : MonoBehaviour
{
    public Transform lookTarget;
    public float aimDistance = 4f;

    Camera viewCamera;

    private NetCharacterEntity netEntity;
    private CharacterEntity singlePlayerEntity;

    private float nextLookChangeTime = 0f;
    private Vector3 currentTargetPosition;

    void OnEnable()
    {
        viewCamera = Camera.main;
    }

    void Start()
    {
        netEntity = GetComponentInParent<NetCharacterEntity>();
        singlePlayerEntity = GetComponentInParent<CharacterEntity>();

        if (singlePlayerEntity != null && !singlePlayerEntity.isPlayer && lookTarget != null)
        {
            currentTargetPosition = lookTarget.position;
            PickRandomTarget();
        }
    }

    void PickRandomTarget()
    {
        nextLookChangeTime = Time.time + Random.Range(2f, 6f);

        if (Random.value > 0.4f) // 60% chance to look at another character
        {
            CharacterEntity[] characters = FindObjectsOfType<CharacterEntity>();
            if (characters.Length > 1)
            {
                CharacterEntity randomChar = characters[Random.Range(0, characters.Length)];
                int attempts = 0;
                while (randomChar == singlePlayerEntity && attempts < 5)
                {
                    randomChar = characters[Random.Range(0, characters.Length)];
                    attempts++;
                }

                if (randomChar != null && randomChar != singlePlayerEntity)
                {
                    currentTargetPosition = randomChar.transform.position + Vector3.up * 0.01f; // Head level approx
                    return;
                }
            }
        }

        // Otherwise look at deck
        DeckController deck = FindObjectOfType<DeckController>();
        if (deck != null)
        {
            currentTargetPosition = deck.transform.position;
        }
        else if (lookTarget != null)
        {
            // Default forward if nothing else
            currentTargetPosition = transform.position + transform.forward * aimDistance;
        }
    }

    void Update()
    {
        // Multiplayer modunda, eğer karakter bizim kontrolümüzde (Owner) değilse, farenin hedefine bakmasın
        if (netEntity != null && !netEntity.IsOwner) return;

        // Düşmanlar (NPC'ler) rastgele yerlere baksın
        if (singlePlayerEntity != null && !singlePlayerEntity.isPlayer)
        {
            if (Time.time >= nextLookChangeTime)
            {
                PickRandomTarget();
            }
            if (lookTarget != null)
            {
                lookTarget.position = Vector3.Lerp(lookTarget.position, currentTargetPosition, Time.deltaTime * 2f);
            }
            return; // NPC'ler için mouse takibini iptal ediyoruz
        }

        if (viewCamera == null) viewCamera = Camera.main;
        if (viewCamera == null || lookTarget == null || Mouse.current == null) return;

        Vector2 mouse = Mouse.current.position.ReadValue();
        Ray ray = viewCamera.ScreenPointToRay(mouse);
        lookTarget.position = ray.GetPoint(aimDistance);
    }
}
