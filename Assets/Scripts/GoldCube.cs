using UnityEngine;

public class GoldCube : MonoBehaviour
{
    [SerializeField] private AudioClip coinSound;


    private void OnTriggerEnter(Collider other)
    {
        AudioManager.instance.PlaySFX(coinSound);
    }
}
