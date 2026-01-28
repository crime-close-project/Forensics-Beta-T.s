using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine.SceneManagement;

public class SwitchScene : MonoBehaviour
{
    BoxCollider doorCollider;
    public GameObject player;
    public int sceneNum;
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
            Debug.Log("Switching Scene");
            SceneManager.LoadScene(sceneNum);
        }
    }
}
