using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{

    // i need two speed floats for when i get the powerups, the lesson plan only had the one speed
    public float normalSpeed = 5f;
    public float boostedSpeed = 8f;

    InputAction moveAction;

    Rigidbody2D myBody;

    Vector2 startPosition;


    //sfx for each player interaction
    public AudioClip hitSound;
    public AudioClip goalSound;
    public AudioClip powerUpSound;

    //ref to the game manager...it allows the player to tell the game manager that something has happened and it also
    //allows the player check what state the game is currently in
    public GameManager manager;

    AudioSource myCDPlayer;

    //tracks which direction the arrow/wasd keys are moving (negative and positive)
    Vector2 moveInput;
    float currentSpeed;

    //the edges of the screen the player can't go past (set these in the Inspector)
    //public so the game manager can use them to keep hazards on screen too
    public float minX;
    public float maxX;
    public float minY;
    public float maxY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        myBody = GetComponent<Rigidbody2D>();
        startPosition = transform.position;

        //set the ref to the audio source on the player
        //AS A REMINDER: get component looks for a component on this same object in the inspector (like rigidbody2d or
        //audiosource). if player doesnt have that component, the variable will stay empty and an error will occur.
        myCDPlayer = GetComponent<AudioSource>();
        currentSpeed = normalSpeed;

    }

    // Update is called once per frame
    void Update()
    {
        //moving the player with default input keys but using moveInput instead of just input so that fixed update
        //can also read/use it
        //this specific line reads which direction the keys are pushing
        //(no "Vector2" in front, so it saves into the moveInput variable at the top of the script)
        moveInput = moveAction.ReadValue<Vector2>();

        //getting rid of these from karina's lesson to do the above instead.
            //Vector2 newPosition = new Vector2(transform.position.x, transform.position.y);
            //newPosition += input * speed * Time.fixedDeltaTime;
            //myBody.MovePosition(newPosition);
    }

    void FixedUpdate()
    {
        //only move while the game is being played (game state 1 = playing)
        if (manager.gameState == 1)
        {
            MovePlayer();
        }
    }

    //moves the player in the direction that the keys are pushing
    void MovePlayer()
    {
        //start from where the player is right now
        Vector2 newPosition = myBody.position;
        //add one step of movement: direction * speed * time
        newPosition += moveInput * currentSpeed * Time.fixedDeltaTime;

        //if that new spot is off screen, pull it back inside
        newPosition = KeepInsideScreen(newPosition);

        //move the rigidbody to the new spot
        myBody.MovePosition(newPosition);
    }

    //takes a position (in case its off screen) and gives back a version of it that is inside the screen
    Vector2 KeepInsideScreen(Vector2 position)
    {
        //clamp = if its below the min, use the min. if its above max, use max
        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);

        //sends fixed position back to whoever called this function
        return position;
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        //only count overlaps while game is being played
        if (manager.gameState == 1)
        {
            //check tag of the thing that player touched and call that directed function
            if (other.CompareTag("Hazard"))
            {
                HitHazard();
            }
            else if (other.CompareTag("Goal"))
            {
                AchievedGoal();
            }
            else if (other.CompareTag("PowerUp"))
            {
                //pass along the power up object so it can be turned off
                CollectPowerUp(other.gameObject);
            }
        }
    }

    //this is for what happens when the player collides with a Hazard object
    void HitHazard()
    {
        PlaySound(hitSound);
        ResetPlayer();
        //tell the game manager (it will bring the power up back)
        manager.OnPlayerHitHazard();
    }

    //what happens when the player gets to goal
    void AchievedGoal()
    {
        PlaySound(goalSound);
        ResetPlayer();
        //tells the game manager to add a point, bring power up back, and send away chasers
        manager.OnPlayerReachedGoal();
    }

    //what happens when player collides with a power up object
    void CollectPowerUp(GameObject powerUp)
    {
        PlaySound(powerUpSound);
        //speed up player
        currentSpeed = boostedSpeed;
        //hide the power up object (and the game manager will bring it back on when the player resets)
        powerUp.SetActive(false);
    }

    //sends player back to the start and takes away speed boost
    //it is public so that the game manager can call it when a new game round begins
    public void ResetPlayer()
    {
        myBody.position = startPosition;
        transform.position = startPosition;

        //stop any leftover movement
        myBody.linearVelocity = Vector2.zero;

        //make player go back to normal speed (get rid of power up boost speed)
        currentSpeed = normalSpeed;
    }

    //play sfx that i have put in the inspector
    void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            //plays the audio clip once through the audio source. i am using this instead of just "Play" bc it allows
            //sounds to overlap and play multiple sounds at once from the same audio source!! very cool
            myCDPlayer.PlayOneShot(clip);
        }
    }
}