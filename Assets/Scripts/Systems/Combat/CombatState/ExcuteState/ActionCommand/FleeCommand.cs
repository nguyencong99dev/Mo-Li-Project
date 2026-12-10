using System.Threading.Tasks;
using UnityEngine;

public class FleeCommand : CombatCommand
{
    public FleeCommand(CombatController controller, SBattleContext ctx) : base(controller, ctx) { }
    public override async Task Execute(SBattleContext ctx)
    {
        
    }
}