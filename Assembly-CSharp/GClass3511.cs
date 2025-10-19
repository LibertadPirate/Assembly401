using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001B14 RID: 6932
public class GClass3511 : BaseInventoryOperationClass, GInterface446, GInterface192
{
	// Token: 0x0600D291 RID: 53905 RVA: 0x0020311D File Offset: 0x0020131D
	public GClass3511(ushort id, TraderControllerClass controller, FaceShieldComponent faceShield) : base(id, controller)
	{
		this.FaceShieldComponent_0 = faceShield;
		this.ItemAddress_0 = faceShield.Item.Parent;
	}

	// Token: 0x0600D292 RID: 53906 RVA: 0x0056CF04 File Offset: 0x0056B104
	public override void ExecuteInternal(Callback callback)
	{
		if (this.FaceShieldComponent_0.TimestampIsValid(Time.frameCount))
		{
			FaceShieldComponent faceShieldComponent_ = this.FaceShieldComponent_0;
			byte hits = faceShieldComponent_.Hits;
			faceShieldComponent_.Hits = hits + 1;
			callback.Succeed();
			return;
		}
		callback.Fail("InvalidTimestampError");
	}

	// Token: 0x0600D293 RID: 53907 RVA: 0x0020313F File Offset: 0x0020133F
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1969
		{
			Operation = this,
			ItemId = this.FaceShieldComponent_0.Item.Id
		};
	}

	// Token: 0x0600D294 RID: 53908 RVA: 0x00203168 File Offset: 0x00201368
	public override void Dispose()
	{
		if (base.Status == EOperationStatus.Succeeded)
		{
			this.FaceShieldComponent_0.Item.RaiseRefreshEvent(false, false);
		}
	}

	// Token: 0x0600D295 RID: 53909 RVA: 0x00203185 File Offset: 0x00201385
	public override string ToString()
	{
		return string.Format("{0} breaking faceshield {1} at {2}", base.ToString(), this.FaceShieldComponent_0.Item, this.ItemAddress_0);
	}

	// Token: 0x0600D296 RID: 53910 RVA: 0x002031A8 File Offset: 0x002013A8
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException23(this);
	}

	// Token: 0x0400A2EE RID: 41710
	[NonSerialized]
	public FaceShieldComponent FaceShieldComponent_0;

	// Token: 0x0400A2EF RID: 41711
	[NonSerialized]
	public ItemAddress ItemAddress_0;
}
