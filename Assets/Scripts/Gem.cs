using System;
using UnityEngine;

public class Gem : MonoBehaviour, IItem
{    // audio manager
    audioManager audioManager;
    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("audio").GetComponent<audioManager>();
    }
    public static Action<int> onGemCollect;
    public int worth = 5;
    public void collect()
    {
        audioManager.playSFX(audioManager.coins);
        onGemCollect.Invoke(worth);
        Destroy(gameObject);
        
    }

}
