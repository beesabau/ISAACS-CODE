using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private float movementSpeed = 5f; // player character's default movement speed
    private CharacterController controller; // physics for collision
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite placeholder_Front;
    [SerializeField] private Sprite placeholder_Back;
    private PickupItems pickupItem; // references PickupItems script (for items you can pick up)
    [SerializeField]  private ToiletGameManager nearbyToilet; // references ToiletGameManager script (for toilet you play in)

    private Vector3 startPosition; // start position

    private bool checktoilet;

    //public SpriteRenderer spriteRenderer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>(); //finds CharacterController component
        startPosition = transform.position; //sets the starting position to be the position the player model/object is currently at
        Debug.Log(nearbyToilet);

    }

    public void Movement(Vector3 direction)
    {
        // Debug.Log("pp" +controller.enabled); // thanks nouman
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
        print(checktoilet);
        if (pickupItem != null)
        {
            PointsItemsManager.AddItem(pickupItem.PickupItem);
            pickupItem.PickingUp();
            pickupItem = null; // turn that thing offfff
            
        }

        else if (checktoilet != false) // if interacting with toilet, call method from ToiletGameManager
        {
            nearbyToilet.StartMiniGame(); // calls in ToiletGameManager
            
        }
        
    } 

    public void OnTriggerEnter(Collider other)
    {
        checktoilet = true;
        if (other.TryGetComponent(out PickupItems Inventory)) // checks if item has PickupItems script; puts it into collectibleItem temporarily
        {
            pickupItem = Inventory;
            Debug.Log(pickupItem);
        }

        else if (other.TryGetComponent(out ToiletGameManager nearToilet))
        {
            //nearbyToilet = nearToilet;
            checktoilet = true;
            //Debug.Log(nearbyToilet);
            
        }
        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out PickupItems Inventory)) // checks if item has PickupItems script and nulls it once player exits collider
        {
            pickupItem = null;
        }

        /* else if (other.TryGetComponent(out ToiletGameManager nearToilet))
        {
            nearbyToilet = null; // prevents accidentally re-triggering the toilet game after leaving the collider area
        }*/
    }
}
