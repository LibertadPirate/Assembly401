using System;
using System.Linq;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001B32 RID: 6962
public class Class2500 : ToggleOperationClass
{
	// Token: 0x0600D360 RID: 54112 RVA: 0x00203C96 File Offset: 0x00201E96
	public Class2500(ushort id, InventoryController controller, GClass3430 toggleResult, IPlayer player) : base(id, controller, toggleResult)
	{
		this.Iplayer_0 = player;
		this.InventoryController_0 = controller;
	}

	// Token: 0x0600D361 RID: 54113 RVA: 0x0056E5A0 File Offset: 0x0056C7A0
	public override void Dispose()
	{
		base.Dispose();
		if (base.Status == EOperationStatus.Succeeded && this.Iplayer_0.StateIsSuitableForHandInput)
		{
			Slot slot = this.InventoryController_0.Inventory.Equipment.GetSlot(EquipmentSlot.Headwear);
			if (this.TogglableComponent_0.Item.GetAllParentLocations(true).Contains(slot.CreateItemAddress()))
			{
				if (this.TogglableComponent_0.Item.GetItemComponent<FaceShieldComponent>() != null)
				{
					if (this.TogglableComponent_0.On)
					{
						this.Iplayer_0.SetInteractInHands(EInteraction.FaceshieldOnGear);
						return;
					}
					this.Iplayer_0.SetInteractInHands(EInteraction.FaceshieldOffGear);
					return;
				}
				else
				{
					if (this.TogglableComponent_0.On)
					{
						this.Iplayer_0.SetInteractInHands(EInteraction.NightVisionOnGear);
						return;
					}
					this.Iplayer_0.SetInteractInHands(EInteraction.NightVisionOffGear);
				}
			}
			return;
		}
	}

	// Token: 0x0400A353 RID: 41811
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x0400A354 RID: 41812
	[NonSerialized]
	public InventoryController InventoryController_0;
}
