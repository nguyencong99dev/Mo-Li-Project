using System;
using System.Threading.Tasks;
using UnityEngine;

public class FloatingVFX : MonoBehaviour
{
    [SerializeField] Animator _animator;
    [SerializeField] AnimatorOverrideController _overide;
    private const string ACTIVE_ANIMATION = "Active";
    private TaskCompletionSource<bool> _tcs;
    public event Action<bool> IsAnimationDone;
    public void Setup(Transform t, AnimationClip vfx)
    {
        if (vfx != null)
        {
            _animator.runtimeAnimatorController = _overide;
            _overide["BaseSkill"] = vfx;
        }
        transform.position = t.position;
    }
    public void OnAnimationEnd(bool result) => IsAnimationDone?.Invoke(result);
    public async Task WaitForHitFrame()
    {
        _tcs = new TaskCompletionSource<bool>();
        void OnHit(bool value)
        {
            if (value) _tcs?.TrySetResult(value);
        }
        IsAnimationDone += OnHit;
        try
        {
            _animator.SetTrigger(ACTIVE_ANIMATION);
            await _tcs.Task;
        }
        finally
        {
            IsAnimationDone -= OnHit;
        }
    }
}
