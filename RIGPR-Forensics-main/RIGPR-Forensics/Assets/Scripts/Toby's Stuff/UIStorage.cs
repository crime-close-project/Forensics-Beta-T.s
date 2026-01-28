using UnityEngine;

public class UIStorage : MonoBehaviour
{

    public PlayerPickUp playerPickUp;
    public UIInput uiInput; 
     
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {


        if (playerPickUp == null)
            return;

        bool isHoldingObject = playerPickUp.heldObj != null;

        // im having it destory the object so far i can finish the other parts when i have a better idea of it and how to link it to seraphines inventory system 
        if (isHoldingObject && Input.GetKeyDown(KeyCode.Q))
        {
            playerPickUp.DestroyHeldObject();
            Debug.Log(uiInput.playerInput + "was stored in inventory");
            // add inventory logic here
        }
    }
}
