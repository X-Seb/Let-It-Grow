using UnityEngine;

public class telephoneStop : MonoBehaviour
{
    public AudioSource myAudioSource;
    public AudioSource cryingAudioSource;
    public bool telephonedPlayed = false;
    public bool alreadyCried = false;
    public telephoneStop telephoneWall2;//
    public telephoneStop cryingWall; //
    public GameObject bathDoor1;
    public GameObject bathDoor2;
    public GameObject bathWall; //
    public telephoneStop bathDoorUnlock; //
    public GameObject finalDoor;



    public enum ColliderTypes {
        TelephoneWall2,
        CryingWall,
        BathWall,
        BathDoorUnlock,
    }
    public ColliderTypes colliderType = ColliderTypes.TelephoneWall2;
    private void OnTriggerEnter(Collider collider){
        if (collider.CompareTag("PlayerObject") && colliderType == ColliderTypes.TelephoneWall2)
        {
            myAudioSource.Stop();
            bathWall.SetActive(true);
            telephonedPlayed = true;
        }
        if (collider.CompareTag("PlayerObject") && telephonedPlayed)
        {
            if (colliderType == ColliderTypes.CryingWall && !alreadyCried)
            {
                if (!cryingAudioSource.isPlaying)
                    cryingAudioSource.Play();
                alreadyCried = true;
            }
        }

        if (collider.CompareTag("PlayerObject") && colliderType == ColliderTypes.BathWall)
        {
            bathDoor1.SetActive(false);
            bathDoor2.SetActive(false);
            Debug.Log(bathWall);
        }
        if (collider.CompareTag("PlayerObject") && colliderType == ColliderTypes.BathDoorUnlock)
        {
            finalDoor.SetActive(false);
        }
    }
}
