using UnityEngine;

// simple character controller that moves and toggles enhanced vision via keyboard input
public class DemoController : MonoBehaviour
{
    [SerializeField]
    private float rotationSpeed = 3.0f;
    [SerializeField]
    private float moveSpeed = 8.0f;
    private Rigidbody rb;
    private float moveInput = 0.0f;
    private float rotationInput = 0.0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        // toggle enhanced vision when E is pressed
        if (Input.GetKeyDown(KeyCode.E))
        {
            EnhancedVisionManager.Instance.ToggleEnhancedVision(
                !EnhancedVisionManager.Instance.EnhancedVisionOn);
        }
        
        // get input - rotation with a/d or left/right arrows
        rotationInput = 0.0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) rotationInput--;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) rotationInput++;

        // get input - forward/backward movement with w/s or up/down arrows
        moveInput = 0.0f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) moveInput--;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) moveInput++;
    }

    private void FixedUpdate()
    {
        // multiply quaternions to add rotations
        Quaternion rot = rb.rotation;
        rot *= Quaternion.Euler(0, rotationInput * rotationSpeed, 0);
        rb.MoveRotation(rot);

        // move forward/backward
        Vector3 pos = transform.position;
        pos += transform.forward * moveInput * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(pos);
    }
}
