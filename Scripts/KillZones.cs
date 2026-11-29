using UnityEngine;

public class KillZones : MonoBehaviour
{
    private SpriteRenderer sr;
    private BoxCollider2D bc;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();

        sr.enabled = false;
        bc.isTrigger = true; 
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        other.GetComponent<SpriteRenderer>().enabled = false;
        //other.GetComponent<Animator>().enabled = false;

        var rb = other.GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        foreach (var characterCollider in other.GetComponents<Collider2D>())
        {
            characterCollider.enabled = false;
        }
    }
}
