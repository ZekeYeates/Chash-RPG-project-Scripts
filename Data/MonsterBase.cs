using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "Monster", menuName = "Timrare/Create new monster")]
public class MonsterBase : ScriptableObject
{   
    [SerializeField] string monsterName;
    [TextArea][SerializeField] string description;
    [SerializeField] Sprite battleSpriteFront;
    [SerializeField] Sprite battleSpriteBack;
    [SerializeField] MonsterType type1;
    [SerializeField] MonsterType type2;
    [SerializeField] int maxHp;
    [SerializeField] int maxSp;
    [SerializeField] int attack;
    [SerializeField] int defense;
    [SerializeField] int spAttack;
    [SerializeField] int spDefense;
    [SerializeField] int speed;
    [SerializeField] int expYield;
    [SerializeField] GrowthRate growthRate;
    [SerializeField] List<LearnableMove> learnableMoves;
    public string Name => monsterName;
    public string Description => description;
    public Sprite BattleSpriteFront => battleSpriteFront;
    public Sprite BattleSpriteBack => battleSpriteBack;
    public MonsterType Type1 => type1;
    public MonsterType Type2 => type2;
    public int MaxHp => maxHp;
    public int MaxSp => maxSp;
    public int Attack => attack;
    public int Defense => defense;
    public int SpAttack => spAttack;
    public int SpDefense => spDefense;
    public int Speed => speed;
    public int ExpYield => expYield;
    public GrowthRate GrowthRate => growthRate;
    public List<LearnableMove> LearnableMoves => learnableMoves;
}
[System.Serializable]
public class LearnableMove
{
    [SerializeField] MoveBase moveBase;
    [SerializeField] int level;

    public MoveBase Base => moveBase;
    public int Level => level;
}
public enum GrowthRate { Fast, MediumFast, MediumSlow, Slow }