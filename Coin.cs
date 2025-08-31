using UnityEngine;

public class Coin : MonoBehaviour
{
    public int amount = 1;
    public float rotateSpeed = 90f;

    void Update() => transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);

    void OnTriggerEnter(Collider other)
    {
        var pc = other.GetComponent<PlayerController>();
        if (pc)
        {
            pc.AddCoins(amount);
            AudioManager.PlayOneShot("coin");
            Destroy(gameObject);
        }
    }
}
