using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    // DISPARO
    public GameObject bulletPrefab;
    public Transform firePoint;
    public KeyCode shootKey = KeyCode.F;

    // MOVIMIENTO
    public float playerJumpForce = 20f;
    public float playerSpeed = 5f;

    // ANIMACIÓN (cambio de sprites)
    public Sprite[] mySprites;
    private int index = 0;

    // COMPONENTES
    private Rigidbody2D myrigidbody2D;
    private SpriteRenderer mySpriteRenderer;

    // GAME MANAGER (para sumar puntaje y reiniciar)
    public GameManager myGameManager;

    void Start()
    {
        myrigidbody2D = GetComponent<Rigidbody2D>();
        mySpriteRenderer = GetComponent<SpriteRenderer>();

        StartCoroutine(WalkCoRutine());

        // Si quieres encontrarlo automáticamente en la escena:
        if (myGameManager == null)
        {
            myGameManager = FindObjectOfType<GameManager>();
        }
    }

    void Update()
    {
        // SALTO
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Usa velocity si tu Unity no soporta linearVelocity
            myrigidbody2D.linearVelocity = new Vector2(myrigidbody2D.linearVelocity.x, playerJumpForce);
            // myrigidbody2D.linearVelocity = new Vector2(myrigidbody2D.linearVelocity.x, playerJumpForce);
        }

        // MOVIMIENTO CONSTANTE HACIA LA DERECHA
        myrigidbody2D.linearVelocity = new Vector2(playerSpeed, myrigidbody2D.linearVelocity.y);
        // myrigidbody2D.linearVelocity = new Vector2(playerSpeed, myrigidbody2D.linearVelocity.y);

        // DISPARO
        if (Input.GetKeyDown(shootKey))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning("Falta asignar bulletPrefab o firePoint en el inspector");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            Destroy(collision.gameObject);

            if (myGameManager != null)
            {
                myGameManager.AddScore();
            }
            else
            {
                Debug.LogWarning("No hay GameManager asignado en PlayerController");
            }
        }
        else if (collision.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
            PlayerDeath();
        }
        else if (collision.CompareTag("DeathZone"))
        {
            PlayerDeath();
        }
    }

    void PlayerDeath()
    {
        // Asegúrate de que "SampleScene" es exactamente el nombre de tu escena
        SceneManager.LoadScene("SampleScene");
    }

    IEnumerator WalkCoRutine()
    {
        yield return new WaitForSeconds(0.05f);

        if (mySprites != null && mySprites.Length > 0)
        {
            mySpriteRenderer.sprite = mySprites[index];
            index++;
            if (index >= mySprites.Length)
            {
                index = 0;
            }
        }

        StartCoroutine(WalkCoRutine());
    }
}
