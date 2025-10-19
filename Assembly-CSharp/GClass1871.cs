using System;
using System.Collections.Generic;
using EFT.Quests;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x0200215A RID: 8538
public class GClass1871 : GClass1867<Condition, string>
{
	// Token: 0x060109F7 RID: 68087 RVA: 0x006345A0 File Offset: 0x006327A0
	public override string TypeToKey(Type serializedType)
	{
		if (!this.List_0.Contains(serializedType))
		{
			throw new Exception("Unknown json condition type: " + ((serializedType != null) ? serializedType.ToString() : null));
		}
		return serializedType.Name.ReplaceFirst("Condition", string.Empty);
	}

	// Token: 0x060109F8 RID: 68088 RVA: 0x006345F0 File Offset: 0x006327F0
	public override Type KeyToType(string serializedType)
	{
		string text = "Condition" + serializedType;
		foreach (Type type in this.List_0)
		{
			if (type.Name == text)
			{
				return type;
			}
		}
		throw new Exception("Unknown json condition type key: " + serializedType + ". TypeString: " + text);
	}

	// Token: 0x060109F9 RID: 68089 RVA: 0x00634674 File Offset: 0x00632874
	public override Condition Deserialize(JsonReader reader, Type objectType, JsonSerializer serializer)
	{
		if (this._props == null && this._parent == null)
		{
			this._props = JObject.FromObject(this.Dictionary_0);
			this._parent = this._props.Value<string>("conditionType");
		}
		return (Condition)this._props.ToObject(this.KeyToType(this._parent), serializer);
	}

	// Token: 0x060109FA RID: 68090 RVA: 0x0022CFA1 File Offset: 0x0022B1A1
	public override void Serialize(JsonWriter writer, object value, JsonSerializer serializer)
	{
		this._parent = this.TypeToKey(value.GetType());
		this._props = JToken.FromObject(value, serializer);
		serializer.Serialize(writer, this);
	}

	// Token: 0x0400CC3E RID: 52286
	[NonSerialized]
	public List<Type> List_0 = new List<Type>
	{
		typeof(ConditionArenaGameMode),
		typeof(ConditionArenaRankingMode),
		typeof(ConditionArenaEnemyPreset),
		typeof(ConditionArenaPlayerPreset),
		typeof(ConditionArenaPlayerAction),
		typeof(ConditionArenaRoundResult),
		typeof(ConditionArenaDeathCount),
		typeof(ConditionArenaRoundCount),
		typeof(ConditionArenaRoundPlace),
		typeof(ConditionArenaMatchPlace),
		typeof(ConditionArenaPlayerInTeamPlace),
		typeof(ConditionArenaRatingPointsCount),
		typeof(ConditionArenaBattlePassProgressionLevel),
		typeof(ConditionArenaBattlePassUnlockedItems),
		typeof(ConditionCounterCreator),
		typeof(ConditionQuest),
		typeof(ConditionAchievementUnlocked),
		typeof(ConditionSkill),
		typeof(ConditionTime),
		typeof(ConditionQuestTime),
		typeof(ConditionKills),
		typeof(ConditionLevel),
		typeof(ConditionPrestigeLevel),
		typeof(ConditionGlobalVariableValue),
		typeof(ConditionTraderStanding),
		typeof(ConditionLocation),
		typeof(ConditionExitName),
		typeof(ConditionExitStatus),
		typeof(ConditionTransitionLocation),
		typeof(ConditionShots),
		typeof(ConditionHealth),
		typeof(ConditionHandoverItem),
		typeof(ConditionFindItem),
		typeof(ConditionHasItem),
		typeof(ConditionTraderLoyalty),
		typeof(ConditionVisitPlace),
		typeof(ConditionStatistic),
		typeof(ConditionSellItemToTrader),
		typeof(ConditionLeaveItemAtLocation),
		typeof(ConditionCompleteCondition),
		typeof(ConditionExamineItem),
		typeof(ConditionPlaceBeacon),
		typeof(ConditionWeaponAssembly),
		typeof(ConditionUseItem),
		typeof(ConditionEquipment),
		typeof(ConditionHealthEffect),
		typeof(ConditionHealthBuff),
		typeof(ConditionInZone),
		typeof(ConditionHideoutArea),
		typeof(ConditionLaunchFlare),
		typeof(ConditionUnderArtilleryFire),
		typeof(ConditionBlock)
	};

	// Token: 0x0400CC3F RID: 52287
	[JsonExtensionData]
	[NonSerialized]
	public Dictionary<string, JToken> Dictionary_0 = new Dictionary<string, JToken>();
}
