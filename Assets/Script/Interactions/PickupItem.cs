using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PickupItem : MonoBehaviour
{
    [Header("Data")]
    public MaterialData materialData;

    [Header("Interaction")]
    public float interactionDistance = 4f;

    private Transform player;
    private GameObject promptObject;

    private PlayerInput playerInput;
    private InputAction interactAction;

    private PlayerInventory playerInventory;
    private static PickupItem currentClosestItem;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        promptObject = transform.Find("PromptAnchor/Canvas/InteractionPrompt")?.gameObject;
        playerInventory = player.GetComponent<PlayerInventory>();

        if(promptObject != null)
        {
            promptObject.SetActive(false);
        }

        playerInput = player.GetComponent<PlayerInput>();
        if (playerInput != null)
        {
            interactAction = playerInput.actions.FindAction("Interact");   // "Interact" action
            if (interactAction != null)
                interactAction.performed += OnInteract;
        }

        if(materialData != null)
        {
            MeshRenderer mr = GetComponent<MeshRenderer>();
            if(mr != null && mr.material != null)
            {
                mr.material.color = materialData.color;
            }
        } 
    }

    void OnDestroy()
    {
        if (interactAction != null)
            interactAction.performed -= OnInteract;
    }

    void Update()
    {
        if(player == null || promptObject == null || materialData == null) return;

        float distance = Vector3.Distance(transform.position, player.position);
        if(distance <= interactionDistance)
        {
            if(currentClosestItem == null || distance < Vector3.Distance(currentClosestItem.transform.position, player.position))
            {
                currentClosestItem = this;
            }
        }

        if(currentClosestItem == this)
        {
            promptObject.SetActive(true);
            Vector3 direction = player.position - promptObject.transform.position;
            direction.y = 0;
            promptObject.transform.rotation = Quaternion.LookRotation(direction);
            promptObject.transform.Rotate(0, 180, 0);
        }
        else
        {
            promptObject.SetActive(false);
        }
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if(currentClosestItem == this)
        {
            Pickup();
        }
    }

    void Pickup()
    {
        playerInventory.AddMaterial(materialData, 1);
        Destroy(gameObject);
    }
}
