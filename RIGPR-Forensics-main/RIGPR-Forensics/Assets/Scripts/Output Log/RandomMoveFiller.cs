using UnityEngine;

public class RandomMoveFiller : MonoBehaviour
{
    public GameObject gameObject;
    
    public void randomMove()
    {
        float randomZ = Random.Range(-10.0f, 10.0f);
        float randomX = Random.Range(-10.0f, 10.0f);
        gameObject.transform.position = new Vector3(randomX, gameObject.transform.position.y, randomZ);
    }
    // z and x need to be random
}
