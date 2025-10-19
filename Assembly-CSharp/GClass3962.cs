using System;
using System.Runtime.CompilerServices;
using Comfort.Common;

// Token: 0x020020DE RID: 8414
public class GClass3962 : Operation<IAssetsManager>
{
	// Token: 0x06010726 RID: 67366 RVA: 0x0022B246 File Offset: 0x00229446
	public static Operation<IAssetsManager> Run(GStruct453 managerSettings)
	{
		GClass3962 gclass = new GClass3962();
		gclass.method_0(managerSettings);
		return gclass;
	}

	// Token: 0x06010727 RID: 67367 RVA: 0x0062CE34 File Offset: 0x0062B034
	public void method_0(GStruct453 settings)
	{
		GClass3962.Struct1267 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.gclass3962_0 = this;
		@struct.settings = settings;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass3962.Struct1267>(ref @struct);
	}
}
