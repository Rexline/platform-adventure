using UnityEngine;

public class DeathZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Respawn player at start
            other.transform.position = new Vector3(-8, 1, 0);
        }
    }
}