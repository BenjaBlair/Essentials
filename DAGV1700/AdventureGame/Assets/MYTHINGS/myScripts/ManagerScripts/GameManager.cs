using UnityEngine;
using UnityEngine.SceneManagement;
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
    public bool isPaused = false;
    public bool canPause = true;

    public Transform crowTransform;

    //gamestate panel handles
    public GameObject gamestatePanel;
    public TextMeshProUGUI gamestateText;
    public GameObject victoryText;
    public GameObject nextlvlButton; // hide if showing gameover,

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

        player.canMove = true;
        inEvent = false;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        gamestatePanel.SetActive(false);
        Camera.main.orthographicSize = 5f;
        cam.ResetCamOffset();
    }

    public void Interact(bool set)
    {
        playerInteracting = set;
    }

    public void PlayerSpeedBoost()
    {
        StartCoroutine(SpeedBoostDuration());
    }

    IEnumerator SpeedBoostDuration()
    {
        player.moveSpeed = 8.5f;
        yield return new WaitForSeconds(10f);
        player.moveSpeed = 5f;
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

    public void PauseGame()// freeze all states zoom in and hide next button
    {
        if (!isPaused && canPause && !inEvent)
        {
            Time.timeScale = 0f;

            isPaused = true;
            gamestateText.text = "-Paused-";
            victoryText.SetActive(false);
            nextlvlButton.SetActive(false);
            //panel is ready
            gamestatePanel.SetActive(true);
            player.canMove = false;
            inEvent = true;

            cam.ResetCamOffset();
            Camera.main.orthographicSize = 3f;
            float i = Random.Range(0f, 1f);
            if (i > 0.5f) cam.offset.x = 3.5f;
            else cam.offset.x = -3.5f;
            cam.offset.y = 1f;
        }
        else if (isPaused)
        {
            Time.timeScale = 1f;

            isPaused = false;
            gamestatePanel.SetActive(false);
            player.canMove = true;
            inEvent = false;
            Camera.main.orthographicSize = 5f;
            cam.ResetCamOffset();
        }
    }

    public void GameOver() // all health lost or maybe times up
    {
        if (!inEvent)
        {
            gamestateText.text = "Game Over!";
            victoryText.SetActive(false);
            nextlvlButton.SetActive(false);
            //panel is ready
            gamestatePanel.SetActive(true);
            player.canMove = false;
            inEvent = true;

            cam.ResetCamOffset();
            Camera.main.orthographicSize = 3f;
            float i = Random.Range(0f, 1f);
            if (i > 0.5f) cam.offset.x = 3.5f;
            else cam.offset.x = -3.5f;
            cam.offset.y = 1f;
        }
    }

    public void Victory() //all cookies collected
    {
        if (!inEvent)
        {
            gamestateText.text = "Victory!";
            victoryText.SetActive(true);
            nextlvlButton.SetActive(true);
            //panel is ready
            gamestatePanel.SetActive(true);
            player.canMove = false;
            inEvent = true;

            cam.ResetCamOffset();
            Camera.main.orthographicSize = 3f;
            float i = Random.Range(0f, 1f);
            if (i > 0.5f) cam.offset.x = 3.5f;
            else cam.offset.x = -3.5f;
            cam.offset.y = 1f;
        }
    }

    public void Restart()
    {
        player.canMove = true;
        inEvent = false;
        Camera.main.orthographicSize = 5f;
        cam.ResetCamOffset();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // or 1 because you only have 2 scenes
    }

    public void ReturnToMenu()
    {
        // return to menu via scene management
        player.canMove = true;
        inEvent = false;
        SceneManager.LoadScene(0); // loasd
    }

    public void NextLevel()
    {
        // if you plan on having more levels, check current level and compare to total levels index, then if there are more levels load(current+1)
        player.canMove = true;
        inEvent = false;
        Camera.main.orthographicSize = 5f;
        cam.ResetCamOffset();

        int currentLvl = SceneManager.GetActiveScene().buildIndex;
        int next = currentLvl + 1;
        SceneManager.LoadScene(next < SceneManager.sceneCountInBuildSettings ? next : 0);
    }
}
