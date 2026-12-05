using System;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    int progressAmount;
    public Slider progressSlider;

    void Start()
    {
        progressAmount = 0;
        progressSlider.value = 0;
        Gem.onGemCollect += IncreaseProgress;
        HoldToLoad.onGemCollect += LoadNextlevel;
    }
    void IncreaseProgress(int amount)
    {
        Debug.Log(progressAmount);
        progressAmount += amount;
        progressSlider.value = progressAmount;

        if (progressAmount >= 100)
        {
            Debug.Log("Level Complete");
            // Level COMPLETE
        }

    }
    void LoadNextlevel()
    {
        Debug.Log("Work under progress");
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        Gem.onGemCollect -= IncreaseProgress;
    }

}

    
