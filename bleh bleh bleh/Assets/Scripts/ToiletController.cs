using UnityEngine;

public class ToiletController : MonoBehaviour
{

    [SerializeField] private ToiletGameManager gameManager;
    [SerializeField] private Camera toiletCamera;
    [SerializeField] private GameObject flushButton;

    [SerializeField] private float followSpeed = 8f; // for player controlling
    [SerializeField] private float driftSpeed = 2.5f; // for hand drifting on its own towards flush
    [SerializeField] private float handHeight = 1.5f; // height the hand hovers at above toilet

    private Vector3 startPosition;
    private Vector2 pointerScreenPos;
    private bool overBackpack = false; // for win condition

    void Start()
    {
        startPosition = transform.position;
    }

    public void ResetHand()
    {
        transform.position = startPosition;
        overBackpack = false;
    }

    public void UpdatePointer(Vector2 screenPosition) // called by PlayerInputReader
    {
        pointerScreenPos = screenPosition;
    }

    public void TryGrab()
    {
        if (overBackpack)
        {
            gameManager.MiniGameWin(); // calls method in ToiletGameManager
        }
    }

    void Update()
    {
        Ray ray = toiletCamera.ScreenPointToRay(pointerScreenPos); // to convert mouse position on screen into plane
        Plane bowlPlane = new Plane(Vector3.up, new Vector3(0, handHeight, 0));

        if (bowlPlane.Raycast(ray, out float enter))
        {
            Vector3 targetPos = ray.GetPoint(enter);
            
            transform.position = Vector3.MoveTowards(transform.position, targetPos, followSpeed * Time.deltaTime);
        }

        if (flushButton != null) // for the hand drift
        {
            Vector3 flushPos = new Vector3(flushButton.transform.position.x, handHeight, flushButton.transform.position.z);
            transform.position = Vector3.MoveTowards(transform.position, flushPos, driftSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Backpack")) // checks if object has backpack tag
        {
            overBackpack = true;
        }
        else if (other.CompareTag("FlushButton")) // checks if object has flush tag 
        {
            gameManager.FlushTriggered(); // calls method in ToiletGameManager script
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Backpack"))
        {
            overBackpack = false;
        }
    }
}
