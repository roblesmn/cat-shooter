using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update

    // instance fields
    public bool gameOver = true;
    [SerializeField] private GameObject Player;

    private UIManager UI;
    private SpawnManager SM;
    [SerializeField] private GameObject PauseText;
    private bool isPaused;

    private AudioSource audioSource;
    private float originalPitch;


    void Start()
    {
        UI = GameObject.Find("Canvas").GetComponent<UIManager>();
        SM = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();

        // Find and store the AudioSource component
        audioSource = GameObject.Find("GameplayAudio2").GetComponent<AudioSource>();

        // Store the original pitch of the audio
        originalPitch = audioSource.pitch;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver == true)
        {
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                gameOver = false; // start the game

                if (UI != null)
                {
                    UI.HideTitleScreen();
                    Player.GetComponent<Player>().transform.position = new Vector3(-7.68f, 3f, 0);
                }



                //Instantiate(Player, new Vector3(0, 0, 0), Quaternion.identity);

                if (SM != null)
                    SM.StartSpawn();


            }
        }


        if (Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused == false)
            {
                Time.timeScale = 0;
                isPaused = true;
                PauseText.SetActive(true);
            }

            else
            {
                Time.timeScale = 1;
                isPaused = false;
                PauseText.SetActive(false);
            }

        }

    }
}