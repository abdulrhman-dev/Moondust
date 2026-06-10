using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float minSize = 0.8f;
    public float maxSize = 2.3f;

    public float minSpeed = 150f;
    public float maxSpeed = 200f;
    public float maxRbVelocity = 20f;

    public float maxSpinSpeed = 10f;

    public GameObject hitEffectPrefab;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float randomSize = Random.Range(minSize, maxSize);
        gameObject.transform.localScale = new Vector3(randomSize, randomSize, 1);


        rb = GetComponent<Rigidbody2D>();

        float speed = Random.Range(minSpeed, maxSpeed);
        Vector3 direction = Random.insideUnitCircle;
        rb.AddForce(speed * direction);

        rb.mass += randomSize;

        float randomTorque = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        rb.AddTorque(randomTorque);
    }

    // Update is called once per frame
    void Update()
    {
        if (rb.linearVelocity.magnitude > maxRbVelocity)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxRbVelocity;
        }

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 collisionPoint = collision.GetContact(0).point;
        GameObject bounceEffect = Instantiate(hitEffectPrefab, collisionPoint, Quaternion.identity);

        Destroy(bounceEffect, 1f);
    }
}
