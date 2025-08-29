using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementController : MonoBehaviour
{
    public float moveSpeed = 3.0f;
    private Vector2 movement =new Vector2();
    Rigidbody2D rbody;
    Animator animator;
    string animationState ="AnimationState";
    enum CharState { 
    walkEast=1,walkSouth=2,walkWest=3,walkNorth=4,idle=5
    }
    // Start is called before the first frame update
    void Start()
    {
        rbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateState();
    }

    void FixedUpdate()
    {
        MoveCharacter();
        
    }

    void MoveCharacter()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement.Normalize();
        rbody.velocity = movement * moveSpeed;
    }
    void UpdateState()
    {
        if (movement.x>0)
        {
            animator.SetInteger(animationState, (int)CharState.walkEast);
        }
        else if (movement.x < 0)
        {
            animator.SetInteger(animationState, (int)CharState.walkWest);
        }
        else if (movement.y > 0)
        {
            animator.SetInteger(animationState, (int)CharState.walkNorth);
        }
        else if (movement.y < 0)
        {
            animator.SetInteger(animationState, (int)CharState.walkSouth);
        }
        else
        {
            animator.SetInteger(animationState,(int)CharState.idle);
        }
    }
}
