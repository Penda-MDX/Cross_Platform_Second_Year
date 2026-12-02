using UnityEngine;

public class BallHandler : MonoBehaviour
{
    public int MaxBounces = 2;
    
    public Vector3 LandingOffset;
    public float waitTime = 0.5f;

    private int BounceCount = 0;
    private Rigidbody currentBody;
    private bool isDead = false;
    private float timeToDie;
    private GameObject aimPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentBody = GetComponent<Rigidbody>();
        aimPoint = GameManager.Instance.controller.gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead && timeToDie < Time.time)
        {
            Destroy(gameObject);
        }

        if (BounceCount >= MaxBounces)
        {
            currentBody.linearVelocity = Vector3.zero;

            aimPoint.transform.position = transform.position + LandingOffset;
            timeToDie = Time.time + waitTime;
            isDead = true;
        }
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        BounceCount++;
    }
}
