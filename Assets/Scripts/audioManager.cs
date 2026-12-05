
using UnityEngine;

public class audioManager : MonoBehaviour
{
    public static audioManager instance;

    [Header("Audio Source's")]
    public AudioSource SFX;
    public AudioSource bgMusic;

    [Header("Audio clips")]
    public AudioClip coins;
    public AudioClip death;
    public AudioClip bounce;
    public AudioClip bgMusicClip;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        bgMusic.clip = bgMusicClip;
        bgMusic.loop = true;
        bgMusic.Play();
    }

    public void playSFX(AudioClip clip)
    {
        SFX.PlayOneShot(clip);
    }
}
