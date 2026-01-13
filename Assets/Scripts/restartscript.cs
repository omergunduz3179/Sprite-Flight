    using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
public class restartscript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Label pausedlabel;
    private Button settingsbutton;
    private VisualElement settingsmenu;
    private Button settingmenuquitbutton;

    // Update is called once per frame
    void Update()
    {
        ResetGame();
        StopGame();

        bool Escape = Input.GetKeyDown(KeyCode.Escape);

        if (Escape)
        {
            SettingsMenu();
        }
    }
    void ResetGame()
    {
        bool R = Input.GetKeyDown(KeyCode.R);
        if (R)
        {
            Time.timeScale = 1;
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            
        }
        
    }

    public GameObject player;
    private Button mainmenubutton;
    void OnEnable()
    {
        pausedlabel = uIDocument.rootVisualElement.Q<Label>("PausedLabel");
        settingsmenu = uIDocument.rootVisualElement.Q<VisualElement>("Settings");
        settingmenuquitbutton = uIDocument.rootVisualElement.Q<Button>("QuitButton");
        mastervol = uIDocument.rootVisualElement.Q<Slider>("MasterSoundSlider");
        musicvol = uIDocument.rootVisualElement.Q<Slider>("MusicSoundSlider");
        mainmenubutton = uIDocument.rootVisualElement.Q<Button>("MainMenuButton");
        settingsbutton = uIDocument.rootVisualElement.Q<Button>("Settingsbutton");

        mastervol.lowValue = 0f;
        mastervol.highValue = 1f;
        musicvol.lowValue = 0f;
        musicvol.highValue = 1f;

        mastervol.value = PlayerPrefs.GetFloat("mastervol",0.5f);
        musicvol.value = PlayerPrefs.GetFloat("musicvol",0.5f);

        mastervol.RegisterValueChangedCallback(evt =>
        {
            float val = evt.newValue;
            AudioListener.volume = val;
            PlayerPrefs.SetFloat("mastervol",val);
            });
            

        musicvol.RegisterValueChangedCallback(evt =>
        {
            float val = evt.newValue;
            player.GetComponent<AudioSource>().volume = val;
            PlayerPrefs.SetFloat("musicvol",val);
        });

        if(settingmenuquitbutton != null)
        {
            settingmenuquitbutton.clicked += QuitGame;
        }

        if(mainmenubutton != null)
        {
            mainmenubutton.clicked += ReturntoMenu;
        }

        if(settingsbutton != null)
        {
            settingsbutton.clicked += SettingsMenu;
        }
    }


    void ReturntoMenu()
    {
        Time.timeScale = 1;
        AudioListener.pause = false;
        SceneManager.LoadScene(0);
    }

    private Slider mastervol;
    private Slider musicvol;
    void QuitGame()
    {
        Application.Quit();
    }

    private bool issettings = true;
    void SettingsMenu()
    {
        issettings = !issettings;
        if(!issettings)
        {
            settingsmenu.style.display = DisplayStyle.Flex;
            Time.timeScale = 0;
        }

        else
        {
            settingsmenu.style.display = DisplayStyle.None;
            Time.timeScale = 1;
            AudioListener.pause = false;
            pausedlabel.style.display = DisplayStyle.None;
        }

        
        
    }

    public UIDocument uIDocument;
    public bool isstopped= true;
    void StopGame()
    {
        bool space = Input.GetKeyDown(KeyCode.Space);
        if (space && issettings)
        {
            isstopped = !isstopped;

            if (isstopped)
            {
                Time.timeScale = 1;
                AudioListener.pause = false;
                pausedlabel.style.display = DisplayStyle.None;
            }
            else
            {
                
                Time.timeScale = 0;
                AudioListener.pause = true;
                pausedlabel.style.display = DisplayStyle.Flex;
               


            }
        }
    }
}
