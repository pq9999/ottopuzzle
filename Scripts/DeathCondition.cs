using UnityEngine;

public class DeathCondition : MonoBehaviour
{
    private BoxCollider2D bc; 

    void Start()
    {
        bc = GetComponent<BoxCollider2D>();

        bc.isTrigger = true; 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        // DEATH ANIMATION WILL APPEAR + PLAY OVERTOP. DIFFERENT OBJECT
        other.GetComponent<SpriteRenderer>().enabled = false;
        //other.GetComponent<Animator>().enabled = false;
        // ... once it has one

        var rb = other.GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        foreach (var characterCollider in other.GetComponents<Collider2D>())
        {
            //characterCollider.enabled = false;
        }
    }
}
