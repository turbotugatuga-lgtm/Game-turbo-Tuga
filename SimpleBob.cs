using UnityEngine;

public class SimpleBob : MonoBehaviour
{
    public float amplitude = 0.08f;
    public float frequency = 1f;
    Vector3 start;
    void Start(){ start = transform.position; }
    void Update(){
        transform.position = start + new Vector3(0, Mathf.Sin(Time.time * frequency) * amplitude, 0);
    }
}
