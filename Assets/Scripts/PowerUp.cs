using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp : MonoBehaviour
{



    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * 2.5f * Time.deltaTime);

        if (transform.position.x < -20.0f)
        {
            Destroy(gameObject);
            //remove the active game object from the hierarchy
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // parameter, variable
        // whatever we collided with

        Debug.Log(collision);

        if (collision.CompareTag("Player"))
        {
            // script communication
            Player P = collision.GetComponent<Player>();

            // Be Safe
            if (P != null)
            {
                P.LifeUp();
            }

            Destroy(gameObject); // powerup

        }
    }
}
