using UnityEngine;

public class PesawatScript : MonoBehaviour
{
    public Rigidbody2D MyRigidbody;
    public float flapStrenght;

    public LogicScript logic;
    public bool birdIsAlive = true;

    [Header("Explosion")]
    public GameObject explodePrefab; // ✅ drag prefab Explode di Inspector

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic")
               .GetComponent<LogicScript>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && birdIsAlive)
        {
            MyRigidbody.linearVelocity = Vector2.up * flapStrenght;
        }

        CheckOutOfScreen();
    }

    void CheckOutOfScreen()
    {
        Vector3 viewPos = Camera.main.WorldToViewportPoint(transform.position);

        if (viewPos.y > 1f || viewPos.y < 0f || viewPos.x < 0f)
        {
            Die();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Die();
    }

    void Die()
    {
        if (!birdIsAlive) return; // ✅ cegah dobel mati
        birdIsAlive = false;

        // ✅ LEDAKAN
        if (explodePrefab != null)
        {
            Instantiate(explodePrefab, transform.position, Quaternion.identity);
        }

        // ✅ HAPUS PESAWAT
        Destroy(gameObject);

        // ✅ GAME OVER
        logic.gameOver();
    }
}
