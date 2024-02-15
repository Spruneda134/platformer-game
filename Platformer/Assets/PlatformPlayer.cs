﻿using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformPlayer : MonoBehaviour
{
    // public references to sprite frames
    public Sprite STANDING;
    public Sprite JUMPING;

    // movement constants
    private float MAX_SPEED = 6.0f;
    private float GRAVITY = 10.0f;
    private float JUMP_SPEED = 8.0f;
    private float ACCEL = 10.0f;

    private Vector2 SCREEN_MAX;
    private Vector2 SCREEN_MIN;
    private Vector2 SELF_EXTENTS;

    private Vector2 _velocity = Vector2.zero;

    void Start()
    {
        // screen coordinates 0,0 -> 1,1 converted into world coordinates
        SCREEN_MAX = Camera.main.ViewportToWorldPoint(new Vector2(1, 1));
        SCREEN_MIN = Camera.main.ViewportToWorldPoint(Vector2.zero);

        // extents is the half width/height of the sprite in world units
        // (note taking the bounds of the collider rather than the sprite, to avoid inconsistencies with the collision triggers)
        SELF_EXTENTS = GetComponent<BoxCollider2D>().bounds.extents;
    }

        private void OnTriggerStay2D(Collider2D platform){
            //uses trigger stay as opposed to trigger enter/exit

            //get bounds of the platform
            Vector2 extents = platform.GetComponent<BoxCollider2D>().bounds.extents;

            //store the difference in position, we'll need the signs later
            Vector2 dist = platform.transform.position - transform.position;

            //get the absolute overlap distances (overlaps indicated by negative values)
            Vector2 overlap = new Vector2(Mathf.Abs(dist.x), Mathf.Abs(dist.y)) - (extents + SELF_EXTENTS);

            //only need to act if both x and y overlap (seperating axis theorum)
            if(overlap.x < 0 && overlap.y < 0){
                //as an approximation, push out along the acis with the smaller overlap distance (bigger negative)
                if(overlap.y > overlap.x){
                    //less overlap in y, push vertical, ()
                    transform.position = transform.position + new Vector3(0f, (overlap.y) * Mathf.Sign(dist.y), 0f);
                    //kill vertical velocity
                    _velocity = new Vector2(_velocity.x, 0f);
                }
                else{
                    //less overlap in x, push horizontal
                    transform.position = transform.position + new Vector3((overlap.x) * Mathf.Sign(dist.x), 0f, 0f);
                    //kill horizontal velocity
                    _velocity = new Vector2(0f, _velocity.y);
                }

            }
        }





    // FixedUpdate is called on a fixed time interval, which is better for physics simulation than the variable frame rate
    void FixedUpdate()
    {
        // set constant velocity based on user input
        Vector2 dir = new Vector2(Input.GetAxisRaw("Horizontal"), 0f);

        // Peform ground check with raycast
        int layerMask = 1 << 6;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, SELF_EXTENTS.y, layerMask);

        if (hit.collider != null)
        {
            Vector2 accel;

            // Check if the player is pressing the movement buttons
            if (dir != Vector2.zero)
            {
                // Acceleration
                accel = dir * ACCEL;
            }
            else
            {
                // Deceleration
                if (_velocity.magnitude < 0.001f)
                {
                    _velocity = Vector2.zero;
                    accel = Vector2.zero;
                }
                else
                {
                    accel = _velocity.normalized * -ACCEL;
                }
            }

            // Update the velocity based on the acceleration
            _velocity = _velocity + accel * Time.deltaTime;

            // clamp velocity to max_speed
            _velocity = Vector2.ClampMagnitude(_velocity, MAX_SPEED);

            // Use the standing sprite 
            transform.GetComponent<SpriteRenderer>().sprite = STANDING;
            Debug.Log("getting slower");

                            // Jump around using impulse (add instantaneous velocity up)
        if (Input.GetKey(KeyCode.Space))
        {
            // Add a vertical component to the current velocity (Vector2.up * a JUMP_SPEED constant)
            _velocity.y = JUMP_SPEED;
        }
        }
        else
        {
            // Airborne behaviour
            _velocity += (Vector2.down * GRAVITY) * Time.deltaTime;
            // use the jumping sprite
            transform.GetComponent<SpriteRenderer>().sprite = JUMPING;
        }


        // set facing based on movement direction (negative scaling flips the image on that axis)
        if (dir.x > 0) transform.localScale = (Vector3)new Vector2(1.0f, 1.0f);
        else if (dir.x < 0) transform.localScale = (Vector3)new Vector2(-1.0f, 1.0f);

        // and integrate velocity to update position
        transform.position = (Vector2)transform.position + (_velocity * Time.deltaTime);
    }
}