using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public TextMeshProUGUI coinsText;
    public GameObject shopPanel;
    public TextMeshProUGUI messageText;

    void Awake() { Instance = this; }

    public void SetCoins(int c) { if (coinsText) coinsText.text = c.ToString(); }
    public void ToggleShop() { if (shopPanel) shopPanel.SetActive(!shopPanel.activeSelf); }
    public void Message(string t, float seconds=2f) { StartCoroutine(Show(t, seconds)); }

    System.Collections.IEnumerator Show(string t, float s){
        if (messageText){
            messageText.gameObject.SetActive(true);
            messageText.text = t;
            yield return new WaitForSeconds(s);
            messageText.gameObject.SetActive(false);
        }
    }
}
