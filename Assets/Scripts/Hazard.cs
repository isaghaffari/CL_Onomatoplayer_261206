using UnityEngine;

public class Hazard : MonoBehaviour
{

    Vector2 startPosition;
    public float speed = 3f;
    Rigidbody2D myBody;

    //replacing this with hazard type so i can choose betwen 3 types of hazards (ive added a chaser hazard)
    //public bool bounce; --------------- THIS WAS THE OLD ONE FROM KARINA'S LESSON
    public int hazardType;

    //replacing moveToObj bc the game manager can now pick random points w my code instead of having to place target
    //objs in the scene
   //public Transform moveToObj;
   public Vector2 endPosition;
   
   
    //changed move name to this because "move" is really common and this is  a clearer name for it, this is a part of
    //refactoring, cleaning things up
    //changed from vector3 to vector2 bc targetPosition now gets its values from endPosition and startPosition, which
    //are vector2's, instead of a Transform position, which is a vector3
    Vector2 targetPosition;
    
    //ref to the player so that the chaser knows where to go (set by the game manager)
    public Transform player;
    
    //ref to the game game manager so it can check the game state (set by game manager)
    public GameManager manager;
    
    //Chaser settings!!!
    
    //keeps chase speed lower than the players speed so that the player is able to escape it
    public float chaseSpeed = 3.5f;
    //if player gets this close to chaser, start chasing
    public float chaseRange = 3f;
    //if player gets this far away from chaser, stop chasing
    public float loseRange = 6f;
    //tells whether or not the chaser is following the player right now
    private bool isChasing = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
        myBody = GetComponent<Rigidbody2D>();

        targetPosition = endPosition;
    }

    //runs at  same rate as the physics engine, so the rigidbody movement will go here instead of Update function
    //from the class lesson
    void FixedUpdate()
    {
        //only move while the game is being played (gameState 1 is playing)
        if (manager.gameState == 1)
        {
            //chasers chase the player, everyone else moves along their path as usual
            if (hazardType == 2)
            {
                ChasePlayer();
            }
            else
            {
                MoveAlongPath();
            }
        }
    }

//moves toward the target and then take action once it has arrived at the player
    void MoveAlongPath()
    {
        //this is added from lesson to make sure the jump back to the start isn't undone by a move in the same step,
        //therefore letting the object return to where it is supposed to be
        //if hazard has almost teached the position of the target
        if (Vector2.Distance(myBody.position, targetPosition) < 0.1f)
        {
            //if this is a back-and-forth hazard
            if (hazardType == 1)
            {
                BounceBack();
            }
            else
            {
                RestartPosition();
            }
        }
        else
        {
            //otherwise keep moving toward the target
            StepTowards(targetPosition, speed);
        }
    }

    //this is a cleaner, more efficient version of creating bounce functions in Update!
    void BounceBack()
    {
        //if we were moving to the target object
        if (targetPosition == endPosition)
        {
            //change to move to our start position
            targetPosition = startPosition;
        }
        else
        {
            //otherwise, move to the target object
            targetPosition = endPosition;
        }
    }

    //jumps it back to starting position
    void RestartPosition()
    {
        //setting the rigidbody's position so that it is directly sent over (like teleporting)and we dont have to
        //watch it move step by step
        transform.position = startPosition;
        
    }
    
    //follows the player if they get close and stops following if the player gets far enough away
    void ChasePlayer()
    {
        //how far away the player is from the chaser
        float distanceToPlayer = Vector2.Distance(myBody.position, player.position);

        if (isChasing == false)
        {
            //not chasing yet...start this once the player gets close enough to the chaser
            if (distanceToPlayer < chaseRange)
            {
                isChasing = true;
            }
        }
        else
        {
            //currently chasing...if player gets far enough away, stop chasing
            if (distanceToPlayer > loseRange)
            {
                GoToRandomPosition();
            }
            else
            { 
                //continue following the power
                StepTowards(player.position, chaseSpeed);
            }
        }
    }
    
    //game manager will call this once the player reaches the goal, it is going to stop chaser
    public void StopChasing()
    {
        if (isChasing == true)
        {
            GoToRandomPosition();
        }
    }
    
    //this will stop chasing from happening currently and jump to a new random spot chosen by the game manager
    void GoToRandomPosition()
    {
        isChasing = false;
        myBody.position = manager.GetRandomPoint();
    }
    
    //moves one step toward a point (all of the hazards will use this one, unlike the one above)
    void StepTowards(Vector2 destination, float moveSpeed)
    {
        Vector2 newPosition = Vector2.MoveTowards(myBody.position, destination, moveSpeed * Time.fixedDeltaTime);
        myBody.MovePosition(newPosition);
    }
    
    //sets the hazards back to how it should be at the beginning of game
    //it is public so that the game manager call it it when a new round of the game starts
    public void ResetHazard()
    {
        myBody.position = startPosition;
        transform.position = startPosition;
        targetPosition = endPosition;
        isChasing = false;
    }
}
