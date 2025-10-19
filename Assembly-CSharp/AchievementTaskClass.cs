using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.Quests;
using UnityEngine;

// Token: 0x0200219F RID: 8607
public class AchievementTaskClass : AbstractQuestClass<AchievementTaskClass>
{
	// Token: 0x17002C63 RID: 11363
	// (get) Token: 0x06010B70 RID: 68464 RVA: 0x0022DD2C File Offset: 0x0022BF2C
	public GClass4061 Template { get; }

	// Token: 0x17002C64 RID: 11364
	// (get) Token: 0x06010B71 RID: 68465 RVA: 0x0022DD34 File Offset: 0x0022BF34
	public AchievementDataClass StatusData { get; }

	// Token: 0x17002C65 RID: 11365
	// (get) Token: 0x06010B72 RID: 68466 RVA: 0x0022DD3C File Offset: 0x0022BF3C
	public override ConditionsDict Conditions
	{
		get
		{
			return this.Template.Conditions;
		}
	}

	// Token: 0x17002C66 RID: 11366
	// (get) Token: 0x06010B73 RID: 68467 RVA: 0x0022DD49 File Offset: 0x0022BF49
	public override IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> StatusTransition
	{
		get
		{
			return AchievementTaskClass.IreadOnlyDictionary_0;
		}
	}

	// Token: 0x17002C67 RID: 11367
	// (get) Token: 0x06010B74 RID: 68468 RVA: 0x00639C34 File Offset: 0x00637E34
	public override Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>> Rewards
	{
		get
		{
			Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>> result;
			if ((result = this.Dictionary_1) == null)
			{
				Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>> dictionary = new Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>>();
				dictionary.Add(EQuestStatus.Success, this.Template.Rewards);
				Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>> dictionary2 = dictionary;
				this.Dictionary_1 = dictionary;
				result = dictionary2;
			}
			return result;
		}
	}

	// Token: 0x17002C68 RID: 11368
	// (get) Token: 0x06010B75 RID: 68469 RVA: 0x0022DD50 File Offset: 0x0022BF50
	public override bool ReadyToFail
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17002C69 RID: 11369
	// (get) Token: 0x06010B76 RID: 68470 RVA: 0x0022DD53 File Offset: 0x0022BF53
	public override bool ServerOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17002C6A RID: 11370
	// (get) Token: 0x06010B77 RID: 68471 RVA: 0x0022DD56 File Offset: 0x0022BF56
	public override bool InstantComplete
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17002C6B RID: 11371
	// (get) Token: 0x06010B78 RID: 68472 RVA: 0x0022DD59 File Offset: 0x0022BF59
	public override ETaskPlayerSide PlayerSide
	{
		get
		{
			return this.Template.PlayerSide;
		}
	}

	// Token: 0x17002C6C RID: 11372
	// (get) Token: 0x06010B79 RID: 68473 RVA: 0x0022DD66 File Offset: 0x0022BF66
	public override string Description
	{
		get
		{
			return this.Template.Description;
		}
	}

	// Token: 0x17002C6D RID: 11373
	// (get) Token: 0x06010B7A RID: 68474 RVA: 0x0022DD73 File Offset: 0x0022BF73
	public override Sprite Sprite
	{
		get
		{
			return this.Template.Sprite;
		}
	}

	// Token: 0x06010B7B RID: 68475 RVA: 0x00639C6C File Offset: 0x00637E6C
	public AchievementTaskClass(GClass4061 template, AchievementDataClass statusData, Dictionary<MongoID, TaskConditionCounterClass> conditionCounters) : base(template.Id, conditionCounters)
	{
		this.Template = template;
		this.StatusData = statusData;
		base.QuestStatus = this.StatusData.Status;
		this.SetStatus(statusData.Status, true, true);
		base.method_4();
		base.ConditionCountersManager.LoadConditionCounters();
		base.CompletedConditions.Clear();
		base.method_5(EQuestStatus.Success);
	}

	// Token: 0x06010B7C RID: 68476 RVA: 0x0022DD80 File Offset: 0x0022BF80
	public override void SetStatus(EQuestStatus status, bool notify, bool fromServer)
	{
		if (base.QuestStatus == status)
		{
			return;
		}
		base.QuestStatus = status;
		this.StatusData.Status = status;
		if (status == EQuestStatus.Success)
		{
			this.StatusData.UnlockDate = EFTDateTimeClass.UtcNowUnixInt;
		}
		base.method_0(this, notify);
	}

	// Token: 0x06010B7D RID: 68477 RVA: 0x00639CD8 File Offset: 0x00637ED8
	public override void CheckForStatusChange(EQuestStatus status, bool notify, bool fromServer, bool canFail, Action<AchievementTaskClass> onFailed = null, bool recursive = false)
	{
		EQuestStatus[] currentStatusTransitions = this.CurrentStatusTransitions;
		if ((!currentStatusTransitions.Contains(status) && status != base.QuestStatus) || (status != EQuestStatus.Success && !this.Conditions.ContainsKey(status)))
		{
			return;
		}
		if (status == EQuestStatus.Success)
		{
			this.SetStatus(status, notify, fromServer);
			return;
		}
		bool flag = base.method_5(status);
		bool flag2 = (status != EQuestStatus.Fail) ? this.Conditions[status].TestAll(this) : this.Conditions[status].TestAny(this);
		if (flag && !flag2 && notify)
		{
			base.method_1(this);
		}
		if (flag2)
		{
			this.SetStatus(status, notify, fromServer);
			if (!recursive)
			{
				base.method_2(fromServer, canFail);
				return;
			}
		}
		else
		{
			if (status != base.QuestStatus)
			{
				return;
			}
			EQuestStatus equestStatus = base.QuestStatus;
			foreach (EQuestStatus equestStatus2 in currentStatusTransitions)
			{
				if (equestStatus2 < equestStatus)
				{
					equestStatus = equestStatus2;
				}
			}
			this.SetStatus(equestStatus, notify, fromServer);
		}
	}

	// Token: 0x06010B7E RID: 68478 RVA: 0x00639DBC File Offset: 0x00637FBC
	public override Task LoadSprite(GInterface221 session)
	{
		AchievementTaskClass.Struct1303 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.AchievementTaskClass = this;
		@struct.session = session;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<AchievementTaskClass.Struct1303>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B7F RID: 68479 RVA: 0x0022DDBB File Offset: 0x0022BFBB
	public void Reset()
	{
		this.SetStatus(EQuestStatus.Started, false, true);
		this.method_6();
	}

	// Token: 0x06010B80 RID: 68480 RVA: 0x00639E08 File Offset: 0x00638008
	public void method_6()
	{
		foreach (KeyValuePair<EQuestStatus, GClass1631> keyValuePair in this.Conditions)
		{
			EQuestStatus equestStatus;
			GClass1631 gclass;
			keyValuePair.Deconstruct(out equestStatus, out gclass);
			foreach (Condition condition in gclass)
			{
				ConditionCounterCreator conditionCounterCreator = condition as ConditionCounterCreator;
				if (conditionCounterCreator != null)
				{
					TaskConditionCounterClass counter = base.ConditionCountersManager.GetCounter(conditionCounterCreator.id);
					if (counter == null)
					{
						Debug.LogErrorFormat("Cant find counter for {0} {1}", new object[]
						{
							this,
							condition
						});
					}
					else
					{
						counter.Value = 0;
					}
				}
			}
		}
	}

	// Token: 0x0400CD09 RID: 52489
	[NonSerialized]
	public Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>> Dictionary_1;

	// Token: 0x0400CD0A RID: 52490
	[CompilerGenerated]
	[NonSerialized]
	public GClass4061 Gclass4061_0;

	// Token: 0x0400CD0B RID: 52491
	[CompilerGenerated]
	[NonSerialized]
	public AchievementDataClass AchievementDataClass;

	// Token: 0x0400CD0C RID: 52492
	[NonSerialized]
	public static IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> IreadOnlyDictionary_0 = new Dictionary<EQuestStatus, EQuestStatus[]>(GClass866<EQuestStatus>.EqualityComparer)
	{
		{
			EQuestStatus.Started,
			new EQuestStatus[]
			{
				EQuestStatus.Fail,
				EQuestStatus.AvailableForFinish
			}
		},
		{
			EQuestStatus.AvailableForFinish,
			new EQuestStatus[]
			{
				EQuestStatus.Success
			}
		},
		{
			EQuestStatus.Success,
			Array.Empty<EQuestStatus>()
		},
		{
			EQuestStatus.Fail,
			new EQuestStatus[]
			{
				EQuestStatus.Started
			}
		}
	};
}
