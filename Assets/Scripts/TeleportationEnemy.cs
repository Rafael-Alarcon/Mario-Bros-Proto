using UnityEngine;

public class TeleportationEnemy : MonoBehaviour
{
    public Transform teleportTarget;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.transform.position = teleportTarget.position;
        }
    }
}
