using System;
using Comfort.Common;
using EFT.Interactive;

// Token: 0x02001B2D RID: 6957
public class GClass3518 : BaseInventoryOperationClass, GInterface446, GInterface192
{
	// Token: 0x0600D338 RID: 54072 RVA: 0x00203A31 File Offset: 0x00201C31
	public GClass3518(ushort id, TraderControllerClass controller, StationaryWeapon stationaryWeapon) : base(id, controller)
	{
		this.StationaryWeapon_0 = stationaryWeapon;
	}

	// Token: 0x0600D339 RID: 54073 RVA: 0x0056E128 File Offset: 0x0056C328
	public override void ExecuteInternal(Callback callback)
	{
		if (this.StationaryWeapon_0 == null)
		{
			callback.Fail("StationaryWeaponIsNull");
			return;
		}
		if (this.StationaryWeapon_0.Locked && !this.StationaryWeapon_0.IsOperator(base.OwnerId))
		{
			callback.Fail("StationaryWeaponIsOccupied");
			return;
		}
		this.StationaryWeapon_0.SetOperator(base.OwnerId, false);
		callback.Succeed();
	}

	// Token: 0x0600D33A RID: 54074 RVA: 0x00203A42 File Offset: 0x00201C42
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1982
		{
			Operation = this,
			WeaponId = this.StationaryWeapon_0.Id
		};
	}

	// Token: 0x0600D33B RID: 54075 RVA: 0x00203A61 File Offset: 0x00201C61
	public override void Dispose()
	{
	}

	// Token: 0x0600D33C RID: 54076 RVA: 0x00203A63 File Offset: 0x00201C63
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException23(this);
	}

	// Token: 0x0400A340 RID: 41792
	[NonSerialized]
	public StationaryWeapon StationaryWeapon_0;
}
