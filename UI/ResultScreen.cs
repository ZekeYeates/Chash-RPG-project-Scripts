using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class ResultScreen : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI resultText;
    public void ShowResult(bool playerWon)
    {
        gameObject.SetActive(true);
        resultText.text = playerWon ? "VICTORY!" : "DEFEATED...";
        resultText.color = playerWon ? Color.yellow : Color.red;
    }
    public void OnReturnPressed()
    {
        SceneManager.LoadScene("Overworld");
    }
}