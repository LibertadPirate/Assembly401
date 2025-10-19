using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x02000F9E RID: 3998
public abstract class GClass1811
{
	// Token: 0x06007CBF RID: 31935 RVA: 0x0046C308 File Offset: 0x0046A508
	public static Task LoadCustomization(this IBackEndSession session)
	{
		GClass1811.Struct282 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.session = session;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1811.Struct282>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06007CC0 RID: 31936 RVA: 0x0046C34C File Offset: 0x0046A54C
	public static Task smethod_0(GInterface19 session)
	{
		GClass1811.Struct281 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.session = session;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1811.Struct281>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}
}
