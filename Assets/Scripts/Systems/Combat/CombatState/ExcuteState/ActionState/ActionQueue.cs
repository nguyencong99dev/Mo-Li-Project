using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class ActionQueue
{
    readonly LinkedList<ICombatAction> list = new();
    bool isRunning;

    // Giữ overload cũ, code hiện tại không phải sửa
    public void EnqueueLast(ICombatAction a) => list.AddLast(a);
    public void EnqueueFront(params ICombatAction[] actions)
    {
        for (int i = actions.Length - 1; i >= 0; i--) list.AddFirst(actions[i]);
    }
    public void EnqueueParallel(params ICombatAction[] actions)
    => list.AddLast(new DelegateAction(ctx => Task.WhenAll(actions.Select(r => r.ExecuteAsync(ctx)))));
    // Overload mới: nhận lambda
    public void EnqueueLast(Func<SBattleContext, Task> run) 
    => list.AddLast(new DelegateAction(run));
    public void EnqueueLast(Action run) 
    => list.AddLast(new DelegateAction(run));
    public void EnqueueFront(Func<SBattleContext, Task> run) 
    => list.AddFirst(new DelegateAction(run));
    public void EnqueueFront(Action run) 
    => list.AddFirst(new DelegateAction(run));

    // Chạy song song các bước độc lập, vẫn chiếm 1 ô trong hàng chờ
    public void EnqueueParallel(params Func<SBattleContext, Task>[] runs)
        => list.AddLast(new DelegateAction(ctx => Task.WhenAll(runs.Select(r => r(ctx)))));
    public async Task RunUntilEmpty(SBattleContext ctx)
    {
        if (isRunning) return;
        isRunning = true;
        try
        {
            while (list.Count > 0)
            {
                ctx.Token.ThrowIfCancellationRequested();
                var action = list.First.Value;
                list.RemoveFirst();
                await action.ExecuteAsync(ctx);
            }
        }
        finally { isRunning = false; }
    }
    public void Clear() => list.Clear();

  
}