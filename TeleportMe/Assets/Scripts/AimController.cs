using UnityEngine;
using UnityEngine.InputSystem;

public class AimController : MonoBehaviour
{
    [SerializeField] private InputActionReference TouchAnchor;

    [SerializeField] private float ReticuleTimer = 0.8f;
    [SerializeField] private GameObject ReticuleCollider;
    [SerializeField] private GameObject DirectionObject;
    [SerializeField] private GameObject ShotPointObject;
    [SerializeField] private GameObject BallPrefab;
    [SerializeField] private float forceNumber = 10f;

    public bool canTeleport = false;
    public Vector3 LandingOffset;
    private GameObject currentBall;
    private Rigidbody currentBallRigidBody;

    private float TimeOut;
    private void Awake()
    {

    }
    // Update is called once per frame
    void Update()
    {
        if (TimeOut < Time.time)
        {
            ReticuleCollider.SetActive(false);
        }
        if (Mouse.current.rightButton.wasPressedThisFrame && currentBall==null)
        {
            currentBall = Instantiate(BallPrefab, ShotPointObject.transform.position, ShotPointObject.transform.rotation);
            currentBallRigidBody = currentBall.GetComponent<Rigidbody>();
            currentBallRigidBody.AddForce(currentBall.transform.forward * forceNumber,ForceMode.Impulse);
        }
        TeleportToBall();
    }

    public void BopActivate(Vector3 pointer)
    {
        ReticuleCollider.transform.position = pointer;
        TimeOut = Time.time + ReticuleTimer;
        ReticuleCollider.SetActive(true);

        DirectionObject.transform.LookAt(ReticuleCollider.transform.position);
    }

    private void DoBopAction(InputAction.CallbackContext context)
    {
        //context.action#
        //
        //
        Debug.Log("Touch: " + TouchAnchor.action.ReadValue<Vector2>());

        Vector3 mouseFromScreen = TouchAnchor.action.ReadValue<Vector2>();
        mouseFromScreen.z = 5.0f;   // required depth
   
        mouseFromScreen = Camera.main.ScreenToWorldPoint(mouseFromScreen);
        Debug.Log("Point: " + mouseFromScreen);
        BopActivate(mouseFromScreen);

    }

    private void TeleportToBall()
    {

        if (currentBall == null)
            return;

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            if(Mathf.Abs(currentBallRigidBody.linearVelocity.x)<0.5 &&
                Mathf.Abs(currentBallRigidBody.linearVelocity.y) < 0.5 &&
                Mathf.Abs(currentBallRigidBody.linearVelocity.z) < 0.5)
            {
                transform.position = currentBall.transform.position + LandingOffset;
                Destroy(currentBall);
            }
        }
    }

    void OnEnable()
    {
        TouchAnchor.action.started += DoBopAction;
    }
    void OnDisable()
    {
        TouchAnchor.action.started -= DoBopAction;
    }
}
