using System;

// Token: 0x02001B18 RID: 6936
public class GClass3514 : GClass3512<GClass1973>
{
	// Token: 0x0600D2AB RID: 53931 RVA: 0x0020329B File Offset: 0x0020149B
	public GClass3514(ushort id, TraderControllerClass controller, BaseInventoryOperationClass internalOperation) : base(id, controller, internalOperation)
	{
	}

	// Token: 0x0600D2AC RID: 53932 RVA: 0x002032A6 File Offset: 0x002014A6
	public override void SucceedAmmoManipulationHandler()
	{
		this.TraderControllerClass.OnAmmoUnloadedCall(1);
	}
}
