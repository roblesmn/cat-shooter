using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Music : MonoBehaviour
{
    private GameManager GM;
    public AudioSource MusicGameplay;
    public AudioSource MusicTitle;
    public AudioClip TitleQueue;


    // Start is called before the first frame update
    void Start()
    {
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GM.gameOver == true && !MusicTitle.isPlaying)
        {
            MusicTitle.Play();
            MusicGameplay.Stop();
        }

        if (GM.gameOver == false && !MusicGameplay.isPlaying)
        {
            MusicGameplay.Play();
            MusicTitle.Stop();
            AudioSource.PlayClipAtPoint(TitleQueue, Camera.main.transform.position);
        }
    }

}
