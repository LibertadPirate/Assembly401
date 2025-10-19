using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001A93 RID: 6803
public class GClass3407 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D013 RID: 53267 RVA: 0x00200B94 File Offset: 0x001FED94
	public GClass3407(ThrowWeapItemClass tripwire, [CanBeNull] PlantingKitsItemClass plantingKit, GClass3400 discardResult)
	{
		this.Tripwire = tripwire;
		this.PlantingKit = plantingKit;
		this.Gclass3400_0 = discardResult;
	}

	// Token: 0x0600D014 RID: 53268 RVA: 0x00200BB1 File Offset: 0x001FEDB1
	public void RollBack()
	{
		this.Gclass3400_0.RollBack();
	}

	// Token: 0x0600D015 RID: 53269 RVA: 0x00568EE8 File Offset: 0x005670E8
	public GStruct153 Execute()
	{
		GStruct153 gstruct = this.Gclass3400_0.Execute();
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new GStruct153(new GClass3407(this.Tripwire, this.PlantingKit, (GClass3400)gstruct.Value));
	}

	// Token: 0x0600D016 RID: 53270 RVA: 0x00200BBE File Offset: 0x001FEDBE
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		this.Gclass3400_0.RaiseEvents(controller, status);
	}

	// Token: 0x0600D017 RID: 53271 RVA: 0x00200BCD File Offset: 0x001FEDCD
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Gclass3400_0.CanExecute(itemController);
	}

	// Token: 0x0400A187 RID: 41351
	public readonly ThrowWeapItemClass Tripwire;

	// Token: 0x0400A188 RID: 41352
	[CanBeNull]
	public readonly PlantingKitsItemClass PlantingKit;

	// Token: 0x0400A189 RID: 41353
	[NonSerialized]
	public GClass3400 Gclass3400_0;
}
