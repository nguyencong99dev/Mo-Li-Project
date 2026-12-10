using System.Threading.Tasks;

public class ConfirmActionSubStateAction : CombatSubState
{
    public ConfirmActionSubStateAction(CombatPlayerState state,SBattleContext ctx) : base(state,ctx) { }
    private TaskCompletionSource<SBattleContext> _tcsAction;
    public async override Task<SubStateStatus> Execute()
    {
        _tcsAction = new TaskCompletionSource<SBattleContext>();
        EventBus<SBattleContext>.Subscribe(OnActionSelected);

        var _result = await _tcsAction.Task;

        EventBus<SBattleContext>.Unsubscribe(OnActionSelected);

        EventBus<SBattleContext>.Clear();

        ApplyInput(_result);
        
        return SubStateStatus.Completed;
    }
    async void OnActionSelected(SBattleContext confirm)
    {
        _tcsAction?.TrySetResult(confirm);
    }
}