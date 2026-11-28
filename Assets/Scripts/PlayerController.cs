using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public CameraController cameraController;
    public float moveSpeed = 10f;
    public float rotationSpeed=500f;
    Quaternion targetRotation;
    Animator animator;
    private void Awake()
    {
        cameraController =Camera.main.GetComponent<CameraController>();
        animator = GetComponent<Animator>();
    }
    private void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        float moveAmount = Mathf.Clamp01(Mathf.Abs(h) + Mathf.Abs(v));
        var moveInput = (new Vector3(h, 0, v)).normalized;

        var moveDir = cameraController.PlanarRotation* moveInput;
        if (moveAmount > 0)
        {
            transform.position += moveDir * moveSpeed * Time.deltaTime;
            targetRotation=Quaternion.LookRotation(moveDir);
        }

        transform.rotation = Quaternion.RotateTowards(transform.rotation,targetRotation,
                                                        rotationSpeed*Time.deltaTime);

        animator.SetFloat("moveAmount", moveAmount);
    }
}
