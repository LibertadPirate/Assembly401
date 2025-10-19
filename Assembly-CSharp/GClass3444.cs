using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001ABF RID: 6847
public class GClass3444 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D0EF RID: 53487 RVA: 0x00201A29 File Offset: 0x001FFC29
	public GClass3444(GClass2232 profileVariables, MongoID variableId, int value, int oldValue)
	{
		this.ProfileVariables = profileVariables;
		this.VariableId = variableId;
		this.Value = value;
		this.Int_0 = oldValue;
	}

	// Token: 0x0600D0F0 RID: 53488 RVA: 0x00201A4E File Offset: 0x001FFC4E
	public GStruct153 Execute()
	{
		return this.ProfileVariables.CreateSetVariableResult(this.VariableId, this.Value, false);
	}

	// Token: 0x0600D0F1 RID: 53489 RVA: 0x00201A6D File Offset: 0x001FFC6D
	public void RollBack()
	{
		this.ProfileVariables.SetVariableValue(this.VariableId, this.Int_0);
	}

	// Token: 0x0600D0F2 RID: 53490 RVA: 0x00201A86 File Offset: 0x001FFC86
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D0F3 RID: 53491 RVA: 0x00201A88 File Offset: 0x001FFC88
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A215 RID: 41493
	public readonly GClass2232 ProfileVariables;

	// Token: 0x0400A216 RID: 41494
	public readonly MongoID VariableId;

	// Token: 0x0400A217 RID: 41495
	public readonly int Value;

	// Token: 0x0400A218 RID: 41496
	[NonSerialized]
	public int Int_0;
}
