using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class PlayerScriptr : MonoBehaviour
{

    public float elapsed_time = 0f;

    private Rigidbody2D rb;
    public float speed = 5f;

    public GameObject power;
    private Label wastedlabel;
    public int highscore;
    private Label highscoretext;
    void Start()
    {   
        power.SetActive(false);
        rb = GetComponent<Rigidbody2D>();
        scoretext = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        wastedlabel = uiDocument.rootVisualElement.Q<Label>("WastedLabel");
        highscore = PlayerPrefs.GetInt("HighScore",0);
        highscoretext = uiDocument.rootVisualElement.Q<Label>("HighscoreLabel");
        highscoretext.text = "Highscore:" + highscore;
        Time.timeScale = 1f;

        
    }

    public int score = 0;
    public float scoremultiplier = 10f;
    private float horizontal;
    private float vertical;

    public GameObject explosion_effect;

    public UIDocument uiDocument;
    private Label scoretext;
    void Update()
    {
        elapsed_time += Time.deltaTime;
        
        score = Mathf.FloorToInt(elapsed_time*scoremultiplier);
        Debug.Log(score);
        scoretext.text = "Score:" + score;


        
    }

    public JoystickScript joystickScript;
    void FixedUpdate()
    {
        Move();




    }
    float thrustforce = 7f;
    void Move()
    {
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");

        if(joystickScript != null &&joystickScript.inputvector.magnitude > 0.1f)
        {
            horizontal = joystickScript.inputvector.x;
            vertical = joystickScript.inputvector.y;
        }



        Vector3 movedirection = new Vector3(horizontal,-vertical,0).normalized;
        rb.AddForce(movedirection*thrustforce,ForceMode2D.Force);






        if(horizontal != 0 || vertical != 0)
        {
            power.SetActive(true);

            if (!audioSource.isPlaying)
            {
                audioSource.clip = thrust;
                audioSource.loop = true;
                audioSource.Play();
            }
            
        }
        else
        {
            power.SetActive(false);

            if (audioSource.isPlaying && audioSource.clip == thrust)
            {
                audioSource.Stop();
            }
        }


        if(movedirection != Vector3.zero)
        {
            transform.up = movedirection;
        }

        float x = joystickScript.inputvector.x;
        float y = joystickScript.inputvector.y;
        joystickdir = new Vector3(x,y,0);
        rb.AddForce(joystickdir,ForceMode2D.Force);


        
    }
    public Vector3 joystickdir;

    public AudioSource audioSource;
    public AudioClip explosion;
    public AudioClip thrust;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Enemy"))
        {
            if(score > highscore)
            {
                PlayerPrefs.SetInt("HighScore",score);
                PlayerPrefs.Save();
            }
            
            Instantiate(explosion_effect,transform.position,transform.rotation);
            AudioSource.PlayClipAtPoint(explosion,transform.position);
            wastedlabel.style.display = DisplayStyle.Flex;
            gameObject.SetActive(false);

            
            
        }
    }


}
