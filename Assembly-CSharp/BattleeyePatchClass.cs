using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using BattlEye;

// Token: 0x02001227 RID: 4647
public class BattleeyePatchClass : IBattlEyeClientRequestHandler
{
	// Token: 0x1700161C RID: 5660
	// (get) Token: 0x0600923C RID: 37436 RVA: 0x001D9E20 File Offset: 0x001D8020
	// (set) Token: 0x0600923D RID: 37437 RVA: 0x001D9E28 File Offset: 0x001D8028
	public bool Succeed { get; set; }

	// Token: 0x1700161D RID: 5661
	// (get) Token: 0x0600923E RID: 37438 RVA: 0x001D9E31 File Offset: 0x001D8031
	// (set) Token: 0x0600923F RID: 37439 RVA: 0x001D9E39 File Offset: 0x001D8039
	public string Error { get; set; }

	// Token: 0x06009240 RID: 37440 RVA: 0x004B4060 File Offset: 0x004B2260
	public Task RunValidation(BEClient.LogDelegate logDelegate, BEClient.IsLogLevelEnabledDelegate isLogLevelEnabledDelegate)
	{
		BattleeyePatchClass.Struct417 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BattleeyePatchClass = this;
		@struct.logDelegate = logDelegate;
		@struct.isLogLevelEnabledDelegate = isLogLevelEnabledDelegate;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BattleeyePatchClass.Struct417>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009241 RID: 37441 RVA: 0x001D9E42 File Offset: 0x001D8042
	public void OnRequestRestart(BEClient.ERestartReason reason)
	{
		this.Nullable_0 = new BEClient.ERestartReason?(reason);
	}

	// Token: 0x06009242 RID: 37442 RVA: 0x001D9E50 File Offset: 0x001D8050
	public void OnSendPacket(byte[] bePacket)
	{
	}

	// Token: 0x04007A1C RID: 31260
	[NonSerialized]
	public const int Int_0 = 10;

	// Token: 0x04007A1D RID: 31261
	[NonSerialized]
	public BEClient.ERestartReason? Nullable_0;

	// Token: 0x04007A1E RID: 31262
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04007A1F RID: 31263
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
