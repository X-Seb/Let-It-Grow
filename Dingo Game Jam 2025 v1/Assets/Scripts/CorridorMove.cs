using UnityEngine;

public class CorridorMove : MonoBehaviour
{
    [SerializeField] private Vector3 moveSpeed;

    private void Update()
    {
        transform.Translate(moveSpeed * Time.deltaTime);
    }
}