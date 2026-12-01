using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class HpSpBar : MonoBehaviour
{
    [SerializeField] private Image hpBar;
    [SerializeField] private Image spBar;
    public void SetValues(int  currentHp, int maxHP, int currentSp, int maxSp)
    {
        hpBar.fillAmount = (float)currentHp / maxHP;
        spBar.fillAmount = (float)currentSp / maxSp;
    }
    public IEnumerator AnimateHpBar(int currentHp, int maxHp)
    {
        float targetFill = (float)currentHp / maxHp;
        float currentFill = hpBar.fillAmount;
        float elapsed = 0f;
        float duration = 0.5f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            hpBar.fillAmount = Mathf.Lerp(currentFill, targetFill, elapsed / duration);
            yield return null;
        }
        hpBar.fillAmount = targetFill;
    }
    public void UpdateSpBar(int currentSp, int maxSp)
    {
        spBar.fillAmount = (float)currentSp / maxSp;
    }
}
