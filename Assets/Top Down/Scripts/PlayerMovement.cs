using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    //Just a super simple movement script
    //We've done this before, so I won't comment it
    
    public static PlayerMovement Me;

    public SpriteRenderer I;
    public Rigidbody2D RB;
    public float Speed = 5;
    public ProjectileController BulletPrefab;
    public float Level = 1;
    public MonsterController Enemy;
    public float ToNextLevel;
    public float Exp = 0;
    public float Health = 2;
    public float time = 5;
    public float Exit = 0;
    public bool thereisTime = false;
    
    
   // public SceneAsset screen;
    private void Awake()
    {
        //The one thing I do that's a little fancy is
        //I record the player to a static variable
        //so they're easy to find

        if (Me == null) 
        {
            Debug.Log("register player");
            Me = this; 
        }
        else { Destroy(this); }

        Debug.Log("player initialized on frame: " + Time.frameCount);


        Enemy = GameObject.FindFirstObjectByType<MonsterController>();
        Exp = Enemy.Deaths;
        transform.position = new Vector3(UnityEngine.Random.Range(-5f, 5f), UnityEngine.Random.Range(-5f, 5f), 0f);
        // screen = SceneAsset.FindFirstObjectByType<ScreenTransition>();
        DontDestroyOnLoad(this);
      
    }

    void Update()
    {  
        Exp = Enemy.Deaths;
        ToNextLevel = Level * 1;
        if (Health == 0)
        {
            SceneManager.LoadScene("You Lose");
        }
        if(Exp == ToNextLevel)
        {
            levelup();
        }
        if( Level >= 100)
        {
            Level = 100;
        }
    
       // {
         //   Enemy = null;
           // Exp = 5;
        //}
        Vector2 vel = Direction();

        if (Level >= 5)
        {
            if (Keyboard.current.shiftKey.isPressed)
            {
                vel = Direction() * 2f;
            }
        }
      //  if (Level == 5)
        {
        //  SceneManager.LoadScene("Sprint Unlock");
        }
        RB.linearVelocity = vel;
        
        //If I click, shoot!
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            //Okay, but where am I aiming? Let's find out where the mouse cursor is
            Vector3 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            //This little bit of math calculates what direction the bullet should
            //  aim to be facing at the mouse cursor. Don't sweat the details
            float angle = Mathf.Atan2(pos.y-transform.position.y, pos.x-transform.position.x) * Mathf.Rad2Deg;
            //Spawn the projectile where the player is, and give it a Z-rotation of the above
            Instantiate(BulletPrefab, transform.position, Quaternion.Euler(0, 0, angle));
        }
    }

    public Vector2 Direction()
    {
        //You've seen this movement code before
        Vector2 vel = Vector2.zero;
        if (Keyboard.current.dKey.isPressed)
            vel.x = Speed;
        else if (Keyboard.current.aKey.isPressed)
            vel.x = -Speed;
        if (Keyboard.current.wKey.isPressed)
            vel.y = Speed;
        else if (Keyboard.current.sKey.isPressed)
            vel.y = -Speed;
        return vel;
    }



    private void OnTriggerEnter2D(Collider2D other)
    {
        //If I walk into the exit. . .
        if (other.gameObject.CompareTag("Exit"))
        {
            //Win the game!
            transform.position = new Vector3(UnityEngine.Random.Range(-5f, 5f),UnityEngine.Random.Range(-5f, 5f), 0f);
            Exit = Exit + 1;
            if (Exit == 5)
            {
                SceneManager.LoadScene("You Win");
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        //If I walk into a monster or other hazard. . .
        void Gethurt()
        {
            if (other.gameObject.CompareTag("Hazard"))
            {
                Health = Health - 1;
            }
        }
        Gethurt();
    }
   private void OnCollisionStay2D(Collision2D other)
    {
        void Gethurt()
        {
            if(other.gameObject.CompareTag("Hazard"))
            {
                Health = Health - 1;
            }
        }
        Gethurt();
    }
    void levelup()
    {
        Health = 2 * Level;
        Level = Level + 1;
        I.color = new Color(0,0,255);
        Timer();
        I.color = new Color(255, 255, 255);
    }

    //public float levelUp(float amount)
    //{
    //    return Level += amount;
    //}
   void Timer()
    {
        thereisTime = true;
        if (thereisTime)
        {
           if(time >= 0)
            {
                time -= Time.deltaTime;
            }
            else
            {
                thereisTime = false;
            }
        }
    }
}
