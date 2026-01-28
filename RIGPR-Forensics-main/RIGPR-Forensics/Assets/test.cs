using UnityEngine;

public class test : MonoBehaviour
{
    public GameObject obj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TestFunction()
    {
        Debug.Log("TestFunction called");
        obj.transform.position += new Vector3(1.0f,0.0f,0.0f);
        Debug.Log("Object position x updated" + obj.transform.position.x);

    }

}
