using System.Threading.Tasks;

public class CombatEndState : CombatState
{
    public CombatEndState(CombatController ctrl, SBattleContext ctx) : base(ctrl, ctx) { }
    private TaskCompletionSource<SEndBattleConfirm> _tcsAction;
    public override async Task EnterState(SBattleContext ctx)
    {
        
        _tcsAction = new TaskCompletionSource<SEndBattleConfirm>();
        EventBus<SEndBattleConfirm>.Subscribe(HandleEndBattleConfirm); // subscribe TRƯỚC publish, tránh race condition

        try
        {
            EventBus<SCombatState>.Publish(new SCombatState
            {
                State = BattleState.BattleEnd,
                Result = Context.Result,
                Reward = Controller.BattleReward
            });
            await _tcsAction.Task;
        }
        finally
        {
            EventBus<SEndBattleConfirm>.Unsubscribe(HandleEndBattleConfirm); // luôn unsubscribe, kể cả exception
        }
        
        Controller.HandleChangeScene();
    }
    public override async Task UpdateState() { }
    public override async Task ExitState()
    {
        UnityEngine.Debug.Log("Start State end");
        // await Task.CompletedTask;
    }
    async void HandleEndBattleConfirm(SEndBattleConfirm action)
    {
        _tcsAction?.TrySetResult(action);
    }
}