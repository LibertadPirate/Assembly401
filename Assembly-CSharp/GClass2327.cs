using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;

// Token: 0x0200126B RID: 4715
public class GClass2327 : GClass2326<TraderAssortment>
{
	// Token: 0x0600960B RID: 38411 RVA: 0x001DBA09 File Offset: 0x001D9C09
	public GClass2327(ITraderInteractions trading, string traderId) : base(trading, traderId)
	{
	}

	// Token: 0x0600960C RID: 38412 RVA: 0x004BD9C8 File Offset: 0x004BBBC8
	public override Task<Result<TraderAssortment>> ExecuteOnce()
	{
		GClass2327.Struct521 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<TraderAssortment>>.Create();
		@struct.gclass2327_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2327.Struct521>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}
}
