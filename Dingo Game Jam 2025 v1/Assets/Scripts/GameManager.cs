using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    // Player stuff
    [SerializeField] private GameObject player;
    [SerializeField] private Light flashlight;
    [SerializeField] private float maxLight;
    [SerializeField] private bool isLightOn;
    [SerializeField] private GameObject playerSpawnPos;

    // Game
    [SerializeField] private bool isPaused;
    [SerializeField] private int plantWateredThisLevel;
    [SerializeField] private int plantsRequiredToWin;
    [SerializeField] private GameObject winConditionObject;

    // Water level
    [SerializeField] private float waterLevel = 1.0f;
    [SerializeField] private Slider waterSlider;
    [SerializeField] private float waterDecreasePerSecond;

    // Power level
    [SerializeField] private float powerLevel = 1.0f;
    [SerializeField] private Slider powerSlider;
    [SerializeField] private float powerDecreasePerSecond;

    // Health
    [SerializeField] private float health;
    [SerializeField] private Slider healthSlider;

    // UI
    [SerializeField] private CanvasGroup gameUI;
    [SerializeField] private CanvasGroup pauseUI;
    [SerializeField] private CanvasGroup DeathUI;
    [SerializeField] private CanvasGroup WinUI;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip startSFX;
    [SerializeField] private AudioClip pauseSFX;
    [SerializeField] private AudioClip unPauseSFX;
    [SerializeField] private AudioClip deathSFX;
    [SerializeField] private AudioClip winSFX;
    [SerializeField] private AudioClip gainWaterSFX;
    [SerializeField] private AudioClip gainPowerSFX;
    [SerializeField] private AudioClip flashlightOnSFX;
    [SerializeField] private AudioClip flashlightOffSFX;

    private void Awake()
    {
        if (instance != null) { Destroy(instance); return; }
        instance = this;
    }

    public float GetHealth()
    {
        return health;
    }
    public void SetHealth(float _health)
    {
        health = _health;
    }
    

    void Start()
    {
        SpawnPlayer();
        flashlight = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCam>().flashLightSource;
        isLightOn = true;
        health = 100f;
        maxLight = flashlight.intensity;

        plantWateredThisLevel = 0;
        winConditionObject.GetComponent<WinConditionObject>().UpdateText(plantsRequiredToWin);
        gameUI.gameObject.SetActive(true);
        pauseUI.gameObject.SetActive(false);
        DeathUI.gameObject.SetActive(false);
        WinUI.gameObject.SetActive(false);
        Time.timeScale = 1.0f;
        isPaused = false;
        audioSource.PlayOneShot(startSFX);
    }

    void Update()
    {
        healthSlider.value = Mathf.Lerp(healthSlider.value, health, 0.2f);
        if (health <= 0)
        {
            Die();
        }
        DecreaseWater();
        DecreasePower();
        if (Input.GetKeyDown(KeyCode.P) == true){ TogglePause(); }
        if (Input.GetKeyDown(KeyCode.Q) == true) { ToggleFlashlight(); }
    }

    private void SpawnPlayer()
    {
        Instantiate(player, playerSpawnPos.transform);
    }

    private void DecreaseWater()
    {
        if (waterLevel < 0)
        {
            if (health > 0) health -= 5 * Time.deltaTime;
        }
        else
        {
            waterLevel -= (waterDecreasePerSecond * Time.deltaTime);
        }
        waterSlider.value = waterLevel;
    }

    private void DecreasePower()
    {
        if (powerLevel < 0.0f)
        {
            powerLevel = 0.0f;
        }
        else if (isLightOn)
        {
            powerLevel -= (powerDecreasePerSecond * Time.deltaTime);
            powerSlider.value = powerLevel;
            flashlight.intensity = (powerLevel * maxLight);
        }
        Debug.Log(flashlight.intensity);
    }

    public void AddWater(float amount)
    {
        waterLevel += amount;
        if (waterLevel > 1.0f) { waterLevel = 1.0f; }
        audioSource.PlayOneShot(gainWaterSFX);
    }

    public void AddPower(float amount)
    {
        powerLevel += amount;
        
        if (powerLevel > 1.0f) { powerLevel = 1.0f; }
        powerSlider.value = powerLevel;
        flashlight.intensity = (powerLevel * maxLight);
        audioSource.PlayOneShot(gainPowerSFX);
    }

    public void WateredPlant()
    {
        plantWateredThisLevel++;
        if (plantWateredThisLevel >= plantsRequiredToWin) // Unlock exit!
        {

            winConditionObject.GetComponent<WinConditionObject>().UnlockExit();
        }
        else
        {
            winConditionObject.GetComponent<WinConditionObject>().UpdateText(plantsRequiredToWin - plantWateredThisLevel);
        }
    }

    private void ToggleFlashlight()
    {
        if (isLightOn) // turn light off
        {
            isLightOn = false;
            flashlight.gameObject.SetActive(false);
            audioSource.PlayOneShot(flashlightOffSFX);
        } else // turn light on
        {
            isLightOn = true;
            flashlight.gameObject.SetActive(true);
            audioSource.PlayOneShot(flashlightOnSFX);
        }
    }

    private void Die()
    {
        Debug.Log("Die!");
        gameUI.gameObject.SetActive(false);
        pauseUI.gameObject.SetActive(false);
        DeathUI.gameObject.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0.0f;
        audioSource.PlayOneShot(deathSFX);
    }

    public void Win()
    {
        Debug.Log("Win!");
        gameUI.gameObject.SetActive(false);
        pauseUI.gameObject.SetActive(false);
        WinUI.gameObject.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0.0f;
        audioSource.PlayOneShot(winSFX);
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            Debug.Log("Unpause!");
            Time.timeScale = 1.0f;
            //gameUI.gameObject.SetActive(true);
            pauseUI.gameObject.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            isPaused = false;
            audioSource.PlayOneShot(unPauseSFX);
        }
        else
        {
            Debug.Log("Pause!");
            Time.timeScale = 0.0f;
            //gameUI.gameObject.SetActive(false);
            pauseUI.gameObject.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            isPaused = true;
            audioSource.PlayOneShot(pauseSFX);
        }
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        if (SceneManager.sceneCount == SceneManager.GetActiveScene().buildIndex + 1)
        {
            GoToMainMenu();
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}