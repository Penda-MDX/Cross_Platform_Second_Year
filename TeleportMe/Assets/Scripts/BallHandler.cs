using UnityEngine;

public class BallHandler : MonoBehaviour
{
    public int MaxBounces = 2;
    public float lifeTime = 3f;
    private int BounceCount = 0;
    private Rigidbody currentBody;
    private float timeToDie;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentBody = GetComponent<Rigidbody>();
        timeToDie = Time.time + lifeTime;
    }

    // Update is called once per frame
    void Update()
    {


        if (BounceCount >= MaxBounces)
        {
            currentBody.linearVelocity = Vector3.zero;
        }

        if (timeToDie < Time.time)
        {
            Destroy(gameObject);
        }
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        BounceCount++;
    }
}
