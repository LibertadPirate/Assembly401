using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using EFT.Quests;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x020013B1 RID: 5041
	[Serializable]
	public abstract class HideoutCustomizationOffer : IConditional
	{
		// Token: 0x170017C7 RID: 6087
		// (get) Token: 0x0600A132 RID: 41266 RVA: 0x001E3383 File Offset: 0x001E1583
		// (set) Token: 0x0600A133 RID: 41267 RVA: 0x001E338B File Offset: 0x001E158B
		[JsonProperty("id")]
		public string Id { get; set; }

		// Token: 0x170017C8 RID: 6088
		// (get) Token: 0x0600A134 RID: 41268 RVA: 0x001E3394 File Offset: 0x001E1594
		// (set) Token: 0x0600A135 RID: 41269 RVA: 0x001E339C File Offset: 0x001E159C
		public ConditionsDict Conditions { get; set; }

		// Token: 0x170017C9 RID: 6089
		// (get) Token: 0x0600A136 RID: 41270 RVA: 0x001E33A5 File Offset: 0x001E15A5
		public ConditionCounterManager ConditionCountersManager { get; }

		// Token: 0x170017CA RID: 6090
		// (get) Token: 0x0600A137 RID: 41271 RVA: 0x001E33AD File Offset: 0x001E15AD
		// (set) Token: 0x0600A138 RID: 41272 RVA: 0x001E33B5 File Offset: 0x001E15B5
		public Dictionary<Condition, ConditionProgressChecker> ProgressCheckers { get; set; }

		// Token: 0x170017CB RID: 6091
		// (get) Token: 0x0600A139 RID: 41273 RVA: 0x001E33BE File Offset: 0x001E15BE
		public HashSet<MongoID> CompletedConditions { get; } = new HashSet<MongoID>();

		// Token: 0x170017CC RID: 6092
		// (get) Token: 0x0600A13A RID: 41274 RVA: 0x001E33C6 File Offset: 0x001E15C6
		// (set) Token: 0x0600A13B RID: 41275 RVA: 0x001E33CE File Offset: 0x001E15CE
		public EQuestStatus QuestStatus { get; set; } = EQuestStatus.Started;

		// Token: 0x170017CD RID: 6093
		// (get) Token: 0x0600A13C RID: 41276 RVA: 0x001E33D7 File Offset: 0x001E15D7
		public EQuestStatus[] CurrentStatusTransitions { get; } = new EQuestStatus[]
		{
			EQuestStatus.AvailableForFinish
		};

		// Token: 0x170017CE RID: 6094
		// (get) Token: 0x0600A13D RID: 41277 RVA: 0x001E33DF File Offset: 0x001E15DF
		public ETaskPlayerSide PlayerSide { get; } = 7;

		// Token: 0x170017CF RID: 6095
		// (get) Token: 0x0600A13E RID: 41278 RVA: 0x001E33E7 File Offset: 0x001E15E7
		[JsonIgnore]
		public string Title
		{
			get
			{
				return (this.Id + " name").Localized(null);
			}
		}

		// Token: 0x170017D0 RID: 6096
		// (get) Token: 0x0600A13F RID: 41279 RVA: 0x001E33FF File Offset: 0x001E15FF
		[JsonIgnore]
		public string Description
		{
			get
			{
				return (this.Id + " description").Localized(null);
			}
		}

		// Token: 0x0600A140 RID: 41280 RVA: 0x001E3417 File Offset: 0x001E1617
		public void SetStatus(EQuestStatus status, bool notify, bool fromServer)
		{
			this.QuestStatus = status;
		}

		// Token: 0x0600A141 RID: 41281 RVA: 0x004E43F0 File Offset: 0x004E25F0
		public void CheckForStatusChange(bool fromServer, bool canFail)
		{
			this.UpdateCompletedConditions(EQuestStatus.Success);
			this.SetStatus(this.ConditionCollection.TestAll(this) ? EQuestStatus.Success : EQuestStatus.Started, false, false);
		}

		// Token: 0x0600A142 RID: 41282 RVA: 0x004E4420 File Offset: 0x004E2620
		public void UpdateCompletedConditions(EQuestStatus status)
		{
			if (!this.Conditions.IsNullOrEmpty<KeyValuePair<EQuestStatus, GClass1631>>() && this.Conditions.ContainsKey(status))
			{
				foreach (Condition condition in this.Conditions[status].GetCompletedConditionTemplates(this).ToList<Condition>())
				{
					this.CompletedConditions.Add(condition.id);
				}
				return;
			}
		}

		// Token: 0x0600A143 RID: 41283 RVA: 0x001E3420 File Offset: 0x001E1620
		public bool CheckVisibilityStatus(Condition condition)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600A144 RID: 41284 RVA: 0x004E44AC File Offset: 0x004E26AC
		public void DisconnectConditions()
		{
			if (this.Conditions.IsNullOrEmpty<KeyValuePair<EQuestStatus, GClass1631>>())
			{
				return;
			}
			foreach (KeyValuePair<EQuestStatus, GClass1631> keyValuePair in this.Conditions)
			{
				foreach (Condition key in keyValuePair.Value)
				{
					this.ProgressCheckers[key].Disconnect();
				}
			}
		}

		// Token: 0x0600A145 RID: 41285 RVA: 0x004E4550 File Offset: 0x004E2750
		[OnDeserialized]
		public void method_0(StreamingContext context)
		{
			if (!this.ConditionCollection.IsNullOrEmpty<Condition>())
			{
				this.Conditions = new ConditionsDict
				{
					{
						EQuestStatus.AvailableForFinish,
						this.ConditionCollection
					}
				};
				this.ProgressCheckers = new Dictionary<Condition, ConditionProgressChecker>();
				GClass4048.CreateProgressCheckers(this.Conditions, this.ProgressCheckers);
			}
		}

		// Token: 0x0600A146 RID: 41286 RVA: 0x001E3427 File Offset: 0x001E1627
		public HideoutCustomizationOffer()
		{
		}

		// Token: 0x0400838A RID: 33674
		[JsonProperty("type")]
		public EHideoutCustomizationType Type;

		// Token: 0x0400838B RID: 33675
		[JsonProperty("systemName")]
		public string SystemName;

		// Token: 0x0400838C RID: 33676
		[JsonProperty("conditions")]
		public GClass1631 ConditionCollection;
	}
}
