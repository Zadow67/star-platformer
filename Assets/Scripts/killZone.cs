using UnityEngine;
using UnityEngine.SceneManagement;

public class killZone : MonoBehaviour
{
    audioManager audioManager;
    public Transform camerapos;
    private Transform zonepos;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("audio").GetComponent<audioManager>();
        zonepos = GetComponent<Transform>();
    }

    private void Update()
    {
        if (camerapos.position.y < zonepos.position.y)
        {
            camerapos.position = new Vector3(camerapos.position.x, zonepos.position.y, camerapos.position.z);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        audioManager.playSFX(audioManager.death);
        Invoke("ReloadScene", 0.3f); 
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
