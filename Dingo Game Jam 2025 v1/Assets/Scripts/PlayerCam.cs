using System.Collections;
using UnityEngine;

public class PlayerCam : MonoBehaviour
{
	[SerializeField] private float sensX;
	[SerializeField] private float sensY;
	[SerializeField] private Rigidbody rb;
	[SerializeField] private Transform cameraHolder;
	public Light flashLightSource;
	
	[Header("Flash light")] public Transform flashLight;
	[Header("REferences")]
	public Transform orientation;
	[SerializeField] private Transform cameraPos;
	private Camera playerCam;
	private float xRotation;
	private float yRotation;

	private void Start()
	{
		playerCam = GetComponentInChildren<Camera>();
		
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	public IEnumerator DoFov(float start, float end, float duration)
	{
		float elapsed = 0.0f;
		while (elapsed < duration)
		{
			playerCam.fieldOfView = Mathf.Lerp(start, end, elapsed / duration);
			elapsed += Time.deltaTime;
			yield return null;
		}

		playerCam.fieldOfView = end;
	}

	public IEnumerator DoTilt(float end, float duration)
	{
		float elapsed = 0.0f;
		while (elapsed < duration)
		{
			playerCam.transform.localRotation = Quaternion.Slerp(playerCam.transform.localRotation,
				Quaternion.Euler(playerCam.transform.localRotation.x,
					playerCam.transform.localRotation.y, end), elapsed / duration);
			elapsed += Time.deltaTime;
			yield return null;
		}

		playerCam.transform.localRotation = Quaternion.Euler(playerCam.transform.localRotation.x,
			playerCam.transform.localRotation.y, end);
	}

	private void Update()
	{
		float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
		float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

		yRotation += mouseX;
		xRotation -= mouseY;

		xRotation = Mathf.Clamp(xRotation, -89f, 89f);

		cameraHolder.transform.position = cameraPos.position;
		cameraHolder.transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
		orientation.rotation = Quaternion.Euler(0, yRotation, 0);

		flashLight.rotation = cameraHolder.rotation;
	}
}