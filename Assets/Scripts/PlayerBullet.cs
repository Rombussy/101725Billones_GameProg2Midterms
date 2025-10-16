using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public GameObject Enemy;
    private Rigidbody rb;
    public float force;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Enemy = GameObject.FindGameObjectWithTag("Enemy");

        Vector3 direction = Enemy.transform.position - transform.position; //direction from player to enemy
        rb.linearVelocity = new Vector2(direction.x, direction.y).normalized * force; //We can control the speed of the in the editor
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 8)
        {
            Destroy(gameObject);
        }
    }
    //void OnTriggerEnter(Collider other)
    //{
       // if (other.gameObject.CompareTag("Enemy"))
       // {
           // Destroy(other.gameObject);
          //  Destroy(gameObject);
        //}
    }

