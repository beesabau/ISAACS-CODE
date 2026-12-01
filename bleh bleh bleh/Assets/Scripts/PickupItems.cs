using UnityEngine;

public class PickupItems : MonoBehaviour

{

    [SerializeField] private string pickupItem = "pickupItem";

    public string PickupItem => pickupItem;

    public void PickingUp()
    {
        Destroy(gameObject);
    }

    public static PointsItemsManager AddItem;

    void Awake()
    {
        DontDestroyOnLoad(transform.gameObject);
    }

    void Start()
    {
        //testScript = gameObject.AddComponent<MyTestScript>();
    }
}
