using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;

    void Update()
    {
        // Mover siempre hacia la izquierda del mundo
        transform.Translate(Vector2.left * speed * Time.deltaTime, Space.World);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            Debug.Log("Jugador muerto");
            // Aquí podemos reiniciar la escena, desactivar el jugador, etc.
        }
    }
}
