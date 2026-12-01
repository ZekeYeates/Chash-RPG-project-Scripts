using UnityEngine;
using System.Collections.Generic;
public class BattleMonster
{
    public MonsterBase Base { get; private set; }
    public int Level { get; private set; }
    public int CurrentHp { get; private set; }
    public int MaxHp { get; private set; }
    public int CurrentSp { get; private set; }
    public int MaxSp { get; private set; }
    public int Attack { get; private set; }
    public int Defense { get; private set; }
    public int SpAttack { get; private set; }
    public int SpDefense { get; private set; }
    public int Speed { get; private set; }
    public bool IsGuarding { get; private set; }
    public bool IsDead { get; private set; }
    public StatusCondition Status { get; private set; }
    public int StatusTimer { get; private set; }
    public List<MoveBase> Moves { get; private set; }
    public BattleMonster(MonsterBase monsterBase, int level)
    {
        Base = monsterBase;
        Level = level;
        MaxHp = CalculateStat(Base.MaxHp);
        MaxSp = Base.MaxSp;
        CurrentHp = MaxHp;
        CurrentSp = MaxSp;
        Attack = CalculateStat(Base.Attack);
        Defense = CalculateStat(Base.Defense);
        SpAttack = CalculateStat(Base.SpAttack);
        SpDefense = CalculateStat(Base.SpDefense);
        Speed = CalculateStat(Base.Speed);
        Status = StatusCondition.None;
        IsGuarding = false;
        IsDead = false;
        Moves = new List<MoveBase>();
        foreach (var learnableMove in Base.LearnableMoves)
        {
            if (learnableMove.Level <= level)
                Moves.Add(learnableMove.Base);
        }
    }
     int CalculateStat(int baseStat)
    {
        return Mathf.FloorToInt((2 * baseStat * Level) / 100f) + 5;
    }
    public void TakeDamage (int damage)
    {
        if (IsDead) return;
        int actualDamage = IsGuarding ? damage / 2 : damage;
        CurrentHp = Mathf.Max(CurrentHp - actualDamage, 0);
        if (CurrentHp == 0)
        IsDead = true;
    }
    public bool DrainSp(int amount)
    {
        if (CurrentSp < amount)
            return false;
        CurrentSp -= amount;
        return true;
    }
    public void SetGuard(bool guarding)
    {
        IsGuarding = guarding;
    }
    public void ApplyStatus(StatusCondition condition, int timer = 0)
    {
        if (Status != StatusCondition.None) return;
        Status = condition;
        StatusTimer = timer;
    }
    public void ProcessStatusEffect()
    {
        if (Status == StatusCondition.None) return;
        switch (Status)
        {
            case StatusCondition.Burned:
                TakeDamage(Mathf.Max(1, MaxHp / 8));
                break;
            case StatusCondition.Poisoned:
                TakeDamage(Mathf.Max(1, MaxHp / 8));
                break;
            case StatusCondition.Sleeping:
                StatusTimer--;
                if (StatusTimer <= 0)
                    Status = StatusCondition.None;
                break;
            case StatusCondition.Paralyzed:
                break;
        }
    }
    public void ClearStatus()
    {
        Status = StatusCondition.None;
        StatusTimer = 0;
    }
}