using UnityEngine;

public class soundAppartment : MonoBehaviour
{
    public AudioSource myAudioSource;
    public GameObject telephoneWall1;
    public bool isAlreadyRang = false;
    private void OnTriggerEnter(Collider collider){
        if (collider.CompareTag("PlayerObject") && !isAlreadyRang)
        {
           myAudioSource.Play();
           isAlreadyRang = true;
        }
    }
}
