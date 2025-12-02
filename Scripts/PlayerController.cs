using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public GameObject bulletPrefab;
    public Transform firePoint;
    public KeyCode shootKey = KeyCode.F; // puedes cambiar la tecla luego


    public float playerJumpForce = 20f;
    public float playerSpeed = 5f;
    public Sprite[] mySprites;
    private int index = 0;

    private Rigidbody2D myrigidbody2D;
    private SpriteRenderer mySpriteRenderer;
    //public GameObject Bullet;
    //public GameManager myGameManager; 

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myrigidbody2D = GetComponent<Rigidbody2D>();
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(WalkCoRutine());
        //myGameManager = FindObjectOfType<GameManager>();


    }

    // Update is called once per frame
    void Update()
    {
    // SALTO
    if (Input.GetKeyDown(KeyCode.Space))
    {
        myrigidbody2D.linearVelocity = new Vector2(myrigidbody2D.linearVelocity.x, playerJumpForce);
    }

    // MOVIMIENTO CONSTANTE HACIA LA DERECHA
    myrigidbody2D.linearVelocity = new Vector2(playerSpeed, myrigidbody2D.linearVelocity.y);

    // DISPARO
    if (Input.GetKeyDown(shootKey))   // por defecto es la F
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

    public int coins = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
    if (collision.CompareTag("Coin"))
    {
        coins++;
        Destroy(collision.gameObject);
        Debug.Log("Monedas: " + coins);
    }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
    if (collision.collider.CompareTag("Enemy"))
    {
        Debug.Log("Moriste");
        // Aquí puedes desactivar al jugador, recargar escena, etc.
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    }




    IEnumerator WalkCoRutine()
    {
        yield return new WaitForSeconds(0.05f);
        mySpriteRenderer.sprite = mySprites[index];
        index++;
        if (index == 6)
        {
            index = 0;
        }
        StartCoroutine(WalkCoRutine());
    }
}
