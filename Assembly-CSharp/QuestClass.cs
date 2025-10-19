using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.Quests;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x0200217D RID: 8573
public class QuestClass : AbstractQuestClass<QuestClass>
{
	// Token: 0x17002C2D RID: 11309
	// (get) Token: 0x06010A83 RID: 68227 RVA: 0x0022D35A File Offset: 0x0022B55A
	public override IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> StatusTransition
	{
		get
		{
			return QuestClass.IreadOnlyDictionary_0;
		}
	}

	// Token: 0x17002C2E RID: 11310
	// (get) Token: 0x06010A84 RID: 68228 RVA: 0x0022D361 File Offset: 0x0022B561
	// (set) Token: 0x06010A85 RID: 68229 RVA: 0x0022D369 File Offset: 0x0022B569
	public int StartTime { get; set; }

	// Token: 0x17002C2F RID: 11311
	// (get) Token: 0x06010A86 RID: 68230 RVA: 0x0022D372 File Offset: 0x0022B572
	public override Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>> Rewards
	{
		get
		{
			return this.Template.Rewards;
		}
	}

	// Token: 0x17002C30 RID: 11312
	// (get) Token: 0x06010A87 RID: 68231 RVA: 0x0063765C File Offset: 0x0063585C
	public IEnumerable<Condition> NecessaryConditions
	{
		get
		{
			return this.Conditions[EQuestStatus.AvailableForFinish].Where(new Func<Condition, bool>(this.CheckVisibilityStatus)).Where(new Func<Condition, bool>(QuestClass.Class3598.class3598_0.method_0));
		}
	}

	// Token: 0x17002C31 RID: 11313
	// (get) Token: 0x06010A88 RID: 68232 RVA: 0x0022D37F File Offset: 0x0022B57F
	public override ETaskPlayerSide PlayerSide
	{
		get
		{
			return this.RawQuestClass.GetPlayerSide();
		}
	}

	// Token: 0x17002C32 RID: 11314
	// (get) Token: 0x06010A89 RID: 68233 RVA: 0x0022D38C File Offset: 0x0022B58C
	public override string Description
	{
		get
		{
			return this.Template.Description;
		}
	}

	// Token: 0x17002C33 RID: 11315
	// (get) Token: 0x06010A8A RID: 68234 RVA: 0x0022D399 File Offset: 0x0022B599
	public override Sprite Sprite
	{
		get
		{
			return this.Template.Sprite;
		}
	}

	// Token: 0x17002C34 RID: 11316
	// (get) Token: 0x06010A8B RID: 68235 RVA: 0x0022D3A6 File Offset: 0x0022B5A6
	// (set) Token: 0x06010A8C RID: 68236 RVA: 0x0022D3AE File Offset: 0x0022B5AE
	public RawQuestClass Template
	{
		get
		{
			return this.RawQuestClass;
		}
		set
		{
			this.RawQuestClass = value;
			base.method_4();
			base.ConditionCountersManager.LoadConditionCounters();
		}
	}

	// Token: 0x17002C35 RID: 11317
	// (get) Token: 0x06010A8D RID: 68237 RVA: 0x006376AC File Offset: 0x006358AC
	[TupleElementNames(new string[]
	{
		"absolute",
		"current"
	})]
	public ValueTuple<double, double> Progress
	{
		[return: TupleElementNames(new string[]
		{
			"absolute",
			"current"
		})]
		get
		{
			double num = 0.0;
			double num2 = 0.0;
			foreach (Condition condition in this.NecessaryConditions)
			{
				bool flag = base.IsConditionDone(condition);
				ConditionProgressChecker conditionProgressChecker = base.ProgressCheckers[condition];
				float value = condition.value;
				num2 += (double)value;
				num += (flag ? ((double)value) : (conditionProgressChecker.HasGetter() ? Math.Min((double)value, conditionProgressChecker.CurrentValue) : 0.0));
			}
			return new ValueTuple<double, double>(num2, num);
		}
	}

	// Token: 0x17002C36 RID: 11318
	// (get) Token: 0x06010A8E RID: 68238 RVA: 0x00637764 File Offset: 0x00635964
	public bool IsChangeAllowed
	{
		get
		{
			EQuestStatus questStatus = base.QuestStatus;
			bool flag = questStatus == EQuestStatus.Locked || questStatus == EQuestStatus.FailRestartable || questStatus == EQuestStatus.MarkedAsFailed || questStatus == EQuestStatus.Success || questStatus == EQuestStatus.Fail || questStatus == EQuestStatus.Expired;
			bool flag2 = !(this is GClass3996);
			return !flag && !flag2;
		}
	}

	// Token: 0x17002C37 RID: 11319
	// (get) Token: 0x06010A8F RID: 68239 RVA: 0x0022D3C8 File Offset: 0x0022B5C8
	public override bool ReadyToFail
	{
		get
		{
			return base.QuestStatus == EQuestStatus.Fail || base.QuestStatus == EQuestStatus.FailRestartable || base.QuestStatus == EQuestStatus.MarkedAsFailed;
		}
	}

	// Token: 0x17002C38 RID: 11320
	// (get) Token: 0x06010A90 RID: 68240 RVA: 0x0022D3E7 File Offset: 0x0022B5E7
	public override bool ServerOnly
	{
		get
		{
			return this.Template.ServerOnly;
		}
	}

	// Token: 0x17002C39 RID: 11321
	// (get) Token: 0x06010A91 RID: 68241 RVA: 0x0022D3F4 File Offset: 0x0022B5F4
	public override bool InstantComplete
	{
		get
		{
			return this.Template.InstantComplete;
		}
	}

	// Token: 0x17002C3A RID: 11322
	// (get) Token: 0x06010A92 RID: 68242 RVA: 0x006377A8 File Offset: 0x006359A8
	public int FailTime
	{
		get
		{
			ConditionQuestTime conditionQuestTime = base.method_3<ConditionQuestTime>(EQuestStatus.Fail);
			if (conditionQuestTime == null)
			{
				return 0;
			}
			double value = (double)conditionQuestTime.value;
			double currentValue = base.ProgressCheckers[conditionQuestTime].CurrentValue;
			return (int)(value - currentValue);
		}
	}

	// Token: 0x17002C3B RID: 11323
	// (get) Token: 0x06010A93 RID: 68243 RVA: 0x0022D401 File Offset: 0x0022B601
	public virtual EQuestIconType IconType
	{
		get
		{
			return (EQuestIconType)this.Template.QuestType;
		}
	}

	// Token: 0x17002C3C RID: 11324
	// (get) Token: 0x06010A94 RID: 68244 RVA: 0x0022D40E File Offset: 0x0022B60E
	public virtual string QuestTypeName
	{
		get
		{
			return this.Template.QuestType.ToStringNoBox<RawQuestClass.EQuestType>();
		}
	}

	// Token: 0x17002C3D RID: 11325
	// (get) Token: 0x06010A95 RID: 68245 RVA: 0x0022D420 File Offset: 0x0022B620
	// (set) Token: 0x06010A96 RID: 68246 RVA: 0x0022D428 File Offset: 0x0022B628
	public bool IsVisible { get; set; }

	// Token: 0x17002C3E RID: 11326
	// (get) Token: 0x06010A97 RID: 68247 RVA: 0x0022D431 File Offset: 0x0022B631
	public Task<bool> IsVisibleTask { get; }

	// Token: 0x17002C3F RID: 11327
	// (get) Token: 0x06010A98 RID: 68248 RVA: 0x0022D439 File Offset: 0x0022B639
	public override ConditionsDict Conditions
	{
		get
		{
			return this.RawQuestClass.Conditions;
		}
	}

	// Token: 0x17002C40 RID: 11328
	// (get) Token: 0x06010A99 RID: 68249 RVA: 0x0022D446 File Offset: 0x0022B646
	// (set) Token: 0x06010A9A RID: 68250 RVA: 0x0022D44E File Offset: 0x0022B64E
	public bool StatusHasBeenChangedInPveOffline { get; set; }

	// Token: 0x17002C41 RID: 11329
	// (get) Token: 0x06010A9B RID: 68251 RVA: 0x0022D457 File Offset: 0x0022B657
	// (set) Token: 0x06010A9C RID: 68252 RVA: 0x006377E0 File Offset: 0x006359E0
	[JsonIgnore]
	public bool IsViewed
	{
		get
		{
			if (this.Nullable_0 == null)
			{
				this.Nullable_0 = new bool?(PlayerPrefHelperClass.GetBool(string.Format("quest_{0}_isViewed", this.Template.Id), false));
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
			PlayerPrefHelperClass.SetBool(string.Format("quest_{0}_isViewed", this.Template.Id), this.Nullable_0.GetValueOrDefault());
		}
	}

	// Token: 0x06010A9D RID: 68253 RVA: 0x0063783C File Offset: 0x00635A3C
	public QuestClass(RawQuestClass template, QuestDataClass statusData, Dictionary<MongoID, TaskConditionCounterClass> conditionCounters, bool fromServer) : base(template.Id, conditionCounters)
	{
		this.Template = template;
		this.QuestDataClass = statusData;
		this.QuestDataClass.Template = this.Template;
		base.QuestStatus = this.QuestDataClass.Status;
		this.StartTime = this.QuestDataClass.StartTime;
		this.StatusStartTimestamps = this.QuestDataClass.StatusStartTimestamps;
		base.CompletedConditions = this.QuestDataClass.CompletedConditions;
		this.SetStatus(this.QuestDataClass.Status, true, fromServer);
		this.IsVisibleTask = this.method_6();
		this.IsVisibleTask.HandleExceptions();
	}

	// Token: 0x06010A9E RID: 68254 RVA: 0x006378E4 File Offset: 0x00635AE4
	public Task<bool> method_6()
	{
		QuestClass.Struct1285 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.QuestClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<QuestClass.Struct1285>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010A9F RID: 68255 RVA: 0x00637928 File Offset: 0x00635B28
	public bool method_7(QuestDataClass questStatusData)
	{
		return this.method_8(questStatusData).TotalMilliseconds <= 0.0;
	}

	// Token: 0x06010AA0 RID: 68256 RVA: 0x00637954 File Offset: 0x00635B54
	public TimeSpan method_8(QuestDataClass questStatusData)
	{
		if (questStatusData.AvailableAfter.Equals(0))
		{
			return TimeSpan.Zero;
		}
		if (!questStatusData.Status.Equals(EQuestStatus.AvailableAfter))
		{
			return TimeSpan.Zero;
		}
		return EFTDateTimeClass.UniversalDateTimeFromUnixTime((double)questStatusData.AvailableAfter) - EFTDateTimeClass.UtcNow;
	}

	// Token: 0x06010AA1 RID: 68257 RVA: 0x006379AC File Offset: 0x00635BAC
	public override void CheckForStatusChange(EQuestStatus status, bool notify, bool fromServer, bool canFail, Action<QuestClass> onFailed = null, bool recursive = false)
	{
		EQuestStatus[] currentStatusTransitions = this.CurrentStatusTransitions;
		if ((!currentStatusTransitions.Contains(status) && status != base.QuestStatus) || !this.Conditions.ContainsKey(status))
		{
			return;
		}
		bool flag = (status != EQuestStatus.Fail) ? this.Template.Conditions[status].TestAll(this) : this.Template.Conditions[status].TestAny(this);
		if (base.method_5(status) && !flag && notify)
		{
			base.method_1(this);
		}
		if (flag)
		{
			this.SetStatus(status, notify, fromServer);
			if (canFail && !fromServer && (status == EQuestStatus.Fail || status == EQuestStatus.FailRestartable) && onFailed != null)
			{
				onFailed(this);
			}
			base.method_2(fromServer, canFail);
			return;
		}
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

	// Token: 0x06010AA2 RID: 68258 RVA: 0x0022D497 File Offset: 0x0022B697
	public override bool IsDone()
	{
		return base.QuestStatus == EQuestStatus.Success || base.QuestStatus == EQuestStatus.AvailableForFinish;
	}

	// Token: 0x06010AA3 RID: 68259 RVA: 0x00637AA0 File Offset: 0x00635CA0
	public sealed override void SetStatus(EQuestStatus status, bool notify, bool fromServer)
	{
		if (status == EQuestStatus.Fail && this.Template.Restartable)
		{
			status = EQuestStatus.FailRestartable;
		}
		if (base.QuestStatus == status)
		{
			return;
		}
		if (fromServer)
		{
			if (status == EQuestStatus.Fail || status == EQuestStatus.FailRestartable)
			{
				status = EQuestStatus.MarkedAsFailed;
			}
		}
		else if (status == EQuestStatus.MarkedAsFailed)
		{
			status = (this.Template.Restartable ? EQuestStatus.FailRestartable : EQuestStatus.Fail);
		}
		if (!this.StatusStartTimestamps.ContainsKey(status))
		{
			this.StatusStartTimestamps[status] = EFTDateTimeClass.UtcNowUnix;
		}
		base.QuestStatus = status;
		this.QuestDataClass.Status = status;
		this.StatusHasBeenChangedInPveOffline = true;
		if (base.QuestStatus == EQuestStatus.Started)
		{
			this.StartTime = (int)this.StatusStartTimestamps[status];
		}
		base.method_0(this, notify);
	}

	// Token: 0x06010AA4 RID: 68260 RVA: 0x00637B58 File Offset: 0x00635D58
	public override Task LoadSprite(GInterface221 session)
	{
		QuestClass.Struct1286 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.QuestClass = this;
		@struct.session = session;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<QuestClass.Struct1286>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010AA5 RID: 68261 RVA: 0x00637BA4 File Offset: 0x00635DA4
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"Quest: ",
			((this.Template != null) ? this.Template.Name : "").ParseLocalization(),
			" (",
			base.Id,
			")"
		});
	}

	// Token: 0x0400CC70 RID: 52336
	[NonSerialized]
	public static IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> IreadOnlyDictionary_0 = new Dictionary<EQuestStatus, EQuestStatus[]>(GClass866<EQuestStatus>.EqualityComparer)
	{
		{
			EQuestStatus.Locked,
			new EQuestStatus[]
			{
				EQuestStatus.AvailableForStart
			}
		},
		{
			EQuestStatus.AvailableForStart,
			new EQuestStatus[]
			{
				EQuestStatus.Locked,
				EQuestStatus.Started
			}
		},
		{
			EQuestStatus.Started,
			new EQuestStatus[]
			{
				EQuestStatus.AvailableForFinish,
				EQuestStatus.Fail
			}
		},
		{
			EQuestStatus.AvailableForFinish,
			new EQuestStatus[]
			{
				EQuestStatus.Success,
				EQuestStatus.Fail
			}
		},
		{
			EQuestStatus.Success,
			Array.Empty<EQuestStatus>()
		},
		{
			EQuestStatus.Fail,
			Array.Empty<EQuestStatus>()
		},
		{
			EQuestStatus.FailRestartable,
			new EQuestStatus[]
			{
				EQuestStatus.Started
			}
		},
		{
			EQuestStatus.MarkedAsFailed,
			Array.Empty<EQuestStatus>()
		},
		{
			EQuestStatus.Expired,
			Array.Empty<EQuestStatus>()
		},
		{
			EQuestStatus.AvailableAfter,
			Array.Empty<EQuestStatus>()
		}
	};

	// Token: 0x0400CC71 RID: 52337
	public readonly Dictionary<EQuestStatus, double> StatusStartTimestamps;

	// Token: 0x0400CC72 RID: 52338
	[NonSerialized]
	public QuestDataClass QuestDataClass;

	// Token: 0x0400CC73 RID: 52339
	[NonSerialized]
	public RawQuestClass RawQuestClass;

	// Token: 0x0400CC74 RID: 52340
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400CC75 RID: 52341
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400CC76 RID: 52342
	[CompilerGenerated]
	[NonSerialized]
	public Task<bool> Task_0;

	// Token: 0x0400CC77 RID: 52343
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400CC78 RID: 52344
	[NonSerialized]
	public bool? Nullable_0;

	// Token: 0x0400CC79 RID: 52345
	[NonSerialized]
	public const string String_1 = "quest_{0}_isViewed";

	// Token: 0x020038C0 RID: 14528
	[CompilerGenerated]
	[Serializable]
	public class Class3598
	{
		// Token: 0x06015925 RID: 88357 RVA: 0x00262EE2 File Offset: 0x002610E2
		public bool method_0(Condition x)
		{
			return x.IsNecessary;
		}

		// Token: 0x0401252B RID: 75051
		public static readonly QuestClass.Class3598 class3598_0 = new QuestClass.Class3598();

		// Token: 0x0401252C RID: 75052
		public static Func<Condition, bool> func_0;
	}
}
