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
    private int nearPlatformSteps = 0;

    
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
        nearPlatformSteps = 0;
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Relativ position till plattformen
        Vector3 relativePos = landingPlatform.transform.position - transform.position;
        sensor.AddObservation(relativePos);
        sensor.AddObservation(rb.linearVelocity);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        stepCounter++;

        var discreteActions = actions.DiscreteActions;

        // === Actionkontroller ===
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

        // === Belöningssystem ===
        float distanceToPlatform = Vector3.Distance(transform.position, landingPlatform.transform.position);
        float deltaDistance = previousDistanceToPlatform - distanceToPlatform;

        // 1️⃣ Belöna rörelse mot plattformen
        AddReward(deltaDistance * 1.0f);

        // 2️⃣ Straffa för att röra sig bort
        if (deltaDistance < 0)
            AddReward(-0.02f);

        // 3️⃣ Räkna steg nära plattformen
        if (distanceToPlatform < 1.0f)
        {
            nearPlatformSteps++;
            // Straffa lite för att stå still länge utan att landa
            if (nearPlatformSteps > 40)
                AddReward(-0.005f);
        }
        else
        {
            nearPlatformSteps = 0;
        }

        // 4️⃣ Straff för ogiltiga positioner
        if (transform.position.y < 0)
        {
            AddReward(-0.5f);
            EndEpisode();
        }
        else if (transform.position.y > 15 || distanceToPlatform > 15f)
        {
            AddReward(-0.2f);
            EndEpisode();
        }

        // 5️⃣ Liten straff per steg (för att undvika att stå still)
        AddReward(-0.0005f);

        previousDistanceToPlatform = distanceToPlatform;

        Debug.DrawLine(transform.position, landingPlatform.transform.position, Color.green);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var actions = actionsOut.DiscreteActions;

        // Vertikal rörelse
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
            AddReward(3.0f);

            EndEpisode();
        }
    }
}
