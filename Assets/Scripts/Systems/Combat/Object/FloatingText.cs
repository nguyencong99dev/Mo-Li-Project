using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;


public class FloatingText : MonoBehaviour
{
    [SerializeField] MeshRenderer meshRenderer;
    [SerializeField] TextMesh textMesh;
    [SerializeField] Animator _animator;
    private const string ACTIVE_ANIMATION = "Active";
    private TaskCompletionSource<bool> _tcs;
    public event Action<FloatingText> OnComplete;
    public event Action<bool> IsAnimationDone;
    public void Setup(Transform t, string floatText)
    {
        meshRenderer.sortingLayerName = "UI";
        meshRenderer.sortingOrder = 5;
        textMesh.text = floatText;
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
