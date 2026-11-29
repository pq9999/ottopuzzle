using UnityEngine;

public class BirdSpawn : MonoBehaviour
{
    public GameObject bird;
    public float spawnRate = 4f;
    private float timer;

    void Start()
    {

    }

    void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime; 
        }
        else
        {
            Instantiate(bird, transform.position, transform.rotation);
            timer = 0;
        }
    }
}
