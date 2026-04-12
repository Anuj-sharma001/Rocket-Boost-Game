using UnityEngine;

public class Oscillator : MonoBehaviour
{
    Vector3 start_position;
    Vector3 end_position;
    float movement_factor;
    [SerializeField] float speed;
    [SerializeField] Vector3 movement_vector;
    void Start()
    {
        start_position = transform.position;
        end_position = start_position + movement_vector;
    }

    // Update is called once per frame
    void Update()
    {
        movement_factor = Mathf.PingPong(Time.time * speed, 1f);
        transform.position = Vector3.Lerp(start_position, end_position, movement_factor);
    }
}
