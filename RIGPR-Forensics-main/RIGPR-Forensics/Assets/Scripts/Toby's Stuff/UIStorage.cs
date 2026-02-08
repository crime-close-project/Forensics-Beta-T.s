using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

public class UIStorage : MonoBehaviour
{
    public StoredItemScript itemlist; 
    public PlayerPickUp playerPickUp;
    public UIInput uiInput;

    // Update is called once per frame
    void Update()
    {


        if (playerPickUp == null)
            return;

        if (itemlist == null)
        {
            Debug.LogWarning("UIStorage: item list is not assigned.");
            return; 
        }

        bool isHoldingObject = playerPickUp.heldObj != null;

        // im having it destory the object so far i can finish the other parts when i have a better idea of it and how to link it to seraphines inventory system 
        if (isHoldingObject && Input.GetKeyDown(KeyCode.Q))
        {

            GameObject held = playerPickUp.heldObj;
            string label = uiInput != null ? uiInput.playerInput : null;
            string itemName = uiInput != null ? uiInput.playerInput : null;

            itemlist.AddItem(held, label);

            playerPickUp.DestroyHeldObject();
            // might change the destory part to just disable it or somthing 
            Debug.Log($"{(string.IsNullOrWhiteSpace(label) ? itemName : label)} was stored in inventory");
           
        }
    }
}
