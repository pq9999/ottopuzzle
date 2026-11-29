using UnityEngine;

public class BirdEnemy : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Vector3 direction;

    void Start()
    {
        //Vector3 direction = Vector3.left; 
    }

    void Update()
    {
        // "vector3.left" depends on direction of the bird
        transform.position = transform.position + (direction * moveSpeed) * Time.deltaTime;
    }
}
