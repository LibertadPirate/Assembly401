using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001B3C RID: 6972
public class GClass3525 : BaseInventoryOperationClass
{
	// Token: 0x0600D398 RID: 54168 RVA: 0x00203F5B File Offset: 0x0020215B
	public GClass3525(ushort id, Item item, uint count, TraderControllerClass controller) : base(id, controller)
	{
		this.Item_0 = item;
		this.Uint_0 = count;
		this.method_3(EOperationStatus.Started);
	}

	// Token: 0x0600D399 RID: 54169 RVA: 0x00203F7B File Offset: 0x0020217B
	public override void ExecuteInternal(Callback callback)
	{
		this.Item_0.StackObjectsCount -= (int)this.Uint_0;
		callback.Succeed();
	}

	// Token: 0x0600D39A RID: 54170 RVA: 0x00203F9B File Offset: 0x0020219B
	public override BaseDescriptorClass ToDescriptor()
	{
		throw new GException21(this);
	}

	// Token: 0x0600D39B RID: 54171 RVA: 0x00203FA3 File Offset: 0x002021A3
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException21(this);
	}

	// Token: 0x0600D39C RID: 54172 RVA: 0x00203FAB File Offset: 0x002021AB
	public void method_3(EOperationStatus status)
	{
		this.Item_0.Parent.RaiseRemoveEvent(this.Item_0, (status == EOperationStatus.Started) ? CommandStatus.Begin : CommandStatus.Failed, this.TraderControllerClass);
		if (status == EOperationStatus.Succeeded)
		{
			this.Item_0.RaiseRefreshEvent(false, false);
		}
	}

	// Token: 0x0600D39D RID: 54173 RVA: 0x00203FE2 File Offset: 0x002021E2
	public override void Dispose()
	{
		this.method_3(base.Status);
	}

	// Token: 0x0400A372 RID: 41842
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A373 RID: 41843
	[NonSerialized]
	public uint Uint_0;
}
