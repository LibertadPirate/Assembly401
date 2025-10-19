using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020003D6 RID: 982
public class GClass490 : GClass489
{
	// Token: 0x06001FC2 RID: 8130 RVA: 0x0018BFBE File Offset: 0x0018A1BE
	public GClass490(BotOwner owner, Action<bool> callback) : base(owner, callback)
	{
	}

	// Token: 0x06001FC3 RID: 8131 RVA: 0x0018BFC8 File Offset: 0x0018A1C8
	public override void GetDamage()
	{
		base.GetDamage();
		if (base.Using)
		{
			base.CancelCurrent();
		}
	}

	// Token: 0x06001FC4 RID: 8132 RVA: 0x002F4EB4 File Offset: 0x002F30B4
	public override void RefreshMeds()
	{
		Player getPlayer = this.BotOwner_0.GetPlayer;
		EquipmentSlot[] secureSlots = BotMedecine.secureSlots;
		this.List_0.Clear();
		getPlayer.InventoryController.GetAcceptableItemsNonAlloc<MedsItemClass>(secureSlots, this.List_0, null, null);
		foreach (MedsItemClass medsItemClass in this.List_0)
		{
			if (medsItemClass.TemplateId == "5e99735686f7744bfc4af32c")
			{
				base.CurUsingMeds = medsItemClass;
				return;
			}
		}
		base.CurUsingMeds = null;
	}

	// Token: 0x040016CF RID: 5839
	[NonSerialized]
	public const string String_0 = "5e99735686f7744bfc4af32c";
}
