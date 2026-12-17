using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] public float speed = 20.0f;
    public float turnSpeed = 45.0f;
    public float horizontalInput;
    public float forwardInput;
    public float verticalInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * horizontalInput);
        transform.Translate(Vector3.right * Time.deltaTime * speed * forwardInput);
        transform.Translate(Vector3.up * Time.deltaTime * speed * verticalInput);
    }
}
