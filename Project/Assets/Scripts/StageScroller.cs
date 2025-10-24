using UnityEngine;

public class StageScroller : MonoBehaviour
{
    [SerializeField] float speed;
    float top = 49.0f;
    float bottom = -23.0f;

    void Start()
    {
        
    }

    void Update()
    {
        if (transform.position.y <= bottom)
        {
            transform.position = new Vector2(transform.position.x, top);
        }

        transform.position -= new Vector3(0, speed * Time.deltaTime);
    }
}
