using UnityEngine;
using System.Collections;

public class Shield : MonoBehaviour
{
    public GameObject visual;
    public float duration = 5f;
    public bool active;

    public void Activate()
    {
        if (active) return;
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        active = true;
        if (visual) visual.SetActive(true);
        yield return new WaitForSeconds(duration);
        if (visual) visual.SetActive(false);
        active = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!active) return;
        if (other.CompareTag("Enemy") || other.CompareTag("Obstacle"))
        {
            // neutraliza
            Destroy(other.gameObject);
        }
    }
}
