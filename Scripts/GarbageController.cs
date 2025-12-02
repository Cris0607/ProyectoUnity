using UnityEngine;

public class GarbageController : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // No destruyas al jugador
        if (collision.CompareTag("Player"))
            return;

        Destroy(collision.gameObject);
    }
}
