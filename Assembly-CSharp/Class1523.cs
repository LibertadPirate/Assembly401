using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;

// Token: 0x0200122F RID: 4655
public abstract class Class1523
{
	// Token: 0x17001627 RID: 5671
	// (get) Token: 0x060092E0 RID: 37600 RVA: 0x001DA602 File Offset: 0x001D8802
	// (set) Token: 0x060092E1 RID: 37601 RVA: 0x001DA609 File Offset: 0x001D8809
	public static bool ReadyToMatching { get; set; }

	// Token: 0x17001628 RID: 5672
	// (get) Token: 0x060092E2 RID: 37602 RVA: 0x001DA611 File Offset: 0x001D8811
	// (set) Token: 0x060092E3 RID: 37603 RVA: 0x001DA618 File Offset: 0x001D8818
	public static bool MatchingCanceledByPlayer { get; set; }

	// Token: 0x060092E4 RID: 37604 RVA: 0x004B5E2C File Offset: 0x004B402C
	public static Task<GClass1398> Execute(IBackEndSession session, RaidSettings raidSettings, string groupId, EMatchingType type, CancellationToken cancellationToken, MetricsEventsClass metricsEvents, int timeoutMinutes)
	{
		Class1523.Struct450 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass1398>.Create();
		@struct.session = session;
		@struct.raidSettings = raidSettings;
		@struct.groupId = groupId;
		@struct.type = type;
		@struct.cancellationToken = cancellationToken;
		@struct.metricsEvents = metricsEvents;
		@struct.timeoutMinutes = timeoutMinutes;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class1523.Struct450>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060092E5 RID: 37605 RVA: 0x004B5EA4 File Offset: 0x004B40A4
	public static Task<bool> smethod_0(int timeoutMinutes, Task gameJob)
	{
		Class1523.Struct451 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.timeoutMinutes = timeoutMinutes;
		@struct.gameJob = gameJob;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class1523.Struct451>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060092E6 RID: 37606 RVA: 0x004B5EF0 File Offset: 0x004B40F0
	public static Task smethod_1(IBackEndSession session, bool isPet)
	{
		Class1523.Struct449 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.session = session;
		@struct.isPet = isPet;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class1523.Struct449>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x04007A57 RID: 31319
	public const string MATCHING_TIMEOUT_ERROR = "matching/timeout";

	// Token: 0x04007A58 RID: 31320
	[CompilerGenerated]
	[NonSerialized]
	public static bool Bool_0;

	// Token: 0x04007A59 RID: 31321
	[CompilerGenerated]
	[NonSerialized]
	public static bool Bool_1;
}
