
using UnityEngine;

public class Door : MonoBehaviour
{
    public Animator animator;
    private BoxCollider2D boxCollider;
    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {

        KeyFollow key = FindAnyObjectByType<KeyFollow>();

        if (key != null && key.isCollected)
        {
            animator.SetTrigger("Open");
            boxCollider.enabled = false;

            Debug.Log("Door unlocked!");
            Destroy(key.gameObject);
        }
    }
}
