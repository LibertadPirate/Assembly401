using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using UnityEngine;

// Token: 0x020020E4 RID: 8420
public class GClass3968 : Operation
{
	// Token: 0x17002B7C RID: 11132
	// (get) Token: 0x0601074D RID: 67405 RVA: 0x0022B35E File Offset: 0x0022955E
	// (set) Token: 0x0601074E RID: 67406 RVA: 0x0022B366 File Offset: 0x00229566
	public AsyncOperation AsyncOperation_0 { get; set; }

	// Token: 0x0601074F RID: 67407 RVA: 0x0062D144 File Offset: 0x0062B344
	public Task ActivateScene()
	{
		GClass3968.Struct1273 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3968_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3968.Struct1273>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0400CAC6 RID: 51910
	public string Info;

	// Token: 0x0400CAC7 RID: 51911
	[CompilerGenerated]
	[NonSerialized]
	public AsyncOperation AsyncOperation_0_1;
}
