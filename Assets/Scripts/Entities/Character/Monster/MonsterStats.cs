using System;
using System.Threading.Tasks;
using UnityEngine;

public abstract class MonsterStats : IHasHealth, IHasMana
{
    public SOMonster Monster;
    [SerializeField] private float _level = 1;
    [SerializeField] private float _currentExp = 0;
    [SerializeField] private float _currentHP;
    [SerializeField] private float _currentMP;
    [SerializeField] private float _currentSP;
    public float Level
    {
        get => _level;
        set { _level = Mathf.Clamp(value, 1, 99); OnLevelChanged?.Invoke(_level); }
    }
    public float CurrentHP
    {
        get => _currentHP;
        set { _currentHP = Mathf.Clamp(value, 0, MaxHP); OnHPChanged?.Invoke(_currentHP, MaxHP); }
    }
    public float CurrentMP
    {
        get => _currentMP;
        set { _currentMP = Mathf.Clamp(value, 0, MaxMP); OnMPChanged?.Invoke(_currentMP, MaxMP); }
    }
    public float CurrentExp
    {
        get => _currentExp;
        set { _currentExp = Mathf.Clamp(value, 0, MaxExp); OnExpChanged?.Invoke(_currentExp, MaxExp); }
    }
    public float MaxHP => _level * Monster.HPPerLV;
    public float MaxMP => _level * Monster.MPPerLV;
    public float MaxSP => 0;
    public float MaxExp = 200f;
    public float Speed => _level * Monster.SpeedPerLV;
    public event Action<float> OnLevelChanged;
    public event Action<float, float> OnHPChanged;
    public event Action<float, float> OnMPChanged;
    public event Action<float, float> OnExpChanged;
    // public void SetMonsterStats(MonsterData _monsterData)
    // {
    //     Monster = ManagerAssets.Instance.MonsterDB.GetById(_monsterData.ID);
    //     JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(_monsterData), this);
    // }
}