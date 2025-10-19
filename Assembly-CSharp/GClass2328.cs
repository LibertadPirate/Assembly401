using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;

// Token: 0x0200126C RID: 4716
public class GClass2328 : GClass2326<SupplyData>
{
	// Token: 0x0600960D RID: 38413 RVA: 0x001DBA13 File Offset: 0x001D9C13
	public GClass2328(ITraderInteractions trading, string traderId) : base(trading, traderId)
	{
	}

	// Token: 0x0600960E RID: 38414 RVA: 0x004BDA0C File Offset: 0x004BBC0C
	public override Task<Result<SupplyData>> ExecuteOnce()
	{
		GClass2328.Struct522 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<SupplyData>>.Create();
		@struct.gclass2328_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2328.Struct522>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}
}
