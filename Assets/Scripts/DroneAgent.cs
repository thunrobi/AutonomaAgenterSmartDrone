using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class DroneAgent : Agent
{
    private Rigidbody rb;
    private DroneController controller;

    public GameObject landingPlatform;
    public GameObject Cube;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector3 platformStartPos; 

    private float previousDistanceToPlatform = 0f;
    private bool hasCrossedCube = false;

    public bool randomizeStart = true;
    public float startRange = 2.0f;

    public float platformRange = 1.5f; 

    public override void Initialize()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<DroneController>();

        startPosition = transform.position;
        startRotation = transform.rotation;
        platformStartPos = landingPlatform.transform.position; 
    }

    public override void OnEpisodeBegin()
    {
        // Reset drönaren
        transform.rotation = startRotation;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;


        transform.position = startPosition;

        // Randomize plattform start position
        landingPlatform.transform.position = platformStartPos + new Vector3(
            Random.Range(-platformRange, platformRange),
            0f,
            Random.Range(-platformRange, platformRange)
        );

        previousDistanceToPlatform = Vector3.Distance(transform.position, landingPlatform.transform.position);
        hasCrossedCube = false;
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Relativa positioner
        Vector3 relPlatform = landingPlatform.transform.position - transform.position;
        Vector3 relCube = Cube.transform.position - transform.position;

        // Observationer
        sensor.AddObservation(relPlatform);  
        sensor.AddObservation(relCube);     
        sensor.AddObservation(transform.position.y - Cube.transform.position.y); 
        sensor.AddObservation(rb.linearVelocity); 
        sensor.AddObservation(hasCrossedCube ? 1f : 0f); 
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        var discreteActions = actions.DiscreteActions;

        // Actions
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

        // Reward logiken
        float distanceToPlatform = Vector3.Distance(transform.position, landingPlatform.transform.position);

        
        if (!hasCrossedCube)
        {
            float distToCube = Vector3.Distance(transform.position, Cube.transform.position);
            AddReward(-0.001f * distToCube); 
        }

       
        if (!hasCrossedCube && transform.position.z > Cube.transform.position.z + 0.5f)
        {
            hasCrossedCube = true;
            AddReward(1.0f); 
        }

       
        if (hasCrossedCube)
        {
            float delta = previousDistanceToPlatform - distanceToPlatform;
            AddReward(delta * 0.1f);

            
            if (distanceToPlatform < 1.0f)
                AddReward(0.05f);

            if (transform.position.y > landingPlatform.transform.position.y &&
                distanceToPlatform < 1.5f)
            {
                AddReward(-0.001f * (transform.position.y - landingPlatform.transform.position.y));
            }
        }

   
        AddReward(-0.0005f);

    
        if (transform.position.y < Cube.transform.position.y &&
            Mathf.Abs(transform.position.z - Cube.transform.position.z) < 0.5f)
        {
            AddReward(-0.3f);
        }

        if (distanceToPlatform > 30f || transform.position.y > 25f)
        {
            AddReward(-0.5f);
            EndEpisode();
        }

       
        if (transform.position.y < 0)
        {
            AddReward(-1f);
            EndEpisode();
        }

        previousDistanceToPlatform = distanceToPlatform;

        Debug.DrawLine(transform.position, landingPlatform.transform.position, Color.green);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == landingPlatform)
        {
            AddReward(4.0f); 
            EndEpisode();
        }
        else if (collision.gameObject == Cube)
        {
            AddReward(-1.0f);
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var actions = actionsOut.DiscreteActions;

     
        if (Input.GetKey(KeyCode.W)) actions[0] = 1;
        else if (Input.GetKey(KeyCode.S)) actions[0] = 2;
        else actions[0] = 0;

      
        if (Input.GetKey(KeyCode.UpArrow)) actions[1] = 1;
        else if (Input.GetKey(KeyCode.DownArrow)) actions[1] = 2;
        else actions[1] = 0;

      
        if (Input.GetKey(KeyCode.LeftArrow)) actions[2] = 1;
        else if (Input.GetKey(KeyCode.RightArrow)) actions[2] = 2;
        else actions[2] = 0;
    }
}
