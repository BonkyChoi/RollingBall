using UnityEngine;

public class Boton : MonoBehaviour
{
    [SerializeField] private GameObject door;
    [SerializeField] private AudioClip ButtonSound;
    public void OpenDoor()
    {
        door.SetActive(false);
        AudioManager.instance.PlaySFX(ButtonSound);
        
    }
}
