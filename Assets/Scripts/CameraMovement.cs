using Unity.VisualScripting;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public Transform cameraPos;

    private void Start()
    {
        transform.position = cameraPos.position;
    }
    // Update is called once per frame
    void Update()
    {
        transform.position = cameraPos.position;
    }
}
