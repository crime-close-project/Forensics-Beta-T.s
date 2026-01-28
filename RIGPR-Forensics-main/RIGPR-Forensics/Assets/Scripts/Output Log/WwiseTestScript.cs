using UnityEngine;

public class WwiseTestScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AkSoundEngine.PostEvent("PlayBookCloseA", gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
