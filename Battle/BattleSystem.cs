using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class BattleSystem : MonoBehaviour
{
    [SerializeField] MonsterBase playerMonsterBase;
    [SerializeField] MonsterBase enemyMonsterBase;
    [SerializeField] int playerLevel = 10;
    [SerializeField] int enemyLevel = 10;
    [SerializeField] SpriteRenderer playerSprite;
    [SerializeField] SpriteRenderer enemySprite;
    [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] GameObject actionMenu;
    [SerializeField] GameObject moveMenu;
    [SerializeField] TextMeshProUGUI[] moveButtons;
    [SerializeField] HpSpBar playerHpSpBar;
    [SerializeField] HpSpBar enemyHpSpBar;
    [SerializeField] ResultScreen resultScreen;
    BattleMonster playerMonster;
    BattleMonster enemyMonster;
    bool isPlayerTurn;
    bool battleOver;
    bool playerActionComplete;
    void Start()
    {
        playerMonster = new BattleMonster(playerMonsterBase, playerLevel);
        enemyMonster = new BattleMonster(enemyMonsterBase, enemyLevel);
        playerHpSpBar.SetValues(playerMonster.CurrentHp, playerMonster.MaxHp, playerMonster.CurrentSp, playerMonster.MaxSp);
        enemyHpSpBar.SetValues(enemyMonster.CurrentHp, enemyMonster.MaxHp, enemyMonster.CurrentSp, enemyMonster.MaxSp);
        playerSprite.sprite = playerMonster.Base.BattleSpriteFront;
        enemySprite.sprite = enemyMonster.Base.BattleSpriteFront;
        StartCoroutine(SetupBattle());
    }
    IEnumerator SetupBattle()
    {
        actionMenu.SetActive(false);
        moveMenu.SetActive(false);
        yield return StartCoroutine(TypeDialogue("An Enemy " + enemyMonster.Base.Name + " Faces you..."));
        yield return new WaitForSeconds(1f);
        isPlayerTurn = playerMonster.Speed >= enemyMonster.Speed;
        StartCoroutine(BattleLoop());
    }
    IEnumerator BattleLoop()
    {
        while(!battleOver)
        {
            if(isPlayerTurn)
                yield return StartCoroutine(PlayerTurn());
            else
                yield return StartCoroutine(EnemyTurn());
            if(playerMonster.IsDead || enemyMonster.IsDead)
            {
                battleOver = true;
                yield return StartCoroutine(EndBattle());
            }
            else
            {
                isPlayerTurn = !isPlayerTurn;
            }
        }
    }
    IEnumerator PlayerTurn()
    {
        playerActionComplete = false;
        playerMonster.SetGuard(false);
        yield return StartCoroutine(TypeDialogue("What will " +playerMonster.Base.Name+ " do?"));
        actionMenu.SetActive(true);
        yield return new WaitUntil(() => playerActionComplete);
    }
    public void OnAttackSelected()
    {
        actionMenu.SetActive(false);
        moveMenu.SetActive(true);
        for(int i = 0; i < moveButtons.Length; i++)
        {
            if(i < playerMonster.Moves.Count)
            {
                moveButtons[i].text = playerMonster.Moves[i].Name;
                moveButtons[i].transform.parent.gameObject.SetActive(true);
            }
            else
            {
                moveButtons[i].transform.parent.gameObject.SetActive(false);
            }
        }
    }
    public void OnMoveSelected(int moveIndex)
    {
        moveMenu.SetActive(false);
        actionMenu.SetActive(false);
        StartCoroutine(ExecutePlayerMove(moveIndex));
    }
    IEnumerator ExecutePlayerMove(int moveIndex)
    {
        yield return StartCoroutine(UseMove(playerMonster, enemyMonster, playerMonster.Moves[moveIndex]));
        playerActionComplete = true;
    }
    public void OnGuardSelected()
    {
        playerMonster.SetGuard(true);
        actionMenu.SetActive(false);
        StartCoroutine(ExecuteGuard());
    }
    IEnumerator ExecuteGuard()
    {
        yield return StartCoroutine(TypeDialogue(playerMonster.Base.Name + " is guarding!"));
        playerActionComplete = true;
    }
    public void onItemSelected()
    {
        actionMenu.SetActive(false);
        StartCoroutine(ExecuteItem());
    }
    IEnumerator ExecuteItem()
    {
        yield return StartCoroutine(TypeDialogue("You have no items!"));
        actionMenu.SetActive(true);
    }
    public void OnRunSelected()
    {
        actionMenu.SetActive(false);
        StartCoroutine(ExecuteRun());
    }
    IEnumerator ExecuteRun()
    {
        yield return StartCoroutine(RunAttempt());
    }

    IEnumerator RunAttempt()
    {
        int chance = Random.Range(0,100);
        if (chance < 50)
        {
            yield return StartCoroutine(TypeDialogue(" Got away safely!"));
            yield return new WaitForSeconds(1f);
            SceneManager.LoadScene("Overworld");
        }
        else
        {
            yield return StartCoroutine(TypeDialogue(" Can't Escape!"));
            playerActionComplete = true;

        }
    }
    IEnumerator UseMove(BattleMonster attacker, BattleMonster defender, MoveBase move)
    {
        bool spDrained = attacker.DrainSp(move.SpCost);
        if (attacker == playerMonster)
            playerHpSpBar.UpdateSpBar(playerMonster.CurrentSp, playerMonster.MaxSp);
        else
            enemyHpSpBar.UpdateSpBar(enemyMonster.CurrentSp, enemyMonster.MaxSp);
        if (!spDrained)
        {
            yield return StartCoroutine(TypeDialogue(attacker.Base.Name + " is out of SP!"));
            yield break;
        }
        if  (attacker.Status == StatusCondition.Sleeping)
        {
            yield return StartCoroutine(TypeDialogue(attacker.Base.Name + " is fast asleep!"));
            yield break;
        }
        if (attacker.Status == StatusCondition.Paralyzed && Random.Range(0,100) < 25)
        {
            yield return StartCoroutine(TypeDialogue(attacker.Base.Name + " is paralyzed! It can't move!"));
            yield break;
        }
            yield return StartCoroutine(TypeDialogue(attacker.Base.Name + " used " + move.Name + "!"));
            yield return new WaitForSeconds(0.5f);
            if (move.Category != MoveCategory.Status)
        {
            int damage = DamageCalculator.Calculate(attacker, defender, move);
            defender.TakeDamage(damage);
            if (defender == playerMonster)
                yield return StartCoroutine(playerHpSpBar.AnimateHpBar(playerMonster.CurrentHp, playerMonster.MaxHp));
            else
                yield return StartCoroutine(enemyHpSpBar.AnimateHpBar(enemyMonster.CurrentHp, enemyMonster.MaxHp));
            float typeMultiplier = TypeChart.GetMultiplier(move.Type, defender.Base.Type1, defender.Base.Type2);
            if (typeMultiplier > 1f )
                yield return StartCoroutine(TypeDialogue(" It's Super Effective!"));
            else if (typeMultiplier < 1f)
                yield return StartCoroutine(TypeDialogue(" It's not very effective..."));
        }
        if (move.Effect != MoveEffect.None && Random.Range(0,100) < move.EffectChance)
            yield return StartCoroutine(ApplyMoveEffect(move.Effect, attacker, defender));
        attacker.ProcessStatusEffect();
        yield return new WaitForSeconds(0.5f);
    }
    IEnumerator ApplyMoveEffect(MoveEffect effect, BattleMonster attacker, BattleMonster defender)
    {
        switch(effect)
        {
            case MoveEffect.Poison:
                defender.ApplyStatus(StatusCondition.Poisoned);
                yield return StartCoroutine(TypeDialogue(defender.Base.Name + " Was Poisoned!"));
                break;
            case MoveEffect.Burn:
                defender.ApplyStatus(StatusCondition.Burned);
                yield return StartCoroutine(TypeDialogue(defender.Base.Name + " Was Burned!"));
                break;
            case MoveEffect.Paralyze:
                defender.ApplyStatus(StatusCondition.Paralyzed);
                yield return StartCoroutine(TypeDialogue(defender.Base.Name + " Was Paralyzed!"));
                break;
            case MoveEffect.Sleep:
                defender.ApplyStatus(StatusCondition.Sleeping, Random.Range (2,5));
                yield return StartCoroutine(TypeDialogue(defender.Base.Name + " Fell asleep!"));
                break;
            case MoveEffect.RaiseAtk:
                yield return StartCoroutine(TypeDialogue(attacker.Base.Name + "'s attack rose!"));
                break;
            case MoveEffect.LowerAtk:
                yield return StartCoroutine(TypeDialogue(defender.Base.Name + "'s attack fell!"));
                break;
        }
    }
    IEnumerator EnemyTurn()
    {
        enemyMonster.SetGuard(false);
        yield return new WaitForSeconds(1f);
        MoveBase chosenMove = chooseEnemyMove();
        yield return StartCoroutine(UseMove(enemyMonster, playerMonster, chosenMove));
    }
    MoveBase chooseEnemyMove()
    {
        MoveBase bestMove = null;
        float bestScore = -1f;
        foreach (var move in enemyMonster.Moves)
        {
            if (enemyMonster.CurrentSp < move.SpCost) continue;
            float score = 0f;
            if(move.Category != MoveCategory.Status)
            {
                float typeMultiplier = TypeChart.GetMultiplier(move.Type, playerMonster.Base.Type1, playerMonster.Base.Type2);
                score = move.Power*typeMultiplier;
                if (move.Type == enemyMonster.Base.Type1 || move.Type == enemyMonster.Base.Type2)
                    score *= 1.5f;
            }
            else
            {
            score = playerMonster.CurrentHp > playerMonster.MaxHp * 0.5f ? 30f : 10f;
            }
            score += Random.Range(0f,10f);
            if(score>bestScore)
            {
                bestScore = score;
                bestMove = move;
            }
        }
        return bestMove ?? enemyMonster.Moves[0];
    }   
        
    IEnumerator EndBattle()
    {
        if(enemyMonster.IsDead)
        {
            yield return StartCoroutine(TypeDialogue(enemyMonster.Base.Name + " was defeated!"));
            yield return new WaitForSeconds(1f);
            yield return StartCoroutine(TypeDialogue(playerMonster.Base.Name + " wins!"));
            yield return new WaitForSeconds(1f);
            resultScreen.ShowResult(true);
        }
        else if (playerMonster.IsDead)
        {
            yield return StartCoroutine(TypeDialogue(playerMonster.Base.Name + " Has fallen... permanently."));
            yield return new WaitForSeconds(1f);
            yield return StartCoroutine(TypeDialogue("You lost the battle."));
            yield return new WaitForSeconds(1f);
            resultScreen.ShowResult(false);
        }
    }
    IEnumerator TypeDialogue(string message)
    {
        dialogueText.text = "";
        foreach (char letter in message.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.03f);
        }
        yield return new WaitForSeconds(1f);
    }
}