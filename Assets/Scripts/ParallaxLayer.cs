using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    public float parallaxFactor = 0.5f; // Adjust this to control the speed of the parallax effect
    public bool horizontalRepeat = true;
    public bool verticalRepeat = true;
    public bool isEnemy;

    private Transform playerTransform;
    private Vector3 lastPlayerPosition;
    private Vector3 startPos;

    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        lastPlayerPosition = playerTransform.position;
        startPos = transform.position;
    }

    private void Update()
    {

        ParallaxMovement();
        if (!isEnemy)
        {
            // Repeat horizontally
            if (horizontalRepeat)
            {
                float spriteWidth = GetComponent<SpriteRenderer>().bounds.size.x;
                if (Mathf.Abs(transform.position.x - startPos.x) >= spriteWidth)
                {
                    float offset = (transform.position.x - startPos.x) % spriteWidth;
                    transform.position = new Vector3(startPos.x + offset, transform.position.y, transform.position.z);
                }
            }

            // Repeat vertically
            if (verticalRepeat)
            {
                float spriteHeight = GetComponent<SpriteRenderer>().bounds.size.y;
                if (Mathf.Abs(transform.position.y - startPos.y) >= spriteHeight)
                {
                    float offset = (transform.position.y - startPos.y) % spriteHeight;
                    transform.position = new Vector3(transform.position.x, startPos.y + offset, transform.position.z);
                }
            }
        }
    }

    public void ParallaxMovement()
    {
        if(playerTransform != null)
        {
            float playerDeltaX = playerTransform.position.x - lastPlayerPosition.x;
            // float playerDeltaY = playerTransform.position.y - lastPlayerPosition.y;
            float parallaxDeltaX = playerDeltaX * parallaxFactor;
            // float parallaxDeltaY = playerDeltaY * parallaxFactor;

            // Move the background layer
            transform.position += new Vector3(parallaxDeltaX, 0, 0);
            lastPlayerPosition = playerTransform.position;
        }
    }
}