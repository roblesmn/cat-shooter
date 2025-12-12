using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    [SerializeField] private float speed = 4.0f;

    private GameManager GM;
    private bool isGrounded = true;
    private float jumpForce = 10.0f;
    [SerializeField] private int lives = 2;
    [SerializeField] private GameObject EnemyAttack1;
    [SerializeField] private GameObject EnemyAttack2;
    public float attackSpeed = 5.0f; // Adjust the speed value as needed

    private UIManager UI;


    private Animator anim;

    private Transform playerTransform;
    private Vector3 lastPlayerPosition;
    private Vector3 startPos;

    private ParallaxLayer PL;
    private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
        UI = GameObject.Find("Canvas").GetComponent<UIManager>();
        PL = GameObject.Find("bg").GetComponent<ParallaxLayer>();
        anim = GetComponent<Animator>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        lastPlayerPosition = playerTransform.position;
        startPos = transform.position;
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(RandomJump());
        StartCoroutine(RandomDirection());
        StartCoroutine(ShootRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        Bounds();
        //PL.ParallaxMovement();

        if (GM.gameOver)
            Destroy(gameObject);

        transform.Translate(Vector3.left * speed * Time.deltaTime);

        // MAKE WARP AROUND SCREEN HORIZONTALLY
        /*if (transform.position.y x < -6.3) Change to transform.position.x
        {
            // local variable
            float xLoc = Random.Range(-8.0f, 8.0f);

            transform.position = new Vector3(xLoc, transform.position.y, 0);
        }*/
    }

    IEnumerator RandomJump()
    {
        while (!GM.gameOver)
        {
            yield return new WaitForSeconds(3.0f);
            int randomNumberJump = Random.Range(1, 11);
            if (randomNumberJump >= 4)
            {
                Jump();
                //Transform.Rotate(0,90,0);
            }
            yield return new WaitForSeconds(2.0f);
        }
    }

    IEnumerator ShootRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(3.0f);

            Debug.Log("Enemy Shoot Method Begins");

            int randomNumberShoot = Random.Range(1, 3);
            if (randomNumberShoot == 1)
            {
                // Calculate spawn position in front of the enemy
                Vector3 spawnPosition = transform.position + transform.up * 2.0f; // Adjust the offset as needed

                // Instantiate EnemyAttack1 at the calculated spawn position
                GameObject attack1 = Instantiate(EnemyAttack1, spawnPosition, Quaternion.identity);

                // Get the rigidbody component
                Rigidbody2D rb1 = attack1.GetComponent<Rigidbody2D>();

                // Give the attack a velocity in the direction the enemy is facing
                rb1.velocity = transform.up * attackSpeed;

                // Wait for the animation to finish
                yield return new WaitForSeconds(attack1.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length);

                // Log the attack and destroy the attack object
                Debug.Log("Enemy Attacked: 1");
                Destroy(attack1);
            }
            else if (randomNumberShoot == 2)
            {
                // Calculate spawn position in front of the enemy
                Vector3 spawnPosition = transform.position + transform.up * 2.0f; // Adjust the offset as needed

                // Instantiate EnemyAttack2 at the calculated spawn position
                GameObject attack2 = Instantiate(EnemyAttack2, spawnPosition, Quaternion.identity);

                // Get the rigidbody component
                Rigidbody2D rb2 = attack2.GetComponent<Rigidbody2D>();

                // Give the attack a velocity in the direction the enemy is facing
                rb2.velocity = transform.up * attackSpeed;

                // Wait for the animation to finish
                yield return new WaitForSeconds(attack2.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length);

                // Log the attack and destroy the attack object
                Debug.Log("Enemy Attacked: 2");
                Destroy(attack2);
            }
        }
    }


    IEnumerator RandomDirection()
    {
        while (!GM.gameOver)
        {
            int randomNumberDirection = Random.Range(1, 11);
            if (randomNumberDirection >= 6)
            {
                transform.Rotate(0,180,0);
            }
            yield return new WaitForSeconds(5.0f);
        }
    }

    private void Jump()
    {
        Debug.Log("jump");
        rb.AddForce(Vector3.up * jumpForce, ForceMode2D.Impulse);
        isGrounded = false;
    }

    /*public void Damage()
    {
        if(lives == 1)
        {
            anim.SetTrigger("Hyena_hurt");
        }

        if (lives < 1)
        {
            // blue explosion animation
            // Instantiate(PlayerExplosion, transform.position, Quaternion.identity);

                Destroy(gameObject); //player
        }
    }*/

    public void OnTriggerEnter2D(Collider2D collision)
    {
        // compound if statement - multiple tests
        // && - and - both have to be true
        // || - or - either need to be true
        
        // if (collision.CompareTag("Attack") || collision.CompareTag("Player")) : USE THIS FOR PLAYER LIFE / DAMAGE SYSTEM
        if (collision.CompareTag("Attack"))
        {
            lives--;

            if (lives >= 1)
            {
                anim.SetTrigger("Hurt");
                
            }

            if (lives == 0)
            {

                UI.UpdateScore();
                anim.SetTrigger("Death");
                
                Destroy(gameObject, anim.GetCurrentAnimatorStateInfo(0).length); // enemy

            }
        }

        if (collision.CompareTag("Player"))
        {
            Player P = collision.GetComponent<Player>();

            if (P != null) // if collision is attack this is skipped
            {
                P.Damage();
            }

            /*anim.SetTrigger("Death");

            Destroy(gameObject, anim.GetCurrentAnimatorStateInfo(0).length); */// enemy
        }
        // explosion animation
        // QUESTION FOR MICAH: Why don't enemy lives go down upon attack? Do I have to make P == null for it to count?
    }

    private void Bounds()
    {

        if (transform.position.x < -20f)
        {
            transform.position = new Vector3(-20f, transform.position.y, 0);
        }

        if (transform.position.x > 2f)
        {
            transform.position = new Vector3(2f, transform.position.y, 0);
        }
    } 

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            Debug.Log("collided");
        }
    }

}