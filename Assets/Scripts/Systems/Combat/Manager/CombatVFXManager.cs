
using System.Threading.Tasks;
using UnityEngine;

public class CombatVFXManager : MonoBehaviour
{
    [SerializeField] private int poolSize = 10;
    [SerializeField] private Transform canvasVFX;
    [SerializeField] private Transform canvasText;
    [SerializeField] private Transform canvasProjectile;
    [SerializeField] private FloatingText prefabText;
    [SerializeField] private FloatingVFX prefabVFX;
    [SerializeField] private FloatingItem prefabItem;
    private GenericObjectPool<FloatingText> _poolText;
    private GenericObjectPool<FloatingVFX> _poolVFX;
    private GenericObjectPool<FloatingItem> _poolItem;
    public static CombatVFXManager Instance { get; private set; }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            return;
        }
        _poolText = new GenericObjectPool<FloatingText>(prefabText, canvasText.transform, poolSize);
        _poolVFX = new GenericObjectPool<FloatingVFX>(prefabVFX, canvasVFX.transform, poolSize);
        _poolItem = new GenericObjectPool<FloatingItem>(prefabItem, canvasProjectile.transform, poolSize);
    }
    private void OnDestroy()
    {
        if (Instance != null) Destroy(Instance);
    }

    public async Task PlayAsyncVFX(Transform t, AnimationClip vfx)
    {
        FloatingVFX floating = _poolVFX.Get();
        floating.Setup(t.transform, vfx);
        try
        {
            await floating.WaitForHitFrame();   // chờ theo thời lượng thật
        }
        finally
        {
            _poolVFX.Release(floating);   // luôn trả về pool, kể cả khi bị hủy/lỗi
        }
    }
    public async Task PlayAsyncFloatText(Transform t, string dialogue)
    {
        FloatingText floating = _poolText.Get();
        floating.Setup(t.transform, dialogue);
        try
        {
            await floating.WaitForHitFrame();   // chờ theo thời lượng thật
        }
        finally
        {
            _poolText.Release(floating);   // luôn trả về pool, kể cả khi bị hủy/lỗi
        }
    }

    public async Task<FloatingItem> PlayAsyncProjectile(Transform a = null, Transform t = null, SOItem item = null)
    {
        FloatingItem floating = _poolItem.Get();
        floating.Setup(a, t, item);
        await floating.WaitForHitFrame();   // chờ theo thời lượng thật
        return floating;
    }
    public void ReleaseItem(FloatingItem item) => _poolItem.Release(item);
}