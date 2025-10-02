using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class DroneAgent : Agent
{
    private Rigidbody rb;
    private DroneController controller;

    public GameObject landingPlatform;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private float previousDistanceToPlatform = 0f;
    private int stepCounter = 0;

    public override void Initialize()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<DroneController>();

        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    public override void OnEpisodeBegin()
    {
        transform.position = startPosition;
        transform.rotation = startRotation;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        previousDistanceToPlatform = Vector3.Distance(transform.position, landingPlatform.transform.position);
        stepCounter = 0;
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.position);                      
        sensor.AddObservation(landingPlatform.transform.position);      
        sensor.AddObservation(rb.linearVelocity);                       
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        stepCounter++;

        var discreteActions = actions.DiscreteActions;

        // ====== Översätt actions till DroneController-anrop ======
        switch (discreteActions[0])
        {
            case 1: controller.MoveUp(); break;
            case 2: controller.MoveDown(); break;
            default: controller.Hover(); break;
        }

        switch (discreteActions[1])
        {
            case 1: controller.MoveForward(); break;
            case 2: controller.MoveBackward(); break;
        }

        switch (discreteActions[2])
        {
            case 1: controller.MoveLeft(); break;
            case 2: controller.MoveRight(); break;
        }

        // ====== Rewards ======
        float distanceToPlatform = Vector3.Distance(transform.position, landingPlatform.transform.position);
        float deltaDistance = previousDistanceToPlatform - distanceToPlatform;

        if (stepCounter > 0)
        {
            AddReward(deltaDistance * 0.3f);
            if (deltaDistance < 0) AddReward(-0.05f);
        }

        previousDistanceToPlatform = distanceToPlatform;

        AddReward(-0.001f);

        if (transform.position.y < 0 || transform.position.y > 10 || distanceToPlatform > 10f)
        {
            AddReward(-1.0f);
            EndEpisode();
        }

        Debug.DrawLine(transform.position, landingPlatform.transform.position, Color.green);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var actions = actionsOut.DiscreteActions;

        // Vertikal
        if (Input.GetKey(KeyCode.W)) actions[0] = 1;
        else if (Input.GetKey(KeyCode.S)) actions[0] = 2;
        else actions[0] = 0;

        // Framåt/bakåt
        if (Input.GetKey(KeyCode.UpArrow)) actions[1] = 1;
        else if (Input.GetKey(KeyCode.DownArrow)) actions[1] = 2;
        else actions[1] = 0;

        // Vänster/höger
        if (Input.GetKey(KeyCode.LeftArrow)) actions[2] = 1;
        else if (Input.GetKey(KeyCode.RightArrow)) actions[2] = 2;
        else actions[2] = 0;
    }
private void OnCollisionEnter(Collision collision)
{
    if (collision.gameObject == landingPlatform)
    {
        AddReward(1.0f);
        Debug.Log("Landning! Episod avslutas.");
        EndEpisode();
    }
}
}
