using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class Player : MonoBehaviour
{

    [SerializeField] private Animator anim;
    [SerializeField] private GameObject Attack1;  // null
    [SerializeField] private GameObject Attack2;  // null
    [SerializeField] private GameObject TripleShot; // null
    [SerializeField] private GameObject PlayerExplosion;
    //private GameObject backgrounds;
    public int lives = 3;

    private Rigidbody2D rb;

    private float fireRate = 0.25f;
    private float canFire = 0;
    private Attack attackScript; // Reference to the Attack script attached to Attack2
    private int charges = 3; // Current number of charges
    [SerializeField] private int maxCharges = 3; // Maximum number of charges

    private bool canAttack2 = true; // Flag to determine if the player can use attack2

    public bool CanAttack2
    {
        get { return canAttack2; }
    }


    public bool canTripleShot = false;

    private float speed = 5.0f;
    private float jumpForce = 15.0f;
    public AudioClip jumpSound;

    private bool isGrounded = true;
    private bool faceRight = true;

    private bool MoveRight = false;
    private bool MoveLeft = false;

    private UIManager UI; // variable for script commuication
    private SpawnManager SM;


    [Header("Post Process")]
    private PostProcessVolume postProcessVolume;
    private ColorGrading colorGradingLayer;

    private Color defaultTint = Color.white;
    private float defaultTemperature = 0f;
    private float defaultContrast = 1f;
    public float colorChangeModifier;

    // private bool IdleRight = false;
    // private bool IdleLeft = false;

    // Start is called before the first frame update
    void Start()
    {
        // Get the Attack script component from the Attack2 GameObject
        if (Attack2 != null)
        {
            attackScript = Attack2.GetComponent<Attack>();
        }
        rb = GetComponent<Rigidbody2D>();
        anim.SetFloat("Speed", 2.5f);
        transform.position = new Vector3(-7.68f, 3f, 0);

        UI = GameObject.Find("Canvas").GetComponent<UIManager>();
        SM = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
        SM.StartSpawn();

        // Find the post-processing volume in the scene
        postProcessVolume = FindObjectOfType<PostProcessVolume>();
        if (postProcessVolume != null)
        {
            postProcessVolume.profile.TryGetSettings(out colorGradingLayer);
        }

        // Set default values for color grading parameters
        if (colorGradingLayer != null)
        {
            colorGradingLayer.temperature.overrideState = true;
            colorGradingLayer.temperature.value = 0f;

            colorGradingLayer.tint.overrideState = true;
            colorGradingLayer.tint.value = 0f;

            colorGradingLayer.contrast.overrideState = true;
            colorGradingLayer.contrast.value = 0f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        Bounds();
        Shoot();

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }

        ModifyColorGrading();
    }



    private void Move() // head
    {
        float horizontalInput = Input.GetAxis("Horizontal"); // -1 -> +1
        transform.Translate(Vector3.right * speed * horizontalInput * Time.deltaTime);

        if (horizontalInput < 0 && faceRight)
        {
            Direction();

        }

        else if (horizontalInput > 0 && !faceRight)
        {
            Direction();

        }

        if (horizontalInput < 0)
        {

            anim.SetFloat("Speed", 2.5f);

            anim.SetBool("MoveLeft", true);
            anim.SetBool("MoveRight", false);

            Debug.Log("Moving Left");
        }
        else if (horizontalInput > 0)
        {
            anim.SetFloat("Speed", 2.5f);

            anim.SetBool("MoveRight", true);
            anim.SetBool("MoveLeft", false);

            Debug.Log("Moving Right");
        }
        else
        {
            anim.SetFloat("Speed", 0f);

            anim.SetBool("MoveRight", false);
            anim.SetBool("MoveLeft", false);
        }

    } // animator question: why is 'idleLeft' not working/invisible? how do I animate attack to meow, etc?





    private void Shoot()
    {
        if (Input.GetKey(KeyCode.Mouse0))
        {
            // nested if statement
            // if the game time catches up to the fire time
            // fire
            if (Time.time > canFire)
            {

                if (!canTripleShot) // == false
                {
                    if (Input.GetKeyDown(KeyCode.Mouse0) && faceRight == true)
                    {
                        Instantiate(Attack1, transform.position + new Vector3(0.8f, 0, 0), Quaternion.identity);
                    } // attack right

                    else if (Input.GetKeyDown(KeyCode.Mouse0) && faceRight == false)
                    {
                        Instantiate(Attack1, transform.position + new Vector3(-0.8f, 0, 0), Quaternion.identity);
                        Debug.Log("Left");

                    }     // attack left


                }
                else
                {
                    Instantiate(TripleShot, transform.position + new Vector3(0.8f, 0, 0), Quaternion.identity);
                }

                canFire = Time.time + fireRate;
                // add the cool down gap to the current time
            }
        }

        //if (Input.GetKey(KeyCode.Mouse1) && CanAttack2) : Cool Effect
        if (Input.GetKeyDown(KeyCode.Mouse1) && CanAttack2)
        {
            // Check if the Attack2 script allows the player to perform the attack
            // Instantiate the attack as needed
            StartCoroutine(InstantiateAttacksWithDelay());
            PowerDown(); // Call the PowerDown method in the Attack2 script
        }
    } // end of shoot

    private IEnumerator InstantiateAttacksWithDelay()
    {
        yield return new WaitForSeconds(0.2f); // Wait for 0.2 seconds
        Instantiate(Attack2, transform.position + new Vector3(0.8f, 0, 0), Quaternion.identity);
        Instantiate(Attack2, transform.position + new Vector3(-0.8f, 0, 0), Quaternion.identity);
        yield return new WaitForSeconds(0.2f);
        Instantiate(Attack2, transform.position + new Vector3(0.8f, 0, 0), Quaternion.identity);
        Instantiate(Attack2, transform.position + new Vector3(-0.8f, 0, 0), Quaternion.identity);
    }

    private void Direction()
    {
        faceRight = !faceRight;
    }

    public void PowerDown()
    {
        if (charges > 0)
        {
            charges--; // Decrease the charges
            Debug.Log("Attack2 used. Charges left: " + charges);
            StartCoroutine(Recharge()); // Start recharging
            if (charges == 0)
            {
                canAttack2 = false; // Set to false when charges are depleted

            }
        }
    }






    private IEnumerator Recharge()
    {
        yield return new WaitForSeconds(10f); // Wait for 10 seconds
        charges++; // Recharge the charges by 1
        canAttack2 = true; // Set canAttack2 to true after recharging
        Debug.Log("Attack2 recharged. Charges replenished.");
    }


    private void Jump()
    {
        Debug.Log("jump");
        rb.AddForce(Vector3.up * jumpForce, ForceMode2D.Impulse);
        isGrounded = false;
        AudioSource.PlayClipAtPoint(jumpSound, Camera.main.transform.position);
    }

    private void Bounds()
    {
        if (transform.position.y < -5f)
        {
            transform.position = new Vector3(transform.position.x, 0, 0);
        }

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

    public void Damage()
    {
        //if (!canShield)
        lives--; // lives = lives - 1;
        if (UI != null)
        {
            UI.UpdateLives(lives); // actual parameter (actual number)
        }

        if (lives >= 1)
        {
            anim.SetTrigger("Hurt");

        }

        //}

        /*else
        {
            canShield = false; // turn off shield
            Shield.SetActive(false); // hide animation
        }
        */
        if (lives < 1)
        {
            // blue explosion animation
            anim.SetTrigger("Death");

            if (UI != null)
            {
                StartCoroutine("TitleScreenActivate");
                lives = 5;
            }

            //Destroy(gameObject, anim.GetCurrentAnimatorStateInfo(0).length); // player
        }
    }

    public IEnumerator TitleScreenActivate()
    {
        // IEnumerator - send back result of timer
        // seperates the timer into separate memory from the main program

        // create timer
        yield return new WaitForSeconds(0.5f);

        //backgrounds.SetActive(false);

        UI.ShowTitleScreen();
    }

    public IEnumerator TripleShotPowerDown()
    {
        // IEnumerator - send back result of timer
        // seperates the timer into separate memory from the main program

        // create timer
        yield return new WaitForSeconds(5.0F);

        canTripleShot = false; // turn it off
    }

    private void ModifyColorGrading()
    {
        // Example: Modify temperature, tint, and contrast based on player's health
        if (colorGradingLayer != null)
        {
            // Calculate values based on player's health
            float temperature = Mathf.Lerp(0f, 100f, 1f - (lives / 5f)); // Start from 0

            // Adjust tint based on red intensity
            Color tint;
            if (lives >= 2)
            {
                tint = Color.Lerp(Color.yellow, Color.red, colorChangeModifier * (5 - lives)); // More dramatic change for the second and third lives lost
            }

            /* else if (lives == 5)
            {
                tint = Color.Lerp(Color.white, Color.white, 0); // More dramatic change for the second and third lives lost
            } */

            else
            {
                tint = Color.Lerp(Color.white, Color.yellow, Mathf.Clamp01(1f - (lives / 5f))); // Linear change for the first life lost

               /* if (TitleScreenActivate == true)
                {

                } */
            }

            float contrast = Mathf.Lerp(0f, 2f, 1f - (lives / 5f)); // Start from 0



            // Apply override state and values
            colorGradingLayer.temperature.overrideState = true;
            colorGradingLayer.temperature.value = temperature;

            colorGradingLayer.tint.overrideState = true;
            colorGradingLayer.tint.value = tint.grayscale; // Assign the grayscale intensity

            colorGradingLayer.contrast.overrideState = true;
            colorGradingLayer.contrast.value = contrast;
        }
    }

    public void SpeedDecrease()
    {
        speed = speed / 2;
        StartCoroutine(SpeedReset());
    }

    public IEnumerator SpeedReset()
    {
        yield return new WaitForSeconds(3.0f);
        speed = 5.0f;
    }

    public void LifeUp()
    {
        if (lives < 5)
        {
            lives++;
            UI.LifeImages[lives - 1].SetActive(true);
            UI.IncreaseScoreByTwo();
        }
    }



}