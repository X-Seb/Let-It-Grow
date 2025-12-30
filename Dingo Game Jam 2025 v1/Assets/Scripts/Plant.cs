using UnityEngine;

public class Plant : MonoBehaviour
{
    [SerializeField] private GameObject plantModel;
    [SerializeField] private bool isPlayerNear;
    [SerializeField] private bool isPlantWatered;
    [SerializeField] private GameObject popupCanvas;
    [SerializeField] private float waterNeeded;

    private void Start()
    {
        plantModel.SetActive(false);
        popupCanvas.SetActive(false);
    }

    private void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.R) && !isPlantWatered)
        {
            GrowPlant();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "PlayerObject")
        {
            if (!isPlantWatered)
            {
                popupCanvas.SetActive(true);
            }
            isPlayerNear = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "PlayerObject")
        {
            popupCanvas.SetActive(false);
            isPlayerNear = false;
        }
    }

    private void GrowPlant()
    {
        plantModel.SetActive(true);
        popupCanvas.SetActive(false);
        GameManager.instance.AddWater(-waterNeeded);
        isPlantWatered = true;
        GameManager.instance.WateredPlant();
    }
}