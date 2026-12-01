using UnityEngine;

public enum MoveCategory { Physical, Special, Status }
public enum MoveEffect
{
    None,
    Burn, Poison, Paralyze, Sleep, Freeze,
    RaiseAtk, RaiseDef, RaiseSpAtk, RaiseSpDef, RaiseSpd,
    LowerAtk, LowerDef, LowerSpAtk, LowerSpDef, LowerSpd, LowerAcc
}
[CreateAssetMenu(fileName = "Move", menuName = "Timrare/Create New Move")]
public class MoveBase : ScriptableObject
{
    [SerializeField] string moveName;
    [TextArea, SerializeField] string description;
    [SerializeField] MonsterType type;
    [SerializeField] MoveCategory category;
    [SerializeField] int power;
    [SerializeField] int accuracy;
    [SerializeField] int spCost;
    [SerializeField] MoveEffect effect;
    [SerializeField] int effectChance;
    public string Name => moveName;
    public string Description => description;
    public MonsterType Type => type;
    public MoveCategory Category => category;
    public int Power => power;
    public int Accuracy => accuracy;
    public int SpCost => spCost;
    public MoveEffect Effect => effect;
    public int EffectChance => effectChance; 
}