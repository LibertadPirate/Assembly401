using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using Newtonsoft.Json;

namespace EFT.Quests
{
	// Token: 0x0200213B RID: 8507
	public class ConditionCounterCreator : Condition
	{
		// Token: 0x17002BFE RID: 11262
		// (get) Token: 0x0601099B RID: 67995 RVA: 0x0022CB54 File Offset: 0x0022AD54
		// (set) Token: 0x0601099C RID: 67996 RVA: 0x0022CB5C File Offset: 0x0022AD5C
		[JsonIgnore]
		public GClass1631 Conditions { get; set; }

		// Token: 0x0601099D RID: 67997 RVA: 0x0022CB65 File Offset: 0x0022AD65
		[OnDeserialized]
		public void OnDeserializedMethod(StreamingContext context)
		{
			this.Conditions = this.TemplateConditions.Conditions;
		}

		// Token: 0x0601099E RID: 67998 RVA: 0x0022CB78 File Offset: 0x0022AD78
		public override List<object> IdentityFields()
		{
			List<object> list = base.IdentityFields();
			list.Add(base.id);
			return list;
		}

		// Token: 0x17002BFF RID: 11263
		// (get) Token: 0x0601099F RID: 67999 RVA: 0x0022CB91 File Offset: 0x0022AD91
		public override string FormattedDescription
		{
			get
			{
				if (!base.DynamicLocale)
				{
					return base.FormattedDescription;
				}
				return this.LocalizeDescription();
			}
		}

		// Token: 0x060109A0 RID: 68000 RVA: 0x006333D0 File Offset: 0x006315D0
		public string LocalizeDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string id = string.Empty;
			RawQuestClass.EQuestType equestType = this.type;
			switch (equestType)
			{
			case RawQuestClass.EQuestType.PickUp:
				id = "QuestCondition/PickUp";
				goto IL_61;
			case RawQuestClass.EQuestType.Elimination:
				id = "QuestCondition/Elimination";
				goto IL_61;
			case RawQuestClass.EQuestType.Discover:
				break;
			case RawQuestClass.EQuestType.Completion:
				id = "QuestCondition/SurviveOnLocation";
				goto IL_61;
			default:
				if (equestType == RawQuestClass.EQuestType.ArenaWinMatch)
				{
					id = "QuestCondition/ArenaWinMatch";
					goto IL_61;
				}
				if (equestType == RawQuestClass.EQuestType.ArenaWinRound)
				{
					id = "QuestCondition/ArenaWinRound";
					goto IL_61;
				}
				break;
			}
			throw new ArgumentOutOfRangeException();
			IL_61:
			stringBuilder.Append(id.Localized(null));
			stringBuilder.Replace("{resetOnConditionFailed{0}}", this.isResetOnConditionFailed ? string.Format("{resetOnConditionFailed{0}}".Localized(null), base.value) : string.Empty);
			stringBuilder.Replace("{resetOnSessionEnd}", this.resetOnSessionEnd ? "{resetOnSessionEnd}".Localized(null) : string.Empty);
			foreach (Condition condition in this.Conditions)
			{
				string oldValue;
				if (ConditionCounterCreator.LocalizationTypes.TryGetValue(condition.GetType(), out oldValue))
				{
					stringBuilder.Replace(oldValue, condition.FormattedDescription);
				}
			}
			foreach (string oldValue2 in ConditionCounterCreator.LocalizationTypes.Values)
			{
				stringBuilder.Replace(oldValue2, string.Empty);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060109A1 RID: 68001 RVA: 0x0022CBA8 File Offset: 0x0022ADA8
		public override string ToString()
		{
			string str = base.ToString();
			string str2 = " >> ";
			GClass1631 conditions = this.Conditions;
			return str + str2 + ((conditions != null) ? conditions.ToString() : null);
		}

		// Token: 0x0400CC03 RID: 52227
		[JsonProperty("counter")]
		public ConditionCounterCreator.ConditionCounterTemplate TemplateConditions;

		// Token: 0x0400CC05 RID: 52229
		public RawQuestClass.EQuestType type;

		// Token: 0x0400CC06 RID: 52230
		public bool doNotResetIfCounterCompleted;

		// Token: 0x0400CC07 RID: 52231
		public bool isResetOnConditionFailed;

		// Token: 0x0400CC08 RID: 52232
		[NonSerialized]
		public const string RESET_ON_CONDITION_FAILED_KEY = "{resetOnConditionFailed{0}}";

		// Token: 0x0400CC09 RID: 52233
		[NonSerialized]
		public const string RESET_ON_SESSION_END_KEY = "{resetOnSessionEnd}";

		// Token: 0x0400CC0A RID: 52234
		[NonSerialized]
		public static Dictionary<Type, string> LocalizationTypes = new Dictionary<Type, string>
		{
			{
				typeof(ConditionLocation),
				"{location}"
			},
			{
				typeof(ConditionTransitionLocation),
				"{location}"
			},
			{
				typeof(ConditionExitName),
				"{exitName}"
			},
			{
				typeof(ConditionKills),
				"{kill}"
			},
			{
				typeof(ConditionInZone),
				"{zone}"
			},
			{
				typeof(ConditionHasItem),
				"{hasItem}"
			},
			{
				typeof(ConditionFindItem),
				"{findItem}"
			},
			{
				typeof(ConditionEquipment),
				"{equipment}"
			},
			{
				typeof(ConditionArenaMatchPlace),
				"{matchPlace}"
			},
			{
				typeof(ConditionArenaRoundPlace),
				"{roundPlace}"
			},
			{
				typeof(ConditionArenaRoundCount),
				"{roundCount}"
			},
			{
				typeof(ConditionArenaPlayerInTeamPlace),
				"{playerInTeamPlace}"
			},
			{
				typeof(ConditionArenaPlayerAction),
				"{playerAction}"
			},
			{
				typeof(ConditionArenaRoundResult),
				"{roundResult}"
			},
			{
				typeof(ConditionArenaPlayerPreset),
				"{playerPreset}"
			},
			{
				typeof(ConditionArenaEnemyPreset),
				"{enemyPreset}"
			},
			{
				typeof(ConditionArenaDeathCount),
				"{deathCount}"
			}
		};

		// Token: 0x02003893 RID: 14483
		public class ConditionCounterTemplate
		{
			// Token: 0x04012488 RID: 74888
			[JsonProperty("conditions")]
			public GClass1631 Conditions;
		}
	}
}
