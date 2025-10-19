using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200108E RID: 4238
public class GClass1989 : BaseDescriptorClass
{
	// Token: 0x0600847C RID: 33916 RVA: 0x00488C34 File Offset: 0x00486E34
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.WeaponId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		Weapon weapon = gstruct.Value as Weapon;
		if (weapon == null)
		{
			return new GClass1522("Item is not a weapon.");
		}
		GStruct154<GClass3408> gstruct2 = InteractionsHandlerClass.SimulateRechamberWeapon(player.InventoryController, weapon);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		return new GClass3505(base.OperationId, player.InventoryController, weapon, gstruct2.Value);
	}

	// Token: 0x04006EB6 RID: 28342
	public string WeaponId;
}
