﻿using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlatformPlayer : MonoBehaviour
{
    // public references to sprite frames
    public Sprite STANDING;
    public Sprite JUMPING;

    // movement constants (can make public to tune, just make sure to put the values back in the script)
    private float MAX_SPEED = 6.0f;
    private float GRAVITY = 10.0f;

    private Vector2 SCREEN_MAX;
    private Vector2 SCREEN_MIN;
    private Vector2 SELF_EXTENTS;

    private Vector2 _velocity = Vector2.zero;
    // private bool isGrounded = false; // Flag to track whether the player is grounded

    void Start()
    {
        // screen coordinates 0,0 -> 1,1 converted into world coordinates
        SCREEN_MAX = Camera.main.ViewportToWorldPoint(new Vector2(1,1));
        SCREEN_MIN = Camera.main.ViewportToWorldPoint(Vector2.zero);

        // extents is the half width/height of the sprite in world units
        // (note taking the bounds of the collider rather than the sprite, to avoid inconsistencies with the collision triggers)
        SELF_EXTENTS = GetComponent<BoxCollider2D>().bounds.extents;
    }

    void FixedUpdate()
    {
        // Perform ground check with raycast
        Vector2 raycastOrigin = (Vector2)transform.position - new Vector2(0f, SELF_EXTENTS.y);
        int platformLayerMask = 1 << 6;
        RaycastHit2D hit = Physics2D.Raycast(raycastOrigin, Vector2.down, 0.001f, platformLayerMask);

        // Check if the collider is null (no hit)
        if (hit.collider == null)
        {
            // Player is in the air

            // Use the jumping sprite
            transform.GetComponent<SpriteRenderer>().sprite = JUMPING;

            // Acceleration due to gravity
            _velocity = _velocity + (Vector2.down * GRAVITY * Time.deltaTime);

            // player-controlled movement only when grounded
            // if (isGrounded)
            // {
                // Set velocity based on user input
                Vector2 dir = new Vector2(Input.GetAxisRaw("Horizontal"), 0f);
                _velocity.x = dir.x * MAX_SPEED;
            // }
        }
        else
        {

            
            // Stop vertical velocity when grounded
            _velocity.y = 0f;

            // Allow player-controlled movement
            Vector2 dir = new Vector2(Input.GetAxisRaw("Horizontal"), 0f);
            _velocity.x = dir.x * MAX_SPEED;

            // Set flag to indicate the player is grounded (ask professor)
            // isGrounded = true;

            // Use the standing sprite 
            transform.GetComponent<SpriteRenderer>().sprite = STANDING;

            // set facing based on movement direction (negative scaling flips the image on that axis)
            if (dir.x > 0) transform.localScale = (Vector3)new Vector2(1.0f, 1.0f);
            else if (dir.x < 0) transform.localScale = (Vector3)new Vector2(-1.0f, 1.0f);

            // Stop the player from sinking into the platform
            transform.position = new Vector2(transform.position.x, hit.point.y + SELF_EXTENTS.y);


        }

        // Integrate velocity to update position
        transform.position = (Vector2)transform.position + (_velocity * Time.deltaTime);
    }
}
