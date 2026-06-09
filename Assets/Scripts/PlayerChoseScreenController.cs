using UnityEngine;

public class PlayerChoseScreenController : MonoBehaviour
{
    public Camera playerCamera;

    void Start()
    {
        playerCamera = FindAnyObjectByType<Camera>();

        EvntManager.StartListening<enumCharacterType>("CharacterChoosed", OnCharacterChoosed);
    }

    void OnCharacterChoosed(enumCharacterType characterType)
    {
        EvntManager.StopListening<enumCharacterType>("CharacterChoosed", OnCharacterChoosed);
        EvntManager.TriggerEvent("StartGamePlay", characterType);

    }
    void BeforeCharacterChoos()
    {
        //kameranın konumunu ve rotasyonunu ayarla
        //kalan kısmını ayarla

    }

}
