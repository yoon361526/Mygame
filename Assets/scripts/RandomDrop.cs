using UnityEngine;

public class RandomDrop : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 6f;
    void Update()
    {
         transform.position += Vector3.down * moveSpeed * Time.deltaTime;
        if (transform.position.y < -10)
    {
        transform.position = new Vector3(
        transform.position.x,
        10f,
        transform.position.z
        );
    }   
    }
}
