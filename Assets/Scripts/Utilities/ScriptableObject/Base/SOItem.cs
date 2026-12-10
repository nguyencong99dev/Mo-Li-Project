using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Consumable Item", menuName = "Game/Item")]
public class SOItem : ScriptableObject
{
    public string itemId;
    public string itemName;
    [TextArea] public string description;
    public Sprite image;
    public ItemType type;
    public int maxStack = 64;
    public bool isUnique; 
    public bool isDiscardable;
    public bool isSellable;
    public int buyPrice;
    public int sellPrice;
    public bool isTradeable;
    public UsageContext usableIn;   // enum flag: Battle, Overworld, Both
    public TargetType targetType;   // Self, SingleAlly, AllAllies, SingleEnemy...
    public RuntimeAnimatorController animatorController;
    [SerializeReference] public List<EffectContext> _effects;
    [ContextMenu("Add Attack Payload")]
    public void AddAttackPayload()
    {
        _effects.Add(new EffectContext { payload = new DamagePayload() });
    }
    [ContextMenu("Add Restore Payload")]
    public void AddRestorePayload()
    {
        _effects.Add(new EffectContext { payload = new RestorePayload() });
    }
    [ContextMenu("Add Bleeding Payload")]
    public void AddDpsPayload()
    {
        _effects.Add(new EffectContext { payload = new DPTPayload() });
    }
    [ContextMenu("Add Tamming Payload")]
    public void AddTammingPayload()
    {
        _effects.Add(new EffectContext { payload = new TammingPayload() });
    }
}
