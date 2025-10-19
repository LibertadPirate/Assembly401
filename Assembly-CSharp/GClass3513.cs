using System;

// Token: 0x02001B17 RID: 6935
public class GClass3513 : GClass3512<GClass1972>
{
	// Token: 0x0600D2A9 RID: 53929 RVA: 0x00203282 File Offset: 0x00201482
	public GClass3513(ushort id, TraderControllerClass controller, BaseInventoryOperationClass internalOperation) : base(id, controller, internalOperation)
	{
	}

	// Token: 0x0600D2AA RID: 53930 RVA: 0x0020328D File Offset: 0x0020148D
	public override void SucceedAmmoManipulationHandler()
	{
		this.TraderControllerClass.OnAmmoLoadedCall(1);
	}
}
