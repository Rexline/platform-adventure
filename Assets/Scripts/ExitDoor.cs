using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Something touched door: " + other.name);
        if (other.CompareTag("Player"))
        {
            Debug.Log("LEVEL COMPLETE!");
            Time.timeScale = 0f;
        }
    }
}