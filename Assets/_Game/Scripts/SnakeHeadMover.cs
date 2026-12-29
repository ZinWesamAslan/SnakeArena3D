using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SnakeInput))]
public class SnakeHeadMover : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float turnStepDistance = 0.5f;
    [SerializeField] private Vector3 initialDirection = Vector3.forward;
    [SerializeField] private SnakeEffectManager effectManager;

    private Rigidbody rb;
    private SnakeInput snakeInput;
    private Vector3 lastStepPos;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        snakeInput = GetComponent<SnakeInput>();

        if (effectManager == null)
        {
            effectManager = GetComponentInParent<SnakeEffectManager>();
        }

        snakeInput.InitializeDirection(initialDirection);
        lastStepPos = transform.position;
    }

    private void FixedUpdate()
    {
        if (snakeInput == null)
        {
            return;
        }

        rb.angularVelocity = Vector3.zero;

        Vector3 flatPos = new Vector3(rb.position.x, 0f, rb.position.z);
        Vector3 flatStep = new Vector3(lastStepPos.x, 0f, lastStepPos.z);

        Vector3 dir = snakeInput.CurrentDirection;
        if (Vector3.Distance(flatPos, flatStep) >= turnStepDistance)
        {
            dir = snakeInput.ConsumeNextDirection();
            lastStepPos = rb.position;
        }

        float speedMultiplier = effectManager != null ? effectManager.GetSpeedMultiplier() : 1f;
        float finalSpeed = moveSpeed * speedMultiplier;

        // إجبار السرعة على محور واحد فقط (X أو Z) مع حفظ الجاذبية على Y
        Vector3 velocity = rb.velocity;
        velocity.x = dir.x * finalSpeed;
        velocity.z = dir.z * finalSpeed;
        rb.velocity = velocity;

        if (dir.sqrMagnitude > 0.001f)
        {
            transform.forward = dir;
        }
    }
}

/*
// 1. شرط isAlive
if (isAlive)
{
    Debug.Log("The player is active.");
}
else
{
    Debug.Log("The player is not active.");
}

// 2. الحصول على مكون Renderer
private Renderer objectRenderer;
void Start()
{
    objectRenderer = GetComponent<Renderer>();
}

// 3. Spin
using UnityEngine;
public class Spin : MonoBehaviour
{
    public float speed = 50f;
    void Update()
    {
        transform.Rotate(speed * Time.deltaTime, 0f, 0f);
    }
}

// 4. Move
using UnityEngine;
public class Move : MonoBehaviour
{
    public float speed = 5f;
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}

// 5. PositionLogger
using UnityEngine;
public class PositionLogger : MonoBehaviour
{
    void Update()
    {
        Debug.Log("Current Position: " + transform.position);
    }
}

// 6. TimedReporter
using UnityEngine;
public class TimedReporter : MonoBehaviour
{
    public float reportInterval = 1f;
    private float elapsedTime = 0f;
    void Update()
    {
        elapsedTime += Time.deltaTime;
        if (elapsedTime >= reportInterval)
        {
            Debug.Log("Current Position: " + transform.position);
            elapsedTime = 0f;
        }
    }
}

// 7. قيم Transform الابتدائية
void Start()
{
    Debug.Log("Starting position: " + transform.position);
    Debug.Log("Starting rotation: " + transform.eulerAngles);
    Debug.Log("Starting scale: " + transform.localScale);
}

// 8. LocalMover (Update)
using UnityEngine;
public class LocalMover : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    private void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}

// 9. أنماط Translate والفضاء (Local / World)
transform.Translate(Vector3.forward * speed * Time.deltaTime);
transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.Self);
transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.World);

// 10. LocalMover (FixedUpdate)
using UnityEngine;
public class LocalMover : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    private void FixedUpdate()
    {
        transform.position += transform.forward * speed;
    }
}


/*
// 1. Rotate مع Space.Self و Space.World
transform.Rotate(Vector3.up * angularSpeed * Time.deltaTime, Space.Self);
transform.Rotate(Vector3.up * angularSpeed * Time.deltaTime, Space.World);

// 2. TargetFollower
using UnityEngine;
public class TargetFollower : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float stopDistance = 0.1f;

    private void Update()
    {
        if (target == null)
            return;

        Vector3 displacement = target.position - transform.position;
        float distance = displacement.magnitude;
        if (distance <= stopDistance)
            return;

        Vector3 direction = displacement.normalized;
        transform.position += direction * speed * Time.deltaTime;
    }
}

// 3. إدخال متقطع (GetKeyDown)
void Update()
{
    if (Input.GetKeyDown(KeyCode.Space))
    {
        Debug.Log("Space was pressed this frame");
    }
}

// 4. GetKeyDown و GetKeyUp
if (Input.GetKeyDown(KeyCode.Space))
{
    Debug.Log("Jump requested");
}

if (Input.GetKeyUp(KeyCode.Space))
{
    Debug.Log("Space released");
}

// 5. FreeMovementController
using UnityEngine;
public class FreeMovementController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(x, 0f, z);
    }
}

// 6. TankController
using UnityEngine;
public class TankController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 120f;

    private void Update()
    {
        float moveInput = Input.GetAxis("Vertical");
        float turnInput = Input.GetAxis("Horizontal");

float moveAmount = moveInput * moveSpeed * Time.deltaTime;
        float turnAmount = turnInput * turnSpeed * Time.deltaTime;

        transform.Translate(0f, 0f, moveAmount, Space.Self);
        transform.Rotate(0f, turnAmount, 0f, Space.Self);
    }
}

// 7. AddForce في FixedUpdate
private Rigidbody rb;
private void Start()
{
    rb = GetComponent<Rigidbody>();
}
private void FixedUpdate()
{
    rb.AddForce(Vector3.forward * 10f);
}

// 8. AddForce مع ForceMode.Impulse
private void Update()
{
    if (Input.GetKeyDown(KeyCode.Space))
    {
        rb.AddForce(Vector3.up * 5f, ForceMode.Impulse);
    }
}

// 9. Collision Callbacks
void OnCollisionEnter(Collision collision)
{
    Debug.Log("Started touching: " + collision.gameObject.name);
}
void OnCollisionStay(Collision collision)
{
    Debug.Log("Still touching: " + collision.gameObject.name);
}
void OnCollisionExit(Collision collision)
{
    Debug.Log("Stopped touching: " + collision.gameObject.name);
}

// 10. Trigger Callbacks
void OnTriggerEnter(Collider other)
{
    Debug.Log("Entered trigger: " + other.gameObject.name);
}
void OnTriggerStay(Collider other)
{
    Debug.Log("Inside trigger: " + other.gameObject.name);
}
void OnTriggerExit(Collider other)
{
    Debug.Log("Exited trigger: " + other.gameObject.name);
}

private void OnCollisionEnter(Collision collision)
    {

        GameObject otherObj = collision.gameObject; // اما في تريغير مباشرة

        
        if (otherObj.CompareTag("Wall") || otherObj.CompareTag("Hazard")) 
        {
            
        }
    }


*/