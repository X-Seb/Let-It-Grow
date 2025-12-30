using UnityEngine;
using TMPro;

public class WinConditionObject : MonoBehaviour
{
    [SerializeField] private bool isUnlocked = false;
    [SerializeField] private GameObject model;
    [SerializeField] private TextMeshProUGUI text;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "PlayerObject" && isUnlocked)
        {
            GameManager.instance.Win();
        }
    }

    public void UpdateText(int plantsLeft)
    {
        text.text = "You need to relax more. :)\n\nWater " + plantsLeft + " more plants to escape.";
    }

    public void UnlockExit()
    {
        isUnlocked = true;
        text.gameObject.SetActive(false); // Deactivate locked text
        model.SetActive(false); // open gate!
    }
}