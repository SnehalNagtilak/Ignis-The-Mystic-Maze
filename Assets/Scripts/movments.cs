using UnityEngine;

public class movments : MonoBehaviour
{
    public float xRotation = 0;
    public float mouseSensitivity = 100f;
    public Transform PlayerBody;
    public GameObject wand;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X")*mouseSensitivity*Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation+= mouseX;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(0, xRotation, 0);

        PlayerBody.Rotate(Vector3.up * mouseX);
    }
}
