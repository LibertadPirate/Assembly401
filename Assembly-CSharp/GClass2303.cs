using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.UI;
using UnityEngine;

// Token: 0x02001226 RID: 4646
public class GClass2303
{
	// Token: 0x06009232 RID: 37426 RVA: 0x004B3E30 File Offset: 0x004B2030
	public void Start()
	{
		CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
		if (cancellationTokenSource_ != null && !cancellationTokenSource_.IsCancellationRequested)
		{
			Debug.LogError("AFKMonitor is already running.");
			return;
		}
		this.Float_0 = Singleton<GClass1706>.Instance.AFKTimeoutSeconds;
		if (!this.Float_0.Positive())
		{
			Debug.LogError("WARNING! AFK timeout is not set.");
			return;
		}
		this.method_0().HandleExceptions();
	}

	// Token: 0x06009233 RID: 37427 RVA: 0x004B3E94 File Offset: 0x004B2094
	public void Stop()
	{
		GClass3835 gclass3835_ = this.Gclass3835_0;
		if (gclass3835_ != null)
		{
			gclass3835_.CloseSilent();
		}
		CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
		if (cancellationTokenSource_ == null || cancellationTokenSource_.IsCancellationRequested)
		{
			return;
		}
		Application.quitting -= this.Stop;
		this.CancellationTokenSource_0.Cancel(false);
		this.CancellationTokenSource_0.Dispose();
	}

	// Token: 0x06009234 RID: 37428 RVA: 0x004B3EF0 File Offset: 0x004B20F0
	public Task method_0()
	{
		GClass2303.Struct416 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2303_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2303.Struct416>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009235 RID: 37429 RVA: 0x004B3F34 File Offset: 0x004B2134
	public void method_1()
	{
		if (!MonoBehaviourSingleton<PreloaderUI>.Instantiated)
		{
			this.method_2();
		}
		this.Gclass3835_0 = MonoBehaviourSingleton<PreloaderUI>.Instance.ShowCriticalErrorScreen("Errors/AFKQuitHeader".Localized(null), "Errors/AFKQuitText".Localized(null), ErrorScreen.EButtonType.CancelButton, 30f);
		this.Gclass3835_0.OnAccept += this.method_4;
		this.Gclass3835_0.OnDecline += this.method_5;
		this.Gclass3835_0.OnClose += this.method_6;
	}

	// Token: 0x06009236 RID: 37430 RVA: 0x001D9DF5 File Offset: 0x001D7FF5
	public void method_2()
	{
		Application.Quit();
	}

	// Token: 0x06009237 RID: 37431 RVA: 0x004B3FC0 File Offset: 0x004B21C0
	public Task<bool> method_3(CancellationToken cancellationToken)
	{
		GClass2303.Struct415 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.gclass2303_0 = this;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2303.Struct415>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009239 RID: 37433 RVA: 0x001D9E04 File Offset: 0x001D8004
	[CompilerGenerated]
	public void method_4()
	{
		this.method_6();
		this.method_2();
	}

	// Token: 0x0600923A RID: 37434 RVA: 0x001D9E12 File Offset: 0x001D8012
	[CompilerGenerated]
	public void method_5()
	{
		this.method_6();
		this.Start();
	}

	// Token: 0x0600923B RID: 37435 RVA: 0x004B400C File Offset: 0x004B220C
	[CompilerGenerated]
	public void method_6()
	{
		this.Gclass3835_0.OnAccept -= this.method_4;
		this.Gclass3835_0.OnDecline -= this.method_5;
		this.Gclass3835_0.OnClose -= this.method_6;
	}

	// Token: 0x04007A16 RID: 31254
	[NonSerialized]
	public const int Int_0 = 30;

	// Token: 0x04007A17 RID: 31255
	[NonSerialized]
	public const string String_0 = "Errors/AFKQuitHeader";

	// Token: 0x04007A18 RID: 31256
	[NonSerialized]
	public const string String_1 = "Errors/AFKQuitText";

	// Token: 0x04007A19 RID: 31257
	[NonSerialized]
	public float Float_0;

	// Token: 0x04007A1A RID: 31258
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x04007A1B RID: 31259
	[NonSerialized]
	public GClass3835 Gclass3835_0;
}
