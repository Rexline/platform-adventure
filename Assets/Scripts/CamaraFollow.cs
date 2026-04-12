using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float smoothSpeed = 0.125f;
    public Vector3 offset = new Vector3(3f, 2f, -10f);

    void LateUpdate()
    {
        if (player == null) return;
        Vector3 desiredPosition = player.position + offset;
        transform.position = Vector3.Lerp(transform.position, 
                             desiredPosition, smoothSpeed);
    }
}