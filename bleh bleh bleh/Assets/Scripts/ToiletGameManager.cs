using UnityEngine;

public class ToiletGameManager : MonoBehaviour
{

    [SerializeField] private Camera mainCamera;
    [SerializeField] private Camera toiletCamera;
    // to switch between the cameras; trigger on/off for now, maybe do camera movement after

    [SerializeField] private ToiletController handController; // references ToiletController script
    [SerializeField] private GameObject backpack; // for sprite
    [SerializeField] private string rewardItem = "Backpack"; // for item collection

    [SerializeField] private PlayerInputReader inputReader; // references PlayerInputReader script; for Player object in inspector

    private bool isPlayingToilet = false; // private so only ToiletGameManager can set to true/false in start/end


    void Start()
    {
        toiletCamera.enabled = false;
        handController.gameObject.SetActive(false); // ^ minigame doesn't start until it's triggered
    }

    public void StartMiniGame()
    {
        if (isPlayingToilet) return;
        isPlayingToilet = true;
        mainCamera.enabled = false; // turns off 3rd p. cam
        toiletCamera.enabled = true; // turns on 1st p.  cam

        handController.gameObject.SetActive(true);

        inputReader.ToiletMode(true); // calls method in InputReader script

    }

    public void MiniGameWin()
    {
        PointsItemsManager.AddItem(rewardItem);
        Debug.Log("backpack in inventory"); // test

        if (backpack  != null) backpack.SetActive(false); // turns off backpack visual once grabbed
        EndMiniGame(); // calls End method below
    }

    public void FlushTriggered()
    {
        Debug.Log("flushed");
        handController.ResetHand();
        PointsItemsManager.AddPoints(1); // adds to bad ending score
    }

    public void EndMiniGame() // Start but opposite
    {
        isPlayingToilet = false;
        mainCamera.enabled = true; // turns on 3rd p. cam
        toiletCamera.enabled = false; // turns off 1st p.  cam

        handController.gameObject.SetActive(false);

        inputReader.ToiletMode(false); // calls method in InputReader script

    }

    void Update()
    {
        
    }
}
