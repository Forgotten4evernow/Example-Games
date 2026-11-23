using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class BreakoutManager : MonoBehaviour
{   
    //I use a static variable to make this accessible from anywhere
    //You can access this variable from anywhere by typing 'BreakoutManager.Me'
    //No need to capture the BreakoutManager in a variable name first, like you usually need
    public static BreakoutManager Me;
    //As a manager, I keep a link to all the major game elements
    public PaddleController Paddle;
    public BallController Ball;
    
    //The brick prefab
    public BrickController BrickPrefab;
    
    //I keep a list of all bricks that exist
    public List<BrickController> AllBricks;
    [Header("brick array vars")]
    public Vector2 brickArrayBounds = Vector2.one;
    public Vector2 brickArrayPadding = Vector2.zero;
    public Transform leftwall, rightwall, topwall;
    void Start()
    {
        //I need to register myself as 'the' BreakoutManager
        BreakoutManager.Me = this;
        float xLength = Mathf.Abs(leftwall.position.x - rightwall.position.x);
        xLength -= leftwall.localScale.x;
        //This is the code for spawning bricks. It's not very good.
        //How could we make this spawn lots of bricks more efficiently?
        float xScale = BrickPrefab.transform.localScale.x;
        float yScale = BrickPrefab.transform.localScale.y;
        int xCount = (int)Mathf.Floor(xLength / xScale);
        xCount = Mathf.Abs(xCount);
        for (int i = 0; i < xCount; i++)
        {
            for (int j = 0; j < brickArrayBounds.y; j++)
            {
                float xPos = (i * xScale) + (i * brickArrayPadding.x);
                float yPos = (j * yScale) + (j * brickArrayPadding.y);
                BrickController b = Instantiate(BrickPrefab,
                                              new Vector3(xPos, yPos, 0),
                                              Quaternion.identity);
                Debug.Log("spawned new brick, position is:" + b.transform.position + ".array" + i + j);
            }
        }

      
    }

    void Update()
    {
        //Check to see if all the bricks have been broken
        if (AllBricks.Count == 0)
        {
            //If so, win
            SceneManager.LoadScene("You Win");
        }
    }


    
}
