using UnityEngine;

public class SkyScroll : MonoBehaviour
{
    public float speed = 1f;
    public float resetPosition = -18f;
    public float startPosition = 18f;

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (transform.position.x <= resetPosition)
        {
            transform.position = new Vector3(startPosition, transform.position.y, transform.position.z);
        }
    }
}