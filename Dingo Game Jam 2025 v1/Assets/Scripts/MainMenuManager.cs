using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    // UI
    [SerializeField] private CanvasGroup mainMenuUI;
    [SerializeField] private CanvasGroup creditsUI;
    [SerializeField] private CanvasGroup howToPlayUI;

    // Corridor Chunks
    [SerializeField] private GameObject[] corridors; // each has a length of 15

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip buttonPressSFX;
    [SerializeField] private AudioClip backButtonPressSFX;
    [SerializeField] private AudioClip playPressSFX;

    private void Start()
    {
        mainMenuUI.gameObject.SetActive(true);
        creditsUI.gameObject.SetActive(false);
        howToPlayUI.gameObject.SetActive(false);

        Instantiate(GetRandomCorridor(), new Vector3(0, 0, 0), Quaternion.identity);
        Instantiate(GetRandomCorridor(), new Vector3(0, 0, 15), Quaternion.identity);
        StartCoroutine(WaitThenSpawnRoom());
    }

    public void Play()
    {
        SceneManager.LoadScene(1);
        audioSource.PlayOneShot(playPressSFX);
    }

    public void PlayBackSFX()
    {
        audioSource.PlayOneShot(backButtonPressSFX);
    }

    public void PlayButtonSFX()
    {
        audioSource.PlayOneShot(buttonPressSFX);
    }

    private GameObject GetRandomCorridor()
    {
        return corridors[Random.Range(0, corridors.Length)];
    }

    private IEnumerator WaitThenSpawnRoom()
    {
        yield return new WaitForSeconds(30);
        Instantiate(Instantiate(GetRandomCorridor(), new Vector3(0, 0, 15), Quaternion.identity));
        StartCoroutine(WaitThenSpawnRoom());
    }
}