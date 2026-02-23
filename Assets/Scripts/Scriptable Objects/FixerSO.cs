using UnityEngine;

[CreateAssetMenu(fileName = "FixerSO", menuName = "Fixer/FixerSO")]
public class FixerSO : ScriptableObject
{
    public string characterName;
    public Sprite association;
}

public enum DamageType
{
    BLUNT,
    PIERCE,
    SLASH
}

public enum Difficulty
{
    EASY,
    MEDIUM,
    HARD
}