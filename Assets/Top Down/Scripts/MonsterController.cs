using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterController : MonoBehaviour
{
    //They need to know the player exists to chase them
    public PlayerMovement Target;
    //How fast do I move?
    public float Speed = 4;
    public ExitController Exit;
    public float health = 5;
    //My rigidbody
    public Rigidbody2D RB;
    public int Deaths; 
    void Start()
    {
        transform.position = new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), 0f);
        //If I don't have the player assigned, use their static variable to find them
        if(Target == null) Target = PlayerMovement.Me;
    }

    void Update()
    {
        //If there is no player, don't chase
        if (Target == null) return;
        
        //Calculate what direction the player is in
        Vector3 offset = Target.transform.position - transform.position;
        //Normalize the direction to make it always add up to 1, then multiply it by my speed
        RB.linearVelocity = offset.normalized * Speed;
        //The code for the player getting caught by me is in the PlayerMovement script
    }

    //If I get hit by a bullet. . .
    public void GetShot()
    {
        //Be destroyed
        health = health - Target.Level * 2;
        {
            transform.position = new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), 0f);
            Deaths = Deaths + 1;
            health = Exit.Wins * 2 + 5; 
        }
    }
}
