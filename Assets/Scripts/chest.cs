using UnityEngine;

public class Chest : MonoBehaviour
{
    public Sprite openChest;
    public Canvas gameoverCanvas;
    private bool opened;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || opened) return;

        opened = true;
        GetComponent<SpriteRenderer>().sprite = openChest;
        Time.timeScale = 0;
        gameoverCanvas.enabled = true;
    }
}