using UnityEngine;

public class CharacterRef : MonoBehaviour
{
    public enumCharacterType type;
    public Transform cameraSpawnPoint;
    public Transform cardSpawnPoint;
    public GameObject playerRig;
    public Transform headRoot;

    private void Awake()
    {
        CharacterEntity characterEntity = GetComponent<CharacterEntity>();
        characterEntity.race = type;
        characterEntity.cardSpawnPoint = cardSpawnPoint;
        characterEntity.Init();
    }
}
