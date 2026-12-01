using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private float movementSpeed = 5f; // player character's default movement speed
    private CharacterController controller; // physics for collision
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite placeholder_Front;
    [SerializeField] private Sprite placeholder_Back;

    private PickupItems pickupItem;

    private Vector3 startPosition; // start position

    //public SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>(); //finds CharacterController component
        startPosition = transform.position; //sets the starting position to be the position the player model/object is currently at
    }

    public void Movement(Vector3 direction)
    {
        Debug.Log("pp" +controller.enabled); // thanks nouman
        controller = GetComponent<CharacterController>();
        controller.Move(direction * movementSpeed * Time.deltaTime);
        if (direction.x < 0) //moving towards camera
        {
            spriteRenderer.sprite = placeholder_Front;
        }
        else if (direction.x > 0) //moving away from camera
        {
            spriteRenderer.sprite = placeholder_Back;
        }
    }

    public void PickUpItem()
    {
        if (pickupItem != null)
        {
            PointsItemsManager.AddItem(pickupItem.PickupItem);

            pickupItem.PickingUp(); // from PickupItems script. is there a reason why i'm not just destroying the item in this script? idk. we'll see
            pickupItem = null; // turn that thing offfff
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PickupItems collectibleItem)) // checks if item has PickupItems script; puts it into collectibleItem temporarily
        {
            pickupItem = collectibleItem;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out PickupItems collectibleItem)) // checks if item has PickupItems script and nulls it once player exits collider
        {
            pickupItem = null;
        }
    }
}
