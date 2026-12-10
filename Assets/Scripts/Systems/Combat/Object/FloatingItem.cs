using System;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class FloatingItem : MonoBehaviour, ICombatItem
{
    [SerializeField] Animator _animator;
    [SerializeField] ParticleSystem captureBurstPrefab;
    public SOItem Item { get; private set; }
    private readonly float _duration = 1f;
    private Transform Target;
    public void Setup(Transform a, Transform t, SOItem item)
    {
        Item = item;
        if (a == null) transform.position = new Vector3(-11, -7, 0);
        else transform.position = a.position;
        Target = t;
        if (item.animatorController) _animator.runtimeAnimatorController = Item.animatorController;
    }

    public async Task WaitForHitFrame()
    {
        Vector3 hitPos = Target.position + Vector3.down * 0.5f;
        await CombatCalculator.MoveAsync(transform, transform.position, hitPos, _duration);
    }
    public async Task<bool> PlayAnimation(string trigger)
    {
        _animator.SetTrigger(trigger);
        int workingState = Animator.StringToHash("Base Layer.Working");
        while (true)
        {
            AnimatorStateInfo state = _animator.GetCurrentAnimatorStateInfo(0);
            if (state.fullPathHash == workingState && !_animator.IsInTransition(0) && state.normalizedTime >= 1f)
                return true;
            await Task.Yield();
        }
    }
    public void OnCaptureEvent() => captureBurstPrefab.Play();

    public void TriggerAnimator(string trigger) => _animator.SetTrigger(trigger);
}
