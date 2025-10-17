using UnityEngine;

public class DroneController : MonoBehaviour
{
    Rigidbody rb;
    public float UpThrust = 10.5f;
    public float DownThrust = 9.1f;
    public float TurnAngle = 3;

    float backForth = 0;
    float leftRight = 0;
    float Thrust = 9.82f;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {

        transform.rotation = Quaternion.Euler(backForth, 0, leftRight);

        // defaultvärden (hover)
        Thrust = 9.82f;
        backForth = 0;
        leftRight = 0;

        // tangentbordskontroller
        if (Input.GetKey(KeyCode.W)) MoveUp();
        if (Input.GetKey(KeyCode.S)) MoveDown();
        if (Input.GetKey(KeyCode.LeftArrow)) MoveLeft();
        if (Input.GetKey(KeyCode.RightArrow)) MoveRight();
        if (Input.GetKey(KeyCode.UpArrow)) MoveForward();
        if (Input.GetKey(KeyCode.DownArrow)) MoveBackward();
    }

    private void FixedUpdate()
    {
        rb.AddRelativeForce(0, Thrust, 0);
        transform.rotation = Quaternion.Euler(backForth, 0, leftRight);
    }

    // Publika styrmetoder som anropas av agenten
    public void MoveUp()        => Thrust = UpThrust;
    public void MoveDown()      => Thrust = DownThrust;
    public void MoveForward()   => backForth = TurnAngle;
    public void MoveBackward()  => backForth = -TurnAngle;
    public void MoveLeft()      => leftRight = TurnAngle;
    public void MoveRight()     => leftRight = -TurnAngle;

    // Hover (stillastående thrust)
    public void Hover()         => Thrust = 9.82f;
}
