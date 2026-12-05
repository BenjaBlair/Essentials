using UnityEngine;
using TMPro;

public class ScoreUpdater : MonoBehaviour
{
    public TextMeshProUGUI ScoreTxt;
    public mySimpleIntData Score;

    void Start()
    {
        ShowNewScore();
    }

    public void ShowNewScore() //updates score on screen
    {
        ScoreTxt.text = $"{Score.value}";

        //check for max score
        if (Score.value >= 10)//change the 10 if you want a different win requirement
        {
            GameManager.Instance.Victory();
        }
    }
}
