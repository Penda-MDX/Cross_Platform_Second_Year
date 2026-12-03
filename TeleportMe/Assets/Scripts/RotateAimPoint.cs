using UnityEngine;
using UnityEngine.InputSystem;

public class RotateAimPoint : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 90f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 rotationVector = new Vector3(0, 0, 0);

        if (Keyboard.current.wKey.isPressed)
        {
            rotationVector.x = +1f;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            rotationVector.x = -1f;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            rotationVector.y = -1f;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            rotationVector.y = +1f;
        }

        transform.eulerAngles += rotationVector * rotateSpeed * Time.deltaTime;
    }
}
