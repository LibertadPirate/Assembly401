using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x020006A7 RID: 1703
public abstract class GClass841
{
	// Token: 0x06003861 RID: 14433 RVA: 0x0034D58C File Offset: 0x0034B78C
	public static Task Await(this AsyncOperation operation)
	{
		GClass841.Struct85 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.operation = operation;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass841.Struct85>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}
}
