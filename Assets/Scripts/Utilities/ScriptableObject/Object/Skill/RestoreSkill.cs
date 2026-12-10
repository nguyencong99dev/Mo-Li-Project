// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using UnityEngine;

// // [CreateAssetMenu(fileName = "New Restore Skill", menuName = "Character/Skill/Restore")]
// // public class RestoreSkill : SOSkill
// // {
// //     public bool CanUse(MonsterStats target)
// //     {
// //         return _effects.Any();
// //     }
// //     public override void Use(CombatSlotMonster a, CombatSlotMonster t)
// //     {
// //         a.Stats.CastSkill(mpCost);
// //         var ctx = new SkillContext(a, t, this);
// //         foreach (var effect in _effects)
// //         {
// //             effect.payload.Apply(ctx);
// //         }
// //     }
// //     public override ICombatAction CombatActionType(CombatSlotMonster a)
// //     {
// //         PlayAnimationAction action = new(a, "CastSkill");
// //         return action;
// //     }
// // }