using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [Header("Heart Prefabs")]
    [SerializeField] private GameObject fullHeartPrefab;
    [SerializeField] private GameObject emptyHeartPrefab;
    [SerializeField] private float spacing = 0.3f;
    [SerializeField] private Vector3 heartLocalRotation = Vector3.zero;
    [SerializeField] private Vector3 heartLocalScale = Vector3.one;

    [Header("Placement")]
    [SerializeField] private Vector3 localOffset = new Vector3(0f, 2f, 0f);
    [SerializeField] private bool billboardToCamera = true;

    private CharacterEntity target;
    private Camera cam;
    private GameObject[] heartSlots;
    private bool[] slotIsFull;
    private int lastHealth = -1;

    public void Init(CharacterEntity entity, Camera viewCamera)
    {
        target = entity;
        cam = viewCamera != null ? viewCamera : Camera.main;

        transform.SetParent(target.transform, worldPositionStays: false);
        transform.SetLocalPositionAndRotation(localOffset, Quaternion.identity);

        heartSlots = new GameObject[target.maxHealth];
        slotIsFull = new bool[target.maxHealth];

        Refresh();
        Debug.Log($"HealthBar initialized for {target.name} with max health {target.maxHealth}");
    }

    void LateUpdate()
    {
        if (target == null) return;

        if (!target.IsAlive)
        {
            gameObject.SetActive(false);
            return;
        }

        if (cam == null) cam = Camera.main;
        if (billboardToCamera && cam != null)
        {
            transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position);
        }

        if (target.currentHealth != lastHealth) Refresh();
    }

    void Refresh()
    {
        if (heartSlots == null) return;

        float totalWidth = (heartSlots.Length - 1) * spacing;
        float startX = -totalWidth * 0.5f;
        Quaternion heartRot = Quaternion.Euler(heartLocalRotation);

        for (int i = 0; i < heartSlots.Length; i++)
        {
            bool desiredFull = i < target.currentHealth;

            if (heartSlots[i] != null && slotIsFull[i] == desiredFull) continue;

            if (heartSlots[i] != null) Destroy(heartSlots[i]);

            GameObject prefab = desiredFull ? fullHeartPrefab : emptyHeartPrefab;
            if (prefab == null) continue;

            GameObject h = Instantiate(prefab, transform);
            h.transform.SetLocalPositionAndRotation(new Vector3(startX + i * spacing, 0f, 0f), heartRot);
            h.transform.localScale = heartLocalScale;

            heartSlots[i] = h;
            slotIsFull[i] = desiredFull;
        }

        lastHealth = target.currentHealth;
        Debug.Log($"HealthBar refreshed for {target.name}: {target.currentHealth}/{target.maxHealth} HP");
    }
}
