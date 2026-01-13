
using Unity.VisualScripting;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{

    private Rigidbody2D rb;
    public PlayerScriptr playersc;
    void Start()
    {
        
        rb = transform.GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(1f,1f).normalized *speed;

        
    }


    void Update()
    {
        speed = (playersc.score*100/1000 +5);

        
    }

    public float speed = 5f;

    void OnCollisionEnter2D(Collision2D collision)
    {
      Vector2 currentvelocity = rb.linearVelocity;
      float rx = Random.Range(-1f,1f);
      float ry = Random.Range(-1f,1f);

      Vector2 randomdir = (currentvelocity.normalized + new Vector2(rx,ry)).normalized;
      rb.linearVelocity = randomdir * speed;



        
    }
}
