using UnityEngine;

public class CharacterSelectSingleton : MonoBehaviour
{
    public static CharacterSelectSingleton Instance;
    public FixerSO selectedFixer;
    public int damageType = 0;
    public string playerName;
    public bool hardMode = true;

    private void Start()
    {
        if (Instance == null) Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }
    public void SetFixer(FixerSO fixer_) { selectedFixer = fixer_; }
    public FixerSO GetFixer() { return selectedFixer; }
    public void SetDamageType(int index) { damageType = index; }
    public int GetDamageType() { return damageType; }
    public void SetPlayerName(string s) {  playerName = s; }
    public string GetPlayerName() { return playerName; }
    public void ToggleDifficulty(bool b) { hardMode = !hardMode; }
    public bool GetDifficulty() { return hardMode; }

}
