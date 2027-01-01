using Unity.Hierarchy;
using UnityEngine;

public class PlayerCam : MonoBehaviour
{
    //create variable for mouse sensitivities
    public float sensX;
    public float sensY;
    //create variable for player orientation
    public Transform orientation;
    //create variable for x and y rotation
    float xRotation;
    float yRotation;

    private void Start()
    {
        //lock the cursor to screen center and hide it visually
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        //get the mouse movement input multiplied by the sensitivities and then multiply by real time to stop frame rate interference
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;
        //set the rotation of the camera based on the mouse movement input
        yRotation += mouseX;
        xRotation -= mouseY;
        //clamp the x rotation to stop the camera from going past 90 degrees up or down
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        //apply the rotation to the camera and player orientation
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }
}
