using UnityEngine;

public class PlayerMain : MonoBehaviour
{
    public Material[] colors; //slots for the colors
    private Renderer playerRenderer; //basically this is the remote control to change how the player looks. 
    private int colorIndex = 0; // it keep track of which color its on 
    private float cooldown = 1f;
    void Start()
    {
        playerRenderer = GetComponent<Renderer>();

        if (colors.Length > 0 && colors[0] != null)
        playerRenderer.material = colors[0]; //initial color of the player
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= cooldown)  
        {
            ColorChanger();
            cooldown = Time.time + 1f; 
        }
    }

    void ColorChanger()
    {
        if (colors.Length == 0) return; //it stops when THERE ARE NO COLORS
        colorIndex = (colorIndex + 1) % colors.Length; //it will loop back to 0 when it reaches the end of the array

        if (colors[colorIndex] != null) //this looks the current color in the array
                                        //null checks if the slot is not empty
        {
            playerRenderer.material = colors[colorIndex]; //new material in the list
        }
    }
}
