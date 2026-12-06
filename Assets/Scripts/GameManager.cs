using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GameManager : MonoBehaviour
{
    //the ONE hazard prefab (the Hazard script decides how each copy behaves)
    public GameObject hazardPrefab;
    //reference to the player's script (drag the Player object in here)
    public PlayerControl player;
    //the power-up object in the scene (there's only one)
    public GameObject powerUp;

    //how many of each hazard type to make
    public int returnHazardCount = 3;
    public int bounceHazardCount = 3;
    public int chaserHazardCount = 1;

    //dont put a hazard closer than this to my player at any point
    public float safeDistance = 3f;

    //tracks what part of game we are in. it is public so hazards can detect it
    //0 = start screen, 1 = playing, 2 = end screen
    public int gameState = 0;

    //this is the array that will track every hazard that is made
    private Hazard[] hazards;
    
    public float roundLength = 30f;
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text messageText;
    
    public float offScreenDistance = 3f;
    
    //so i can change chaser sprite to be different from hazard sprite
    public Sprite chaserSprite;
    
    //score for this round and time left in round
    private int score;
    private float timeLeft;
    
    //ref to space bar input
    private InputAction startAction;

    public TMP_Text[] topScoreTexts;
    
    //best 5 scores with the biggest first on the list
    private int[] topScores = new int[5];
    private int roundsPlayed = 0;
    
    //THESE ARE FOR FLASH WHEN PLAYER IS HIT
    //the red square that covers the screen when the player gets hit
    public GameObject redFlash;
    //how long the whole flash lasts, fade in + fade out (in seconds)
    public float flashLength = 0.3f;
    //how see-through the flash is at its strongest (0 = invisible, 1 = solid red)
    public float maxAlpha = 0.4f;
    //counts down while the flash is showing
    private float flashTimer = 0;
    //reference to the red square's sprite renderer, so it can change  color
    private SpriteRenderer flashRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //set the space bar input
        startAction = InputSystem.actions.FindAction("Jump");
        
        //make all the hazards
        SpawnHazards();
        
        //begin on the start screen
        ShowStartScreen();

        //set the reference to the red square's sprite renderer
        flashRenderer = redFlash.GetComponent<SpriteRenderer>();
        //make sure  flash is hidden when the game begins
        redFlash.SetActive(false);
    }

    void Update()
    {
        if (flashTimer > 0)
        {
            flashTimer -= Time.deltaTime;
            UpdateFlash();
        }
        
        if (gameState == 0)
        {
            if (startAction.WasPressedThisFrame())
            {
                StartPlaying();
            }
        }
        else if (gameState == 1)
        {
            CountDown();
        }
        else if (gameState == 2)
        {
            if (startAction.WasPressedThisFrame())
            {
                GoToStartScreen();
            }
        }
    }

    //makes every hazard with a for loop and saves each one in the array
    void SpawnHazards()
    {
        //how many hazards needed
        int totalHazards = returnHazardCount + bounceHazardCount + chaserHazardCount;

        //make an empty array with one spot for each hazard
        hazards = new Hazard[totalHazards];

        for (int i = 0; i < totalHazards; i++)
        {
            //make a copy of the prefab at a random spot
            GameObject newObj = Instantiate(hazardPrefab, GetRandomPoint(), Quaternion.identity);
            //get the copy's Hazard script so we can fill in its variables
            Hazard newHazard = newObj.GetComponent<Hazard>();

            //this will pick the type based on where the game is in the loop, it is replacing "randomNum" and targets
            //with 3, 3, 1: i = 0-2 are type 0, i = 3-5 are type 1, i = 6 is type 2
            if (i < returnHazardCount)
            {
                newHazard.hazardType = 0;
            }
            else if (i < returnHazardCount + bounceHazardCount)
            {
                newHazard.hazardType = 1;
            }
            else
            {
                newHazard.hazardType = 2;

                //give the chaser its own picture
                newObj.GetComponent<SpriteRenderer>().sprite = chaserSprite;
            }

            //fill in the rest of the hazard's variables
            newHazard.endPosition = GetRandomPoint();
            newHazard.player = player.transform;
            //GetComponent on this object finds this same GameManager script
            newHazard.manager = GetComponent<GameManager>();
            
            //return and back-and-forth hazards start off screen (the chaser stays on screen)
            if (newHazard.hazardType != 2)
            {
                //this will pick a random side, 0 is left, 1 right, 2 bottom, 3 top)
                int startSide = Random.Range(0, 4);
                
                //moves hazard off screen on that side
                newObj.transform.position = GetEdgePoint(startSide);
                newHazard.endPosition = GetEdgePoint(GetOppositeSide(startSide));
            }

            //this saves the hazard in the array
            hazards[i] = newHazard;
        }
    }

    //this gives back a random point on screen that isnt super close to the player and it uses same screen edges
    //inputted into the player so that hazards stay on screen as well
    //it is public so that the chaser can also use it
    public Vector2 GetRandomPoint()
    {
        Vector2 point;
        point.x = Random.Range(player.minX, player.maxX);
        point.y = Random.Range(player.minY, player.maxY);

        //if point is too close to the player, game will pick a new one (tries up to 10 times)
        for (int i = 0; i < 10; i++)
        {
            if (Vector2.Distance(point, player.transform.position) < safeDistance)
            {
                point.x = Random.Range(player.minX, player.maxX);
                point.y = Random.Range(player.minY, player.maxY);
            }
        }

        return point;
    }

    //gives back a random point just off screen on the chosen side
    //0 = left, 1 = right, 2 = bottom, 3 = top
    Vector2 GetEdgePoint(int side)
    {
        //start with a random point on screen
        Vector2 point;
        point.x = Random.Range(player.minX, player.maxX);
        point.y = Random.Range(player.minY, player.maxY);

        //then push it past the chosen edge
        if (side == 0)
        {
            point.x = player.minX - offScreenDistance;  //left
        }
        else if (side == 1)
        {
            point.x = player.maxX + offScreenDistance;  //right
        }
        else if (side == 2)
        {
            point.y = player.minY - offScreenDistance;  //bottom
        }
        else
        {
            point.y = player.maxY + offScreenDistance;  //top
        }

        return point;
    }

    //gives back the side across from the one given (left <-> right, bottom <-> top)
    int GetOppositeSide(int side)
    {
        if (side == 0)
        {
            return 1;
        }
        else if (side == 1)
        {
            return 0;
        }
        else if (side == 2)
        {
            return 3;
        }
        else
        {
            return 2;
        }
    }

    void GoToStartScreen()
    {
        player.ResetPlayer();
        ResetAllHazards();
        powerUp.SetActive(true);
        ShowStartScreen();
    }

    void ShowStartScreen()
    {
        gameState = 0;
        score = 0;
        timeLeft = roundLength;

        messageText.text = "Welcome to Onomatoplayer. Press Space to Begin.";
        UpdateScoreText();
        UpdateTimerText();
        HideTopScores();
    }

    void StartPlaying()
    {
        gameState = 1;
        //this will hide the message from above
        messageText.text = "";
    }

    void CountDown()
    {
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0)
        {
            timeLeft = 0;
            EndGame();
        }

        UpdateTimerText();
    }

    void EndGame()
    {
        gameState = 2;
        //save the score FIRST, so this round shows up in the top 5 and the high score
        SaveScore();

        messageText.text = "time's up! press space to play again!";
        ShowTopScores();
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score + " High Score: " + topScores[0];
    }

    void UpdateTimerText()
    {
        //mathf.ceil rounds up to a whole number so player wont see 3.198357698027651
        timerText.text = "Time: " + Mathf.Ceil(timeLeft);
    }

    void SaveScore()
    {
        roundsPlayed++;
        
        //score that is being added to the list
        int newScore = score;
        
        //go down the list from the top to the bottom
        for (int i = 0; i < 5; i++)
        {
            if (newScore > topScores[i])
            {
                int oldScore = topScores[i];
                topScores[i] = newScore;
                newScore = oldScore;
            }
        }
    }

    void ShowTopScores()
    {
        for (int i = 0; i < 5; i++)
        {
            if (i < roundsPlayed)
            {
                //arrays start counting at 0, but looks better to start at 1. So spot 0 shows as "1."
                topScoreTexts[i].text = (i + 1) + ". " + topScores[i];
            }
            else
            {
                topScoreTexts[i].text = "";
            }
        }
    }

    void HideTopScores()
    {
        for (int i = 0; i < 5; i++)
        {
            topScoreTexts[i].text = "";
        }
    }
    
    //note for above: At the very beginning, the hazards don't need resetting because they were just made.
    //So Start only calls ShowStartScreen. After a round, GoToStartScreen resets everything first, then calls
    //ShowStartScreen.

    //the player hit a hazard
    public void OnPlayerHitHazard()
    {
        //bring the power-up back
        powerUp.SetActive(true);

        //flash the screen red
        redFlash.SetActive(true);
        flashTimer = flashLength;
    }
    
    void UpdateFlash()
    {
        //progress goes from 0 (flash just started) to 1 (flash is over)
        float progress = 1 - (flashTimer / flashLength);

        //how see-through it should be right now
        float alpha;
        if (progress < 0.5f)
        {
            //first half: fade in (0 up to maxAlpha)
            alpha = progress * 2 * maxAlpha;
        }
        else
        {
            //second half: fade out (maxAlpha back down to 0)
            alpha = (1 - progress) * 2 * maxAlpha;
        }

        //copy the color, change only the alpha, then put it back
        //(same idea as changing just the x of a position)
        Color flashColor = flashRenderer.color;
        flashColor.a = alpha;
        flashRenderer.color = flashColor;

        //when the flash is over, hide it
        if (flashTimer <= 0)
        {
            redFlash.SetActive(false);
        }
    }

    //the player reached the goal
    public void OnPlayerReachedGoal()
    {
        score++;
        //bring the power-up back and send any chasers away
        powerUp.SetActive(true);
        SendChasersAway();
        UpdateScoreText();
    }

    //resets every hazard in the array
    void ResetAllHazards()
    {
        for (int i = 0; i < hazards.Length; i++)
        {
            hazards[i].ResetHazard();
        }
    }

    //tells every hazard to stop chasing (only chasers that are chasing will react)
    void SendChasersAway()
    {
        for (int i = 0; i < hazards.Length; i++)
        {
            hazards[i].StopChasing();
        }
    }
    
    
}