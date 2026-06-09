using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    public float sensitivity = 0.15f;
    public float yawClamp = 90f;
    public float pitchClamp = 80f;

    float yaw;
    float pitch;
    Quaternion baseRotation;

    void OnEnable()
    {
        baseRotation = transform.localRotation;
        yaw = 0f;
        pitch = 0f;
    }

    private NetCharacterEntity netEntity;
    private CharacterEntity singlePlayerEntity;

    void Start()
    {
        netEntity = GetComponentInParent<NetCharacterEntity>();
        singlePlayerEntity = GetComponentInParent<CharacterEntity>();
    }

    void Update()
    {
        // Multiplayer modunda, eğer karakter bizim kontrolümüzde (Owner) değilse, MouseLook çalışma
        if (netEntity != null && !netEntity.IsOwner) return;

        // Singleplayer modunda NPC'lerin de bakmasını istiyorsak bu kısıtlamayı kaldırıyoruz
        // if (singlePlayerEntity != null && !singlePlayerEntity.isPlayer) return;

        if (Mouse.current == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue();
        yaw   += delta.x * sensitivity;
        pitch -= delta.y * sensitivity;
        yaw    = Mathf.Clamp(yaw,   -yawClamp,   yawClamp);
        pitch  = Mathf.Clamp(pitch, -pitchClamp, pitchClamp);

        transform.localRotation = baseRotation * Quaternion.Euler(pitch, yaw, 0f);
    }
}
