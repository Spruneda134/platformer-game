using System.Collections;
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

    private Vector2 SCREEN_MAX;
    private Vector2 SCREEN_MIN;
    private Vector2 SELF_EXTENTS;

    // velocity persists frame-to-frame, so store as a class variable
    private Vector2 _velocity = Vector2.zero;

    void Start()
    {
        // screen coordinates 0,0 -> 1,1 converted into world coordinates
        SCREEN_MAX = Camera.main.ViewportToWorldPoint(new Vector2(1,1));
        SCREEN_MIN = Camera.main.ViewportToWorldPoint(Vector2.zero);

        // extents is the half width/height of the sprite in world units
        // (note taking the bounds of the collider rather than the sprite, to avoid inconsistencies with the collision triggers)
        SELF_EXTENTS = GetComponent<BoxCollider2D>().bounds.extents;
    }

    // FixedUpdate is called on a fixed time interval, which is better for physics simulation than the variable frame rate
    void FixedUpdate()
    {
        // set constant velocity based on user input
        Vector2 dir = new Vector2(Input.GetAxisRaw("Horizontal"), 0f);
        _velocity = dir * MAX_SPEED;

        // use the standing sprite
        transform.GetComponent<SpriteRenderer>().sprite = STANDING;

        // set facing based on movement direction (negative scaling flips the image on that axis)
        if (dir.x > 0) transform.localScale = (Vector3)new Vector2(1.0f, 1.0f);
        else if (dir.x < 0) transform.localScale = (Vector3)new Vector2(-1.0f, 1.0f);

        // and integrate velocity to update position
        transform.position = (Vector2)transform.position + (_velocity * Time.deltaTime);

     }

}
