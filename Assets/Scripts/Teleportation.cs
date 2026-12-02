using UnityEngine;

public class Teleportation : MonoBehaviour
{
    public Transform teleportTarget;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Enemy"))
        {
            other.transform.position = teleportTarget.position;
        }
    }
}
