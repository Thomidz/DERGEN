using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;
    public float enterSpeed = 5f;

    [Header("Target Position")]
    public Vector2 targetPos = new Vector2(20f, 0f);

    [Header("Explosion")]
    [SerializeField] private GameObject explodePrefab;

    [Header("Timer")]
    public float lifeTime = 15f;

    [Header("Death Effect")]
    public float rotateDuration = 0.4f;   // ⏱ durasi rotasi
    public float rotateAngle = 360f;       // 🔄 total rotasi

    private Rigidbody2D rb;
    private bool isEntering = true;
    private LogicScript logic;
    private bool isDead = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        logic = FindFirstObjectByType<LogicScript>();
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        Invoke(nameof(DieByTimeout), lifeTime);
    }

    private void Update()
    {
        if (isEntering)
        {
            Vector2 target = new Vector2(
                targetPos.x,
                transform.position.y
            );

            transform.position = Vector2.MoveTowards(
                transform.position,
                target,
                enterSpeed * Time.deltaTime
            );

            if (Vector2.Distance(transform.position, target) < 0.05f)
            {
                isEntering = false;
            }
        }
    }

    private void FixedUpdate()
    {
        if (!isEntering)
        {
            rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        CancelInvoke();
        StartCoroutine(RotateAndExplode(false));
    }

    private void DieByTimeout()
    {
        if (isDead) return;
        isDead = true;

        if (logic != null)
            logic.addScore(-1);

        StartCoroutine(RotateAndExplode(true));
    }

    // 🔄 ROTASI + LEDAKAN
    IEnumerator RotateAndExplode(bool fromTimeout)
    {
        rb.linearVelocity = Vector2.zero; // hentikan gerak
        rb.bodyType = RigidbodyType2D.Kinematic;


        float elapsed = 0f;
        float startZ = transform.eulerAngles.z;

        while (elapsed < rotateDuration)
        {
            float t = elapsed / rotateDuration;
            float z = Mathf.Lerp(0f, rotateAngle, t);
            transform.rotation = Quaternion.Euler(0, 0, startZ + z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        Explode(fromTimeout);
    }

    private void Explode(bool fromTimeout)
    {
        if (explodePrefab != null)
            Instantiate(explodePrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
