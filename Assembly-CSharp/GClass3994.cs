using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.Quests;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020015CF RID: 5583
public class GClass3994 : AbstractQuestClass<GClass3994>
{
	// Token: 0x17001B08 RID: 6920
	// (get) Token: 0x0600B09C RID: 45212 RVA: 0x00515268 File Offset: 0x00513468
	// (set) Token: 0x0600B09D RID: 45213 RVA: 0x005152C8 File Offset: 0x005134C8
	[JsonIgnore]
	public bool IsCompletionViewed
	{
		get
		{
			bool value = this.Nullable_0.GetValueOrDefault();
			if (this.Nullable_0 == null)
			{
				value = PlayerPrefHelperClass.GetBool(string.Format("prestige_complete_{0}_isViewed", this.Template.Id), false);
				this.Nullable_0 = new bool?(value);
			}
			return this.Nullable_0.Value;
		}
		set
		{
			bool? nullable_ = this.Nullable_0;
			if (nullable_.GetValueOrDefault() == value & nullable_ != null)
			{
				return;
			}
			this.Nullable_0 = new bool?(value);
			PlayerPrefHelperClass.SetBool(string.Format("prestige_complete_{0}_isViewed", this.Template.Id), this.Nullable_0.GetValueOrDefault());
		}
	}

	// Token: 0x17001B09 RID: 6921
	// (get) Token: 0x0600B09E RID: 45214 RVA: 0x001ED8A2 File Offset: 0x001EBAA2
	public override bool ReadyToFail
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17001B0A RID: 6922
	// (get) Token: 0x0600B09F RID: 45215 RVA: 0x001ED8A5 File Offset: 0x001EBAA5
	public override bool InstantComplete
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17001B0B RID: 6923
	// (get) Token: 0x0600B0A0 RID: 45216 RVA: 0x001ED8A8 File Offset: 0x001EBAA8
	public override IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> StatusTransition
	{
		get
		{
			return GClass3994.IreadOnlyDictionary_0;
		}
	}

	// Token: 0x17001B0C RID: 6924
	// (get) Token: 0x0600B0A1 RID: 45217 RVA: 0x001ED8AF File Offset: 0x001EBAAF
	public override ConditionsDict Conditions { get; }

	// Token: 0x17001B0D RID: 6925
	// (get) Token: 0x0600B0A2 RID: 45218 RVA: 0x001ED8B7 File Offset: 0x001EBAB7
	public override ETaskPlayerSide PlayerSide
	{
		get
		{
			return ETaskPlayerSide.Pmc;
		}
	}

	// Token: 0x17001B0E RID: 6926
	// (get) Token: 0x0600B0A3 RID: 45219 RVA: 0x001ED8BA File Offset: 0x001EBABA
	public override Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>> Rewards { get; }

	// Token: 0x17001B0F RID: 6927
	// (get) Token: 0x0600B0A4 RID: 45220 RVA: 0x001ED8C2 File Offset: 0x001EBAC2
	public override string Description
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x17001B10 RID: 6928
	// (get) Token: 0x0600B0A5 RID: 45221 RVA: 0x001ED8C9 File Offset: 0x001EBAC9
	public override Sprite Sprite
	{
		get
		{
			return null;
		}
	}

	// Token: 0x0600B0A6 RID: 45222 RVA: 0x0051532C File Offset: 0x0051352C
	public GClass3994(GClass2661 template, Dictionary<MongoID, TaskConditionCounterClass> conditionCounters, GClass2660 statusData = null) : base(template.Id, conditionCounters)
	{
		this.Template = template;
		GClass1631 gclass = new GClass1631();
		gclass.AddRange(this.Template.Conditions);
		this.Conditions = new ConditionsDict
		{
			{
				EQuestStatus.AvailableForFinish,
				gclass
			}
		};
		this.Rewards = new Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>>
		{
			{
				EQuestStatus.AvailableForFinish,
				this.Template.Rewards
			}
		};
		EQuestStatus status = (statusData != null) ? EQuestStatus.Success : EQuestStatus.Started;
		this.SetStatus(status, false, false);
		base.method_4();
	}

	// Token: 0x0600B0A7 RID: 45223 RVA: 0x001ED8CC File Offset: 0x001EBACC
	public override void SetStatus(EQuestStatus status, bool notify, bool fromServer)
	{
		if (base.QuestStatus == status)
		{
			return;
		}
		base.QuestStatus = status;
		base.method_0(this, notify);
	}

	// Token: 0x0600B0A8 RID: 45224 RVA: 0x005153B0 File Offset: 0x005135B0
	public override void CheckForStatusChange(EQuestStatus status, bool notify, bool fromServer, bool canFail, Action<GClass3994> onFailed = null, bool recursive = false)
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
		bool flag2 = this.Conditions[status].TestAll(this);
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

	// Token: 0x0600B0A9 RID: 45225 RVA: 0x001ED8E7 File Offset: 0x001EBAE7
	public override Task LoadSprite(GInterface221 session)
	{
		return Task.CompletedTask;
	}

	// Token: 0x17001B11 RID: 6929
	// (get) Token: 0x0600B0AA RID: 45226 RVA: 0x001ED8EE File Offset: 0x001EBAEE
	public override bool ServerOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04008F10 RID: 36624
	public readonly GClass2661 Template;

	// Token: 0x04008F11 RID: 36625
	[NonSerialized]
	public bool? Nullable_0;

	// Token: 0x04008F12 RID: 36626
	[NonSerialized]
	public const string String_1 = "prestige_complete_{0}_isViewed";

	// Token: 0x04008F13 RID: 36627
	[NonSerialized]
	public static IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> IreadOnlyDictionary_0 = new Dictionary<EQuestStatus, EQuestStatus[]>(GClass866<EQuestStatus>.EqualityComparer)
	{
		{
			EQuestStatus.Locked,
			new EQuestStatus[]
			{
				EQuestStatus.Started
			}
		},
		{
			EQuestStatus.Started,
			new EQuestStatus[]
			{
				EQuestStatus.AvailableForFinish
			}
		},
		{
			EQuestStatus.AvailableForFinish,
			new EQuestStatus[]
			{
				EQuestStatus.AvailableForFinish
			}
		},
		{
			EQuestStatus.Success,
			Array.Empty<EQuestStatus>()
		}
	};

	// Token: 0x04008F14 RID: 36628
	[CompilerGenerated]
	[NonSerialized]
	public ConditionsDict ConditionsDict_0;

	// Token: 0x04008F15 RID: 36629
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>> Dictionary_1;
}
