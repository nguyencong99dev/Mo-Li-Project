using System.Threading.Tasks;

public abstract class CombatCommand
{
    protected CombatController Controller;
    protected SBattleContext   Context ;
    public CombatSlotMonster Actor => Context.Actor;
    public CombatSlotMonster Target => Context.Target;
    public CombatCommand(CombatController ctrl,SBattleContext ctx)
    {
        Controller = ctrl;
        Context = ctx;
    }
    public abstract Task Execute(SBattleContext ctx);

}