using UnityEngine;

public class Tool : MonoBehaviour
{
    public string targetTag = "Obstacle";
    public float range = 3f;

    public void Use()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            if (hit.collider.CompareTag(targetTag))
            {
                Destroy(hit.collider.gameObject);
                AudioManager.PlayOneShot("break");
            }
        }
    }
}
