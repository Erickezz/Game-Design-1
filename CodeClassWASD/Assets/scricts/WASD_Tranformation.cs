using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class WASD_Tranformation : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed; 
    private Vector2 position; 
   // public InputActionReference movement; 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        position = transform.position;

        //Press W, Go up.
        if (Input.GetKey(KeyCode.W))
        {
            position.y += speed * Time.deltaTime; 
        }
        //Press A. Go left.
        if (Input.GetKey(KeyCode.A))
        {
            position.x -= speed * Time.deltaTime;
        }
        //Press S. Go down.
        if (Input.GetKey(KeyCode.S))
        {
            position.y -= speed * Time.deltaTime;
        }
        //Press D. Go right.
        if (Input.GetKey(KeyCode.D))
        {
            position.x += speed * Time.deltaTime;
        }
         transform.position = position;
    }
}
