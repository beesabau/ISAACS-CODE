/* using UnityEngine;

// @kurtdekker
// Put this ON the UnityEngine.UI.Text object you're using to display score

public class ShowScorePointsItems : MonoBehaviour
{
    int lastScore;

    void UpdateToText()
    {
        var text = GetComponent<UnityEngine.UI.Text>();

        // Be SURE this GameObject has a UnityEngine.UI.Text component on it!
        text.text = "BadEndingScore:" + lastScore;
    }

    void Start()
    {
        UpdateToText();
    }
    void Update()
    {
        if (PointsItemsManager.BadEndingScore != lastScore)
        {
            lastScore = PointsItemsManager.BadEndingScore;

            UpdateToText();
        }
    }
} */