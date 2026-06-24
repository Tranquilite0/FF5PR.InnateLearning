using HarmonyLib;
using Last.Battle;
using Last.Data.Master;
using Last.Data.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FF5PR.InnateLearning.Patches
{
    public static class InnateLearningPatches
    {
        private const int LearnContentId = 340;
        private const int LearnAbilityId = 74;

        [HarmonyPatch(typeof(BattleController), nameof(BattleController.StartInBattle))]
        [HarmonyPostfix]
        static void StartInBattlePost()
        {
            var playerUnitData = BattlePlugManager.instance.GetPlayerUnits().ToManagedList();

            foreach (var playerUnit in playerUnitData) 
            {
                var ownedData = playerUnit.GetOwnedCharacterData();
                var ownedAbilities = ownedData.OwnedAbilityList.ToManaged();
                if(!ownedAbilities.Any(x => x.content.Id == LearnContentId))
                {
                    Plugin.Log.LogInfo($"Giving {ownedData.Name} the Learn ability.");

                    var learnContent = MasterManager.instance.GetData<Content>(LearnContentId);
                    var learnAbility = MasterManager.instance.GetData<Ability>(LearnAbilityId);
                    var learnOwnedAbility = new OwnedAbility(learnAbility, learnContent);
                    ownedData.OwnedAbilityList.Add(learnOwnedAbility);
                    
                }
                //var stringified = ownedAbilities.Select(x => $"{MessageManager.Instance.GetMessage(x.content.MesIdName)}({x.content.Id})({x.ability.Id})");
                //Plugin.Log.LogInfo($"{ownedData.Name} Owned Abilities: {string.Join(", ", stringified)}");
            }
        }

    }
}
