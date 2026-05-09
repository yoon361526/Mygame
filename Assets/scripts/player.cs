using UnityEngine;

public class player : MonoBehaviour
{
    [SerializeField]
    private float  moveSpeed;
     void Update()
    {
        // float horizontalInput = Input.GetAxisRaw("Horizontal");
        // float verticalInput = Input.GetAxisRaw("Vertical");
        // Vector3 moveTo = new Vector3(horizontalInput,0f, 0f);
        // transform.position += moveTo * moveSpeed * Time.deltaTime;

        // Vector3 moveTo = new Vector3(moveSpeed * Time.deltaTime, 0, 0);
        // if (Input.GetKey(KeyCode.LeftArrow))
        // {
        //     transform.position -= moveTo;
        // }
        // else if(Input.GetKey(KeyCode.RightArrow))
        // {
        //     transform.position += moveTo;
        // }

        Vector3 mousePos = Camera.main.ScreenToViewportPoint(Input.mousePosition);
        float toX = Mathf.Clamp(mousePos.x,-2.35f,2.35f);
        transform.position = new Vector3(toX, transform.position.y,transform.position.z);
    }
}
