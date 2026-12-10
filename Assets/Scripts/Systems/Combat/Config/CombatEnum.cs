public enum BattleState
{
    BattleStart,
    PlayerTurn,
    EnemyTurn,
    ExecuteAction,
    CheckBattleEnd,
    BattleEnd
}
public enum BattleResult
{
    Ongoing, 
    Win, 
    Lose, 
}
public enum SubStateStatus
{
    Completed,
    Back,
    ChangeAction,
    Cancel
}
public enum SubStateAction
{
    SelectedAction = 1,
    SelectedTarget = 2,
    ConfirmAction = 3,
    End = 4,
}
public enum ActionType
{
    None,
    Skill,
    Item,
    Switch,
    Capture,
    Flee,
}
public enum HUDTypeDisplay
{
    VFX,
    Skill,
    Item,
    Capture,
    Flee,
}
public enum ActionState
{
    Add,
    Remove,
}
public enum MonsterStatus
{
    Active, 
    Dead, 
    Captured, 
    Fled
}