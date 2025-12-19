using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    //Patron singleton
    //1. que solo exista uno
    //2. Accesible desde cualquier punto del programa
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
 
    public static AudioManager instance;

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        
    }
        public void PlaySFX(AudioClip ActionSound)
        {
            sfxSource.PlayOneShot(ActionSound);
        }
     
}
