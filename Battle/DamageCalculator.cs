using UnityEngine;
public static class DamageCalculator
{
    public static int Calculate(BattleMonster attacker, BattleMonster defender, MoveBase move)
    {
        if (move.Category ==  MoveCategory.Status)
            return 0;
        float attack = move.Category == MoveCategory.Physical
        ? attacker.Attack
        : attacker.SpAttack;
        float defence = move.Category == MoveCategory.Physical
        ? defender.Defense
        : defender.SpDefense;
        float typeMultiplier = TypeChart.GetMultiplier(move.Type, defender.Base.Type1, defender.Base.Type2);
        float stab = (move.Type == attacker.Base.Type1 || move.Type == attacker.Base.Type2) ? 1.5f : 1f;
         // Stab means Same Type Attack Bonus (multiplies the move damage by 1.5 if the move's type is the same as the monster's type)
        float burnPenalty = (attacker.Status == StatusCondition.Burned && move.Category == MoveCategory.Physical) ? 0.5f : 1f;
        float randomFactor = Random.Range(0.85f, 1f);
        float damage =((2f * 10f / 5f + 2f)) * move.Power * (attack/defence) /50f + 2f * typeMultiplier * stab * burnPenalty * randomFactor;
        return Mathf.Max(1, Mathf.FloorToInt(damage));
    }  
}