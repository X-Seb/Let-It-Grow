using UnityEngine;
using System.Collections;

public class PlayRandomSFX : MonoBehaviour
{
    [SerializeField] private bool usePlayInsteadOfOneShot;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] sfx;
    [SerializeField] private float minWaitTime;
    [SerializeField] private float maxWaitTime;

    private void Start()
    {
        StartCoroutine(WaitThenPlaySFX());
    }

    private IEnumerator WaitThenPlaySFX()
    {
        yield return new WaitForSeconds(Random.Range(minWaitTime, maxWaitTime));
        if (usePlayInsteadOfOneShot)
        {
            audioSource.clip = sfx[Random.Range(0, sfx.Length)];
            audioSource.Play();
        }
        else
        {
            audioSource.PlayOneShot(sfx[Random.Range(0, sfx.Length)]);
            StartCoroutine(WaitThenPlaySFX());
        }
    }
}