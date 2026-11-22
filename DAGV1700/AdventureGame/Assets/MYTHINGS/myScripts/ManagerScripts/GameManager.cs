using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public TextMeshProUGUI hintTxt;

    public Transform playerTransform;
    public myPlayerController player;
    public camMovment cam;
    public bool playerInteracting = false;
    public bool inEvent = false;

    public Transform crowTransform;

    [SerializeField]
    private GameObject apple;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void Interact(bool set)
    {
        playerInteracting = set;
    }

    public void GrowApple(float time) //time to respawn
    {
        StartCoroutine(AppleGrowTime(time));
    }

    IEnumerator AppleGrowTime(float time)
    {
        apple.SetActive(false);
        yield return new WaitForSeconds(time);
        apple.SetActive(true);
    }

    //Events

    public void CrowWarningEvent()
    {
        StartCoroutine(CrowWarningHintDisplay());
    }

    IEnumerator CrowWarningHintDisplay()
    {
        inEvent = true;
        hintTxt.text = "Watch out for that mean crow!";
        player.canMove = false;
        cam.target = crowTransform;
        
        yield return new WaitForSeconds(5.0f);

        hintTxt.text = " ";
        cam.target = playerTransform;
        player.canMove = true;
        inEvent = false;
    }
}
