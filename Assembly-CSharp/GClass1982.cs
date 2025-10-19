using System;
using Comfort.Common;
using EFT;
using EFT.Interactive;

// Token: 0x02001085 RID: 4229
public class GClass1982 : BaseDescriptorClass
{
	// Token: 0x06008466 RID: 33894 RVA: 0x00488774 File Offset: 0x00486974
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		StationaryWeapon stationaryWeapon = Singleton<GameWorld>.Instance.FindStationaryWeapon(this.WeaponId);
		return new GClass3518(base.OperationId, player.InventoryController, stationaryWeapon);
	}

	// Token: 0x04006EA3 RID: 28323
	public string WeaponId;
}
