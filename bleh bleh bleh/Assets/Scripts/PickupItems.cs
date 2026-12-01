using UnityEngine;

public class PickupItems : MonoBehaviour

{

    [SerializeField] private string pickupItem = "pickupItem";

    public string PickupItem => pickupItem;

    void Update()
    {
        
    }

    public static PointsItemsManager AddItem;

    void Awake()
    {

        DontDestroyOnLoad(transform.gameObject);
    }

    public void PickingUp()
    {
        Destroy(gameObject);
        //testScript = gameObject.AddComponent<MyTestScript>();
    }
}
