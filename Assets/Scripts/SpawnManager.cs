using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // instance fields
    [SerializeField] private GameObject Enemy;
    [SerializeField] private GameObject[] PowerUp;
    // [] array
    // holds multiple items of similar type
    //PowerUp([0], PowerUp[1], PowerUp[2]

    private GameManager GM;


    // Start is called before the first frame update
    void Start()
    {
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    IEnumerator SpawnPowerUp()
    {
        //iteration / repetition loop
        //boolean loop
        // loops until test fails

        // while(true) // infinite loop (bad)

        while (!GM.gameOver)
        {
            Instantiate(PowerUp[0], new Vector3(Random.Range(-20f, 2f), Random.Range(3f, -3f), 0), Quaternion.identity);
    
            // composite functions f(g(x))
    
            yield return new WaitForSeconds(5.0f);
        }
    }


    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator SpawnEnemy()
    {
        //iteration / repetition loop
        //boolean loop
        // loops until test fails

        //while(true) // infinite loop (bad)
        while(!GM.gameOver)
        {
            Instantiate(Enemy, new Vector3(Random.Range(-15f, -5f), -2.8f, 0), Quaternion.identity);
            // composite functions f(g(x))

            yield return new WaitForSeconds(7.0f);
        }
    }

    public void StartSpawn()
    {
        StopAllCoroutines();
        StartCoroutine(SpawnEnemy());
        StartCoroutine(SpawnPowerUp());
    }

}
