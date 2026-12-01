using UnityEngine;

public class PickupItems : MonoBehaviour

{
    [SerializeField] private string pickupItem = "pickupItem";

    public string PickupItem => pickupItem;
    public static PointsItemsManager AddItem;

    void Awake()
    {

        DontDestroyOnLoad(transform.gameObject);
    }

    public void PickingUp()
    {
        Debug.Log("found PickupItems on: " + pickupItem);
        Destroy(gameObject);
        //testScript = gameObject.AddComponent<MyTestScript>();
    }
}
