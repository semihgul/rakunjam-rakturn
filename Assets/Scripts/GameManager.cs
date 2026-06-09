using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private bool characterChoosed;
    [SerializeField] private enumCharacterType characterType;
    [SerializeField] private CharacterRef[] characters;
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private CameraRaycaster cameraRaycaster;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EvntManager.StartListening<enumCharacterType>("StartGamePlay", StartGamePlay);
        if (characterChoosed == false)
        {
            EvntManager.TriggerEvent("BeforeCharacterChoos");
        }
    }
    void StartGamePlay(enumCharacterType chosenType)
    {
        characterType = chosenType;
        characterChoosed = true;
        CharacterRef chosen = System.Array.Find(characters, c => c.type == characterType);
        if (chosen == null)
        {
            Debug.LogError($"No CharacterRef found for {characterType}");
            return;
        }


        foreach (var c in characters)
            if (c.playerRig != null) c.playerRig.SetActive(true);


        foreach (var c in characters)
        {
            if (c.playerRig != null)
            {
                var aim = c.playerRig.GetComponentInChildren<CursorAimTarget>();
                if (aim != null) aim.enabled = (c == chosen);
            }

            // İlgili CharacterEntity'nin isPlayer flag'ini ayarla
            var entity = c.GetComponent<CharacterEntity>();
            if (entity != null) entity.isPlayer = (c == chosen);

            // Oyuncu hariç herkesi "Enemy" layer'ına ata + AIController ekle
            if (c != chosen)
            {
                int enemyLayer = LayerMask.NameToLayer("Enemy");
                if (enemyLayer != -1)
                {
                    SetLayerRecursive(c.transform, enemyLayer);
                }
                else
                {
                    Debug.LogWarning("[GameManager] 'Enemy' layer bulunamadı! Unity Editor > Tags & Layers'dan ekleyin.");
                }

                // AIController yoksa ekle ve referansları ata
                if (entity != null)
                {
                    AIController ai = c.GetComponent<AIController>();
                    if (ai == null)
                    {
                        ai = c.gameObject.AddComponent<AIController>();
                        Debug.Log($"[GameManager] {c.name}'e AIController eklendi.");
                    }
                    ai.entity = entity;
                    ai.turnManager = FindAnyObjectByType<TurnManager>();
                    Debug.Log($"[GameManager] {c.name} AI wired: entity={ai.entity.name}, turnManager={ai.turnManager?.name}");
                }
            }
        }

        if (chosen.headRoot != null)
        {
            foreach (var r in chosen.headRoot.GetComponentsInChildren<Renderer>(true))
                r.enabled = false;
        }

        EvntManager.TriggerEvent("SetCameraPose", chosen.cameraSpawnPoint);
        EvntManager.TriggerEvent("BattleDataReady");

        if (mouseLook != null) mouseLook.enabled = true;
        if (cameraRaycaster != null) cameraRaycaster.enabled = true;

        Debug.Log($"[GameManager] start with {chosenType}, spawn={chosen?.cameraSpawnPoint}");


    }

    void SetLayerRecursive(Transform t, int layer)
    {
        t.gameObject.layer = layer;
        foreach (Transform child in t) SetLayerRecursive(child, layer);
    }

}
