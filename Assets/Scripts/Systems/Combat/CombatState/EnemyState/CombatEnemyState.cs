using System.Collections;
using System.Threading.Tasks;

public class CombatEnemyState : CombatState
{
    public CombatEnemyState(CombatController ctrl, SBattleContext ctx) : base(ctrl, ctx) { }

    public override async Task EnterState(SBattleContext ctx)
    {
        switch (Actor.Status)
        {
            case MonsterStatus.Dead:
                Context.Action = ActionType.Switch;
                Context.Monster = ChangeActor();
                break;
            case MonsterStatus.Active:
                Context.Action = ActionType.Skill;
                Context.Skill = SelectSkill();
                Context.Target = SelectTarget();
                break;
            case MonsterStatus.Captured:
                Context.Action = ActionType.Switch;
                Context.Monster = ChangeActor();
                break;
        }
        await Controller.ChangeState(new CombatExcuteState(Controller, Context));
    }
    public override async Task UpdateState()
    {

    }
    public override async Task ExitState()
    {
        UnityEngine.Debug.Log("Enemy State End");
        await Task.CompletedTask;
    }
    public CombatSlotMonster SelectTarget()
    {
        return Controller.TurnOrder.Find(x => x.IsPlayerMonster == true);
    }
    public SOSkill SelectSkill()
    {
        if (Actor.CurrentHP / Actor.MaxHP < 0.5) return Actor.GetMonsterSkill().Find(x => x.skillType == SkillType.Restore);
        return Actor.GetMonsterSkill()[0]; ;
    }
    public CombatSlotMonster ChangeActor()
    {
        var _monster = Controller.EnemyParty.Find(a => a.Status == MonsterStatus.Active);
        return _monster;
    }
}