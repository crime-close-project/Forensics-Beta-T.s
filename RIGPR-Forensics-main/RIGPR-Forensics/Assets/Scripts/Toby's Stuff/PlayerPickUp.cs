using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerPickUp : MonoBehaviour
{

    HighLightedVisability highlightedVisability;
    HighLightedVisability lastHighlighted;

    public GameObject player;
    public Transform holdPos;
    private bool canDrop = true;
    public GameObject heldObj;
    private float PickUpRange = 5f;
    private int LayerNumber;
    private int originalLayer = -1;
    private Rigidbody heldRigidbody;


    public UIVisibility UiVisibility;
    void Start()
    {
        LayerNumber = LayerMask.NameToLayer("holdLayer");

        if (holdPos == null)
        {
            Debug.LogError("holdPos is not there");
        }


    }

    void Update()
    {
        HandleHighlight();
        HandlePickupInput();
        HandleUIInput();
    }

    private void HandlePickupInput()
    {
        if (Input.GetMouseButtonDown(0) && heldObj == null)
        {
            TryPickUp();
        }

        if (Input.GetMouseButtonDown(1) && heldObj != null)
        {
            DropObject();
        }
    }

    private void HandleUIInput()
    {
        if (Input.GetKeyDown(KeyCode.E) && heldObj != null)
        {
            UiVisibility?.ToggleUI();
            Debug.Log("E pressed: toggled UI");
        }
    }

    private void TryPickUp()
    {
        if (holdPos == null)
        {
            Debug.LogError("holdPos is not assigned!");
            return;
        }

        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, PickUpRange))
        {
            if (hit.transform.CompareTag("CanPickUp"))
            {
                heldObj = hit.transform.gameObject;
                originalLayer = heldObj.layer;

                heldRigidbody = heldObj.GetComponent<Rigidbody>();
                if (heldRigidbody != null)
                    heldRigidbody.isKinematic = true;

                heldObj.transform.SetParent(holdPos);
                heldObj.transform.localPosition = Vector3.zero;
                heldObj.transform.localRotation = Quaternion.identity;

                if (LayerNumber != -1)
                    heldObj.layer = LayerNumber;


                Debug.Log($"Picked up object: {heldObj.name}");
            }
            else if (hit.transform.CompareTag("Untagged"))
            {
                Debug.LogWarning("Hit object has no tag assigned. Assign 'CanPickUp'");
            }
            else
            {
                Debug.Log("Hit object tag not pickable");
            }
        }
    }

    private void DropObject()
    {
        if (heldObj == null)
            return;

        heldObj.transform.SetParent(null);

        if (heldRigidbody != null)
            heldRigidbody.isKinematic = false;

        if (originalLayer != -1)
            heldObj.layer = originalLayer;

        // clear references

        heldObj = null;
        heldRigidbody = null;
        originalLayer = -1;

        if (UiVisibility != null && UiVisibility.isUIVisible)
        {
            UiVisibility.ToggleUI();
        }
    }

    // resets after a object is "stored"
    public void DestroyHeldObject()
    {
        if (heldObj == null)
            return;

        GameObject toDestroy = heldObj;


        heldObj.transform.SetParent(null);
        if (heldRigidbody != null)
            heldRigidbody.isKinematic = false;
        if (originalLayer != -1)
            heldObj.layer = originalLayer;


        heldObj = null;
        heldRigidbody = null;
        originalLayer = -1;


        Destroy(toDestroy);

        if (UiVisibility != null && UiVisibility.isUIVisible)
        {
            UiVisibility.ToggleUI();
        }
    }

    private void HandleHighlight()
    {
        RaycastHit hit;

        // Turn off highlight of the last highlighted object
        if (lastHighlighted != null)
        {
            lastHighlighted.isHighlighted = false;
            lastHighlighted = null;
        }


        if (Physics.Raycast(transform.position, transform.forward, out hit, PickUpRange))
        {
            highlightedVisability = hit.transform.GetComponent<HighLightedVisability>();

            if (highlightedVisability != null)
            {
                highlightedVisability.isHighlighted = true;
                lastHighlighted = highlightedVisability;
            }
        }
    }
}
