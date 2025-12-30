using UnityEngine;

public class CollectibleObject : MonoBehaviour
{
    [SerializeField] private float waterIncrease;
    [SerializeField] private float powerIncrease;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "PlayerObject")
        {
            if (waterIncrease != 0)
            {
                GameManager.instance.AddWater(waterIncrease);
            }
            if (powerIncrease != 0)
            {
                GameManager.instance.AddPower(powerIncrease);
            }
            Destroy(gameObject);
        }
    }
}