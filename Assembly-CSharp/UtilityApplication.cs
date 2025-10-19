using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using UnityEngine;

// Token: 0x02000713 RID: 1811
public class UtilityApplication : ClientApplication<BackendDummyClass.GClass2321>
{
	// Token: 0x06003B99 RID: 15257 RVA: 0x0035F0C4 File Offset: 0x0035D2C4
	public override Task StartTask()
	{
		UtilityApplication.Struct95 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.utilityApplication_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<UtilityApplication.Struct95>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003B9A RID: 15258 RVA: 0x0035F108 File Offset: 0x0035D308
	public Task method_1()
	{
		UtilityApplication.Struct94 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.utilityApplication_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<UtilityApplication.Struct94>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003B9C RID: 15260 RVA: 0x0019F079 File Offset: 0x0019D279
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_2()
	{
		return base.StartTask();
	}

	// Token: 0x04003121 RID: 12577
	[SerializeField]
	private string _locale = "en";

	// Token: 0x04003122 RID: 12578
	[SerializeField]
	private bool _loadTemplatesFromBackend = true;

	// Token: 0x04003123 RID: 12579
	[SerializeField]
	private bool _dropCache;

	// Token: 0x04003124 RID: 12580
	protected ItemFactoryClass ItemFactory;
}
