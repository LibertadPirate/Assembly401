using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001B3D RID: 6973
public class GClass3526 : BaseInventoryOperationClass
{
	// Token: 0x0600D39E RID: 54174 RVA: 0x00203FF0 File Offset: 0x002021F0
	public GClass3526(ushort id, Item item, uint count, bool spawnedInSession, TraderControllerClass controller) : base(id, controller)
	{
		this.Item_0 = item;
		this.Uint_0 = count;
		this.Bool_0 = spawnedInSession;
		this.method_3(EOperationStatus.Started);
	}

	// Token: 0x0600D39F RID: 54175 RVA: 0x00204018 File Offset: 0x00202218
	public override void ExecuteInternal(Callback callback)
	{
		this.Item_0.StackObjectsCount += (int)this.Uint_0;
		this.Item_0.SpawnedInSession = this.Bool_0;
		callback.Succeed();
	}

	// Token: 0x0600D3A0 RID: 54176 RVA: 0x00204049 File Offset: 0x00202249
	public override BaseDescriptorClass ToDescriptor()
	{
		throw new GException21(this);
	}

	// Token: 0x0600D3A1 RID: 54177 RVA: 0x00204051 File Offset: 0x00202251
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException21(this);
	}

	// Token: 0x0600D3A2 RID: 54178 RVA: 0x00204059 File Offset: 0x00202259
	public void method_3(EOperationStatus status)
	{
		this.Item_0.Parent.RaiseRemoveEvent(this.Item_0, (status == EOperationStatus.Started) ? CommandStatus.Begin : CommandStatus.Failed, this.TraderControllerClass);
		if (status == EOperationStatus.Succeeded)
		{
			this.Item_0.RaiseRefreshEvent(false, false);
		}
	}

	// Token: 0x0600D3A3 RID: 54179 RVA: 0x00204090 File Offset: 0x00202290
	public override void Dispose()
	{
		this.method_3(base.Status);
	}

	// Token: 0x0400A374 RID: 41844
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A375 RID: 41845
	[NonSerialized]
	public uint Uint_0;

	// Token: 0x0400A376 RID: 41846
	[NonSerialized]
	public bool Bool_0;
}
