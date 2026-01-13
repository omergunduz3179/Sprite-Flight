using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuScript : MonoBehaviour
{

    public UIDocument uIDocument;
    private Button playbutton;
    private Button quitbutton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
       
    }

    // Update is called once per frame
    void OnEnable()
    { 
        playbutton = uIDocument.rootVisualElement.Q<Button>("PlayButton");
        quitbutton = uIDocument.rootVisualElement.Q<Button>("QuitButton");
        if (playbutton != null)
        {
            playbutton.clicked += GameStart;
        }
        if(quitbutton != null)
        {
            quitbutton.clicked += QuitGame;
        }
        
    }

    public AudioSource audioSource;
    public AudioClip playbuttonsound;
    void GameStart()
    {
        audioSource.PlayOneShot(playbuttonsound);

        SceneManager.LoadScene(1);
        

    }

    void QuitGame()
    {  
        Application.Quit();
    }
}
