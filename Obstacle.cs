using UnityEngine;

public class Obstacle : MonoBehaviour
{
    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            var pc = col.gameObject.GetComponent<PlayerController>();
            if (pc && (pc.shield == null || !pc.shield.active))
            {
                GameManager.Instance.PlayerHit();
            }
        }
    }
}
