using System.Threading.Tasks;

public class SelectSubStateAction : CombatSubState
{
    public SelectSubStateAction(CombatPlayerState state, SBattleContext ctx) : base(state, ctx) { }
    private TaskCompletionSource<SBattleContext> _tcsAction;
    public async override Task<SubStateStatus> Execute()
    {
        if (Context.Skill == null && Context.Item == null)
        {
            _tcsAction = new TaskCompletionSource<SBattleContext>();
            EventBus<SBattleContext>.Subscribe(OnActionSelected);

            var _result = await _tcsAction.Task;

            EventBus<SBattleContext>.Unsubscribe(OnActionSelected);
            EventBus<SBattleContext>.Clear();

            ApplyInput(_result);
        }

        if (Context.Action != ActionType.None)
        {
            return SubStateStatus.Completed;
        }
        else
        {
            return SubStateStatus.Cancel;
        }
    }
    async void OnActionSelected(SBattleContext battleAction)
    {
        _tcsAction?.TrySetResult(battleAction);
    }
}