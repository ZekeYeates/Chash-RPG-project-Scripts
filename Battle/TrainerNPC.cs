using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
public class TrainerNPC : MonoBehaviour
{
    [SerializeField] string battleSceneName = "BattleScene";
    [SerializeField] float interactRange = 1.5f;
    private Transform playerTransform;
    private bool battleStarted = false;
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;
    }
    void Update()
    {
        if (battleStarted || playerTransform == null) return;
        float distance = Vector2.Distance(transform.position, playerTransform.position);
        if(distance <= interactRange && Keyboard.current.eKey.wasPressedThisFrame)
            StartBattle();
    }
    void StartBattle()
    {
        battleStarted = true;
        PlayerPrefs.SetString("CurrentTrainer", gameObject.name);
        SceneManager.LoadScene(battleSceneName);
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}