using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    public float mouseSensitivity = 500f;
    private float xRotation = 0f;
    private float yRotation = 0f;
    public float topClamp = -90f;
    public float bottomClamp = 90f;

    // Start is called before the first frame update
    void Start()
    {
        // Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        // Gettin the mouse inputs
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        // Rotation around x Axix
        xRotation -= mouseY;
        // Clamp the rotation
        xRotation = Mathf.Clamp(xRotation, topClamp, bottomClamp);
        // Rotation around y Axix
        yRotation += mouseX;
        // Apply rotation to our transform
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
}
