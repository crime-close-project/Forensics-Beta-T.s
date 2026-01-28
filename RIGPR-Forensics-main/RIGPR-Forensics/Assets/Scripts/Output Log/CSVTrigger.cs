using UnityEngine;

public class CSVTrigger : MonoBehaviour
{
    public BoxCollider doorCollider;
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        doorCollider = GetComponent<BoxCollider>();
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (doorCollider.bounds.Contains(player.transform.position))
        {
            Debug.Log("writing");
            LocationPushToCSV.WriteCSV();
        }
    }

}
