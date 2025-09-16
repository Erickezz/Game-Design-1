using UnityEngine;
using UnityEngine.InputSystem;

public class WASd_5 : MonoBehaviour
{
    //variables
    public float speed;
    private Vector3 position;
    public InputActionReference movement; 

    
    // Update is called once per frame
    void Update()
    {
        position = movement.action.ReadValue<Vector2>() * Time.deltaTime;
        transform.position += position; 
    }
}
