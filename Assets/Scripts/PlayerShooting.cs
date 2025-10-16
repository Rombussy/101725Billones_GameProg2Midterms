using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bullet;
    public Transform bulletposition;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime; // time of float will go up in a second

        if (timer > 4)
        {
            timer = 0;
            shoot();
        }
    }
    void shoot()
    {
        GameObject newBullet = Instantiate(bullet, bulletposition.position, Quaternion.identity);

        // Get the player's current material and it applies to the bullet
        Renderer playerRenderer = GetComponent<Renderer>();
        Renderer bulletRenderer = newBullet.GetComponent<Renderer>();
        if (bulletRenderer != null && playerRenderer != null)
        {
            bulletRenderer.material = playerRenderer.material;

        }

    }
}
