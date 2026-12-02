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
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            GameObject currentBall = Instantiate(BallPrefab, ShotPointObject.transform.position, ShotPointObject.transform.rotation);
            Rigidbody rb = currentBall.GetComponent<Rigidbody>();
            rb.AddForce(currentBall.transform.forward * forceNumber,ForceMode.Impulse);
        }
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

    void OnEnable()
    {
        TouchAnchor.action.started += DoBopAction;
    }
    void OnDisable()
    {
        TouchAnchor.action.started -= DoBopAction;
    }
}
