using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance; 

    [Header("Музыка")]
    public AudioSource musicSource;
    public AudioClip menuMusic;
    public AudioClip storyMusic;
    public AudioClip gameMusic;

    [Header("Звуковые эффекты (SFX)")]
    public AudioSource sfxSource;
    public AudioClip clickSound;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip winSound;
    public AudioClip lossSound;

    void Awake()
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

   
    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

  
    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}
