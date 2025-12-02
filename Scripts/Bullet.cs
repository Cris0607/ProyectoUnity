using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;

    void Start()
    {
        // Se destruye sola después de un tiempo
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Mover SIEMPRE hacia la derecha del mundo
        transform.Translate(Vector2.right * speed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
