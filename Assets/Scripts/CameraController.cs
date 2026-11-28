using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float rotationSpeed = 2f;
    public Transform followTaraget;
    [SerializeField] float distance = 5f;

    public float minVerticalAngle = -45;
    public float maxVerticalAngle = 45;
    public Vector2 framingOffset;

    float rotationX;
    float rotationY;

    private void Start()
    {
        Cursor.visible=false;
        Cursor.lockState = CursorLockMode.Locked;

    }
    private void Update()
    {
        rotationX += Input.GetAxis("Mouse Y")*rotationSpeed;
        rotationX=Mathf.Clamp(rotationX, minVerticalAngle, maxVerticalAngle);
        rotationY += Input.GetAxis("Mouse X")*rotationSpeed;

        var targetRotation=Quaternion.Euler(rotationX,rotationY,0);
        var focusPosition=followTaraget.position+new Vector3(framingOffset.x,framingOffset.y);

        transform.position=focusPosition-targetRotation*new Vector3(0,0,distance);
        transform.rotation=targetRotation;
    }

    public Quaternion PlanarRotation => Quaternion.Euler(0, rotationY, 0);
}
