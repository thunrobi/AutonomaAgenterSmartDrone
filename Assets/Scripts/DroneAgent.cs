using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class DroneAgent : Agent
{
    private Rigidbody rb;

    public GameObject landingPlatform;

    private Vector3 startPosition;
    private Quaternion startRotation;

    public float upThrust = 10.5f;
    public float downThrust = 9.1f;
    public float turnAngle = 3f;

    private float thrust = 9.82f;
    private float backForth = 0f;
    private float leftRight = 0f;

    private float previousDistanceToPlatform = 0f;
    private int stepCounter = 0;

    public override void Initialize()
    {
        rb = GetComponent<Rigidbody>();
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
        sensor.AddObservation(transform.position);                      // Drönarens position
        sensor.AddObservation(landingPlatform.transform.position);      // Plattformens position
        sensor.AddObservation(rb.linearVelocity);                             // Hastighet
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        stepCounter++; // Räkna steg

        var discreteActions = actions.DiscreteActions;

        // ===== STYRNING =====
        int verticalAction = discreteActions[0];
        if (verticalAction == 1)
            thrust = upThrust;
        else if (verticalAction == 2)
            thrust = downThrust;
        else
            thrust = 9.82f;


        int forwardBackwardAction = discreteActions[1];
        if (forwardBackwardAction == 1)
            backForth = turnAngle;
        else if (forwardBackwardAction == 2)
            backForth = -turnAngle;
        else
            backForth = 0;

        int leftRightAction = discreteActions[2];
        if (leftRightAction == 1)
            leftRight = turnAngle;
        else if (leftRightAction == 2)
            leftRight = -turnAngle;
        else
            leftRight = 0;

        // Rotera och applicera kraft
        transform.rotation = Quaternion.Euler(backForth, 0, leftRight);
        rb.AddRelativeForce(0, thrust, 0);

        // ===== REWARDS =====
        float distanceToPlatform = Vector3.Distance(transform.position, landingPlatform.transform.position);
        float deltaDistance = previousDistanceToPlatform - distanceToPlatform;

        if (stepCounter > 0)
        {
            AddReward(deltaDistance * 0.3f);  // Större belöning för närmande
            if (deltaDistance < 0)
            {
                AddReward(-0.05f); // Straff för att flytta sig bort från målet
            }
        }

        previousDistanceToPlatform = distanceToPlatform;

        // Liten konstant negativ reward per steg
        AddReward(-0.001f);

        // Avbryt om vi åker för långt eller för högt
        if (transform.position.y < 0 || transform.position.y > 50 || distanceToPlatform > 60f)
        {
            AddReward(-1.0f);
            EndEpisode();
        }

        // Debug-linje för att visa riktning mot målet (valfritt)
        Debug.DrawLine(transform.position, landingPlatform.transform.position, Color.green);

    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var actions = actionsOut.DiscreteActions;

        // Vertikal styrning (W/S)
        if (Input.GetKey(KeyCode.W))
            actions[0] = 1;
        else if (Input.GetKey(KeyCode.S))
            actions[0] = 2;
        else
            actions[0] = 0;

        // Framåt/bakåt (↑/↓)
        if (Input.GetKey(KeyCode.UpArrow))
            actions[1] = 1;
        else if (Input.GetKey(KeyCode.DownArrow))
            actions[1] = 2;
        else
            actions[1] = 0;

        // Vänster/höger (←/→)
        if (Input.GetKey(KeyCode.LeftArrow))
            actions[2] = 1;
        else if (Input.GetKey(KeyCode.RightArrow))
            actions[2] = 2;
        else
            actions[2] = 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == landingPlatform)
        {
            AddReward(1.0f);
            Debug.Log("Landning! Episod avslutas.");
            EndEpisode();
        }
    }
}
