using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public PlayerController player;
    public int shieldCost = 20;
    public int toolCost = 30;
    public int speedCost = 15;

    public void BuyShield()
    {
        if (player.SpendCoins(shieldCost))
            UIManager.Instance.Message("Escudo comprado! Pressione Q para ativar.");
        else UIManager.Instance.Message("Moedas insuficientes.");
    }

    public void BuyTool()
    {
        if (player.SpendCoins(toolCost))
            UIManager.Instance.Message("Ferramenta comprada! Pressione E para usar.");
        else UIManager.Instance.Message("Moedas insuficientes.");
    }

    public void BuySpeed()
    {
        if (player.SpendCoins(speedCost)) StartCoroutine(SpeedBuff());
        else UIManager.Instance.Message("Moedas insuficientes.");
    }

    System.Collections.IEnumerator SpeedBuff()
    {
        float t = 8f;
        float original = player.moveSpeed;
        player.moveSpeed *= 1.5f;
        UIManager.Instance.Message("Velocidade +");
        yield return new WaitForSeconds(t);
        player.moveSpeed = original;
    }
}
