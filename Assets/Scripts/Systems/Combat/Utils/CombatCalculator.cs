using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class CombatCalculator
{
    public static float CalculateDamage(CombatSlotMonster attacker, CombatSlotMonster defender, SOSkill skill)
    {
        // float baseDamage = (attacker.ATK * skill.power) / defender.DEF;
        // float typeMultiplier = TypeChart.GetMultiplier(skill.element, defender.element);
        // float variance = Random.Range(0.9f, 1.1f);
        return Mathf.Max(1f, 10f);
    }
    public static bool IsValidTarget(CombatSlotMonster slot, TargetType targetType)
    {
        // Kiểm tra xem quái vật thuộc phe nào đối với người đang đi lượt
        bool isAlly = slot.IsPlayerMonster; // (Giả sử bạn có biến bool này trong Slot để phân biệt phe)
        bool isDead = slot.CurrentHP <= 0;

        switch (targetType)
        {
            case TargetType.Enemy:
            case TargetType.AllEnemies:
                // Mục tiêu phải là kẻ địch (không cùng phe với người đi lượt) và phải CÒN SỐNG
                return !isAlly && !isDead;

            case TargetType.Ally:
            case TargetType.AllAllies:
                // Mục tiêu phải là đồng đội (cùng phe) và phải CÒN SỐNG
                return isAlly;
            default:
                return false;
        }
    }
    public static async Task MoveAsync(Transform t, Vector3 a, Vector3 b, float dur = 1f)
    {
        float time = 0f;
        while (time < dur)
        {
            time += Time.deltaTime;
            float k = time / dur;
            Vector3 pos = Vector3.Lerp(a, b, k);
            pos.y += Mathf.Sin(k * Mathf.PI) * 3f;
            t.position = pos;
            await Task.Yield();
        }
        t.position = b;
    }
    public static BattleReward CalculateReward(IReadOnlyList<CombatSlotMonster> enemies, List<CombatSlotMonster> party)
    {
        var r = new BattleReward();
        var drops = new Dictionary<SOItem, int>();
        foreach (var e in enemies)
        {
            if (e.Status != MonsterStatus.Dead) continue;
            float baseExp = 30f; //ExpCalculator.Get(e.Level, e.KillerLevel)
            foreach (var p in party)
            {
                if (p.Status == MonsterStatus.Dead) continue;
                float rate = e.DameContributors.Contains(p.Monster.ID) ? 1f : 0.6f;
                int exp = Mathf.RoundToInt(baseExp * rate);

                r.expByMonsterId.TryGetValue(p.Monster.ID, out int current);  // không có key thì current = 0
                r.expByMonsterId[p.Monster.ID] = current + exp;
            }

            foreach (var it in e.Monster.ItemDropTable)
            {
                if (Random.value <= it.dropRate)
                {
                    drops.Add(it.item, Random.Range(it.minAmount, it.maxAmount + 1));
                }
            }
            foreach (var kv in drops)
            { 
                r.items.TryGetValue(kv.Key, out int current);
                r.items[kv.Key] = current + kv.Value;
            }
        }
        return r;
    }
}