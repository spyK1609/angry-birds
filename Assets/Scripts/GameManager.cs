using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject[] birds;
    public CameraController cam;
    private int birdIndex;
    private GameObject currentBird;
    public float reloadBirdDelay = 3f;
    private ThrowBird throwBird;
    public TextMeshProUGUI numText;
    public GameObject pauseMenu;
    public GameObject UIMenu;
    public GameObject settingsMenu;
    public AudioSource audioSource;
    public Slider volumeSlider;
    public GameObject[] pigs;
    public int pigsCount;
    public GameObject winPanel;
    public GameObject failPanel;
    public CleanSpace cleanSpace;
    public int score;
    public GameObject firstStar;
    public GameObject secondStar;
    public GameObject thirdStar;
    public GameObject[] woods;
    public GameObject[] TNTs;
    public int threeStarScore;

    void Awake()
    {
        cam = Camera.main.GetComponent<CameraController>();
        GameObject canvas = GameObject.Find("Canvas");
        Transform trCanvas = canvas.transform;
        numText = GameObject.Find("Canvas/UI/Panel/Current level number").GetComponent<TextMeshProUGUI>();
        pauseMenu = trCanvas.Find("Pause Menu").gameObject;
        UIMenu = trCanvas.Find("UI").gameObject;
        settingsMenu = trCanvas.Find("Settings").gameObject;
        volumeSlider = canvas.GetComponentInChildren<Slider>(true);
        winPanel = trCanvas.Find("Win Panel").gameObject;
        failPanel = trCanvas.Find("Fail Panel").gameObject;
        score = 0;
    }
    void Start()
    {
        woods = GameObject.FindGameObjectsWithTag("Wood");
        TNTs = GameObject.FindGameObjectsWithTag("TNT");
        pigs = GameObject.FindGameObjectsWithTag("Pig");
        threeStarScore = (woods.Length * 20) + (TNTs.Length * 20) + (pigs.Length * 30);
        cleanSpace = GameObject.Find("cleaner").GetComponent<CleanSpace>();
        birdIndex = 0;
        numText.text = SceneManager.sceneCount.ToString();
        pigs = GameObject.FindGameObjectsWithTag("Pig");
        pigsCount = pigs.Length;
        audioSource = cam.audioSource;
        LoadBird();
        
    }

    void Update()
    {

    }

    public void ChangePigsCount()
    {
        pigsCount -= 1;
    }

    void LoadBird()
    {
        currentBird = birds[birdIndex];
        cam.bird = currentBird;
        cam.isStopped = false;
        cam.isFree = false;
        throwBird = currentBird.GetComponent<ThrowBird>();
        currentBird.transform.position = throwBird.startPosition.position;
        throwBird.InQueue(false);
        currentBird.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        throwBird.onStopped += HandleBirdStopped;
        throwBird.slingshotBand.bird = currentBird.transform;
    }

    void HandleBirdStopped()
    {
        throwBird.onStopped -= HandleBirdStopped;
        StartCoroutine(ReloadNextBird());
    }

    IEnumerator ReloadNextBird()
    {
        yield return new WaitForSeconds(reloadBirdDelay);
        currentBird.SetActive(false);
        if (birdIndex < birds.Length - 1)
        {
            birdIndex += 1;
            LoadBird();
        }
        else if (pigsCount > 0)
        {
            print("Level failed");
            UIMenu.SetActive(false);
            failPanel.SetActive(true);
        }
        else if (pigsCount <= 0)
        {
            print("Level passed");
            UIMenu.SetActive(false);
            winPanel.SetActive(true);

        }
    }

    public void StartScene()
    {
        print("Game started");
    }

    public void OpenPauseMenu()
    {
        UIMenu.SetActive(false);
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void GoBackToGame()
    {
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(false);
        UIMenu.SetActive(true);
        Time.timeScale = 1f;
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Settings()
    {
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }

    public void GoBackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void GoBackToPauseMenu()
    {
        settingsMenu.SetActive(false);
        pauseMenu.SetActive(true);
    }

    public void SaveAndApplySettings()
    {
        PlayerPrefs.SetFloat("Volume", volumeSlider.value);
        audioSource.volume = PlayerPrefs.GetFloat("Volume", 1f);
    }

    public void GoToNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public IEnumerator WaitForASecond(Collider2D collider, BoxCollider2D otherCollider = null)
    {
        yield return new WaitForSeconds(2f);
        print(collider.gameObject.name);
        if (collider.CompareTag("Player"))
        {
            collider.gameObject.SetActive(false);
            HandleBirdStopped();
        }
        else
            Destroy(collider.gameObject);
        if (otherCollider != null)
            otherCollider.enabled = true;
    }
    public void IncreaseScore(int num)
    {
        score += num;
        if (score > (threeStarScore / 3))
        {
            firstStar.SetActive(true);
        }
        else if (score > ((threeStarScore / 3) * 2))
        {
            secondStar.SetActive(true);
        }
        else if (score > (threeStarScore - 100))
        {
            thirdStar.SetActive(true);
        }
    }

}
