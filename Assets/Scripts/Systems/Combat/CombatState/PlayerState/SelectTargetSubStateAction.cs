using System.Diagnostics;
using System.Threading.Tasks;

public class SelectTargetSubStateAction : CombatSubState
{
    public SelectTargetSubStateAction(CombatPlayerState state, SBattleContext ctx) : base(state, ctx) { }
    private TaskCompletionSource<SBattleContext> _tcsTarget;
    public async override Task<SubStateStatus> Execute()
    {
        if (Context.Target == null)
        {
            if(Context.Action == ActionType.Switch) ShowTargetUI(TargetType.Ally);
            else ShowTargetUI(Context.Action == ActionType.Skill ? Context.Skill.targetType : Context.Item.targetType);
            _tcsTarget = new TaskCompletionSource<SBattleContext>();
            EventBus<SBattleContext>.Subscribe(OnTargetSelected);

            var _result = await _tcsTarget.Task;

            EventBus<SBattleContext>.Unsubscribe(OnTargetSelected);
            EventBus<SBattleContext>.Clear();

            ApplyInput(_result);
        }
        
        if (Context.Target == null) return SubStateStatus.ChangeAction;

        return SubStateStatus.Completed;
    }
    async void OnTargetSelected(SBattleContext target)
    {
        _tcsTarget?.TrySetResult(target);
    }
}