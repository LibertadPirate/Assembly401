using System;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001CD6 RID: 7382
public class KeyInteractionResultClass : InteractionResult, IRaiseEvents, IRollback
{
	// Token: 0x0600E1BE RID: 57790 RVA: 0x0020E299 File Offset: 0x0020C499
	public KeyInteractionResultClass([CanBeNull] KeyComponent key, [CanBeNull] GClass3408 discardResult, bool succeed) : base(EInteractionType.Unlock)
	{
		this.Key = key;
		this.ItemAddress_0 = ((discardResult != null) ? discardResult.From : ((key != null) ? key.Item.Parent : null));
		this.Gclass3408_0 = discardResult;
		this.Succeed = succeed;
	}

	// Token: 0x0600E1BF RID: 57791 RVA: 0x0020E2D9 File Offset: 0x0020C4D9
	public void RollBack()
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600E1C0 RID: 57792 RVA: 0x0020E2E0 File Offset: 0x0020C4E0
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		if (this.Gclass3408_0 == null)
		{
			controller.RaiseRemoveEvent(new GEventArgs3(this.Key.Item, this.ItemAddress_0, (status == CommandStatus.Succeed) ? CommandStatus.Failed : status, controller));
			return;
		}
		this.Gclass3408_0.RaiseEvents(controller, status);
	}

	// Token: 0x0600E1C1 RID: 57793 RVA: 0x0059B1B8 File Offset: 0x005993B8
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Key.Item.CheckAction(null).Succeeded;
	}

	// Token: 0x0400AA5F RID: 43615
	public readonly KeyComponent Key;

	// Token: 0x0400AA60 RID: 43616
	public readonly bool Succeed;

	// Token: 0x0400AA61 RID: 43617
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400AA62 RID: 43618
	[CanBeNull]
	[NonSerialized]
	public GClass3408 Gclass3408_0;
}
