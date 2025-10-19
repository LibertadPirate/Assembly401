using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;

// Token: 0x02001268 RID: 4712
public abstract class GClass2325<T>
{
	// Token: 0x06009607 RID: 38407 RVA: 0x001DB9EA File Offset: 0x001D9BEA
	public GClass2325(ITraderInteractions session)
	{
		this.ITraderInteractions = session;
	}

	// Token: 0x06009608 RID: 38408
	public abstract Task<Result<T>> ExecuteOnce();

	// Token: 0x06009609 RID: 38409 RVA: 0x004BD984 File Offset: 0x004BBB84
	public Task<Result<T>> Execute()
	{
		GClass2325<T>.Struct520 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<T>>.Create();
		@struct.gclass2325_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2325<T>.Struct520>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x04007BCE RID: 31694
	[NonSerialized]
	public ITraderInteractions ITraderInteractions;
}
