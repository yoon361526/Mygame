using System;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;

public class player : MonoBehaviour
{
    [SerializeField]
    private float  moveSpeed;
    [SerializeField]
    private GameObject weapon;
    
    [SerializeField]
    private Transform shootTransform;

    [SerializeField]
    private float shootInterval = 0.05f;
    private float lastShotTime = 0f;

     void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");
        Vector3 moveTo = new Vector3(horizontalInput,0f, 0f);
        transform.position += moveTo * moveSpeed * Time.deltaTime;
        //키보드 방향키로 x좌표 방향 이동하는 기능

        // Vector3 moveTo = new Vector3(moveSpeed * Time.deltaTime, 0, 0);
        // if (Input.GetKey(KeyCode.LeftArrow))
        // {
        //     transform.position -= moveTo;
        // }
        // else if(Input.GetKey(KeyCode.RightArrow))
        // {
        //     transform.position += moveTo;
        // }

        // Vector3 mousePos = Camera.main.ScreenToViewportPoint(Input.mousePosition);
        // float toX = Mathf.Clamp(mousePos.x,-2.35f,2.35f);
        // transform.position = new Vector3(toX, transform.position.y,transform.position.z);

        Shoot();
    }

    void Shoot()
    {
        if (Time.time - lastShotTime > shootInterval)
        {
            Instantiate(weapon,shootTransform.position, Quaternion.identity);
            lastShotTime = Time.time;    
        }
        
    }
}
