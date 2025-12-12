using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
    public bool attackType;

    // Start is called before the first frame update
    void Start()
    {
        
    }




    // Update is called once per frame
    void Update()
    {

        transform.Translate(Vector3.down * 7.0f * Time.deltaTime);


        if (transform.position.y > 7.0f)
        {
            if (transform.parent != null)
            {
                Destroy(transform.parent.gameObject); // the tripleshot object
            }
            else
            {
                Destroy(gameObject);
                //remove the active game object from the hierarchy
            }
        }

    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (attackType == true)
        {
            if (collision.CompareTag("Player"))
            {
                Player P = collision.GetComponent<Player>();

                if (P != null) // if collision is attack this is skipped
                {
                    P.SpeedDecrease();
                }

                /*anim.SetTrigger("Death");

                Destroy(gameObject, anim.GetCurrentAnimatorStateInfo(0).length); */// enemy
            }
            // explosion animation
            // QUESTION FOR MICAH: Why don't enemy lives go down upon attack? Do I have to make P == null for it to count?
        }


        else
        {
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
        }


    }


}



