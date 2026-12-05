using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HoldToLoad : MonoBehaviour
{
    public float holdDuration = 1f;
    public Image fillCircle;
    private float holdTimer;
    private bool isHolding = false;

    public static event Action onGemCollect;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isHolding)
        {
            holdTimer += Time.deltaTime;
            fillCircle.fillAmount = holdTimer / holdDuration;
        }
        if (holdTimer > holdDuration)
        {
            onGemCollect.Invoke();
            resetHold();
        }
        
    }

    public void onHold(InputAction.CallbackContext context) {
        if(context.started)
        {
            isHolding = true;
        }
        else if(context.canceled)
        {
            resetHold();
        }
    }

    public void resetHold()
    {
        isHolding = false;
        holdTimer = 0;
        fillCircle.fillAmount = 0;
    }
}
