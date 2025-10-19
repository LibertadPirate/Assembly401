using System;
using EFT.InventoryLogic;

// Token: 0x020018BA RID: 6330
public class GClass3376 : ItemAttributeClass
{
	// Token: 0x0600C5EF RID: 50671 RVA: 0x001FABAE File Offset: 0x001F8DAE
	public GClass3376(EItemAttributeId repairBuffType, RepairableComponent repairable, BuffComponent buffComponent) : base(repairBuffType)
	{
		this.RepairableComponent_0 = repairable;
		this.BuffComponent_0 = buffComponent;
		this.Tooltip = new Func<string>(this.method_1);
		this.Enhancement = this;
	}

	// Token: 0x0600C5F0 RID: 50672 RVA: 0x0054DCEC File Offset: 0x0054BEEC
	public string method_1()
	{
		if (this.Enhancement != null && this.BuffComponent_0.IsActive)
		{
			string text = "UI/ModifiedByRepairKitEnhancement".Localized(null);
			if (this.RepairableComponent_0 != null && this.RepairableComponent_0.Durability.ZeroOrPositive())
			{
				text += string.Format(" ({0} {1})", "UI/DurabilityLeft".Localized(null), Math.Round((double)this.RepairableComponent_0.Durability - this.BuffComponent_0.ThresholdDurability, 2));
			}
			return "<color=#54c1ff>" + text + "</color>";
		}
		return string.Empty;
	}

	// Token: 0x04009BE5 RID: 39909
	[NonSerialized]
	public RepairableComponent RepairableComponent_0;

	// Token: 0x04009BE6 RID: 39910
	[NonSerialized]
	public BuffComponent BuffComponent_0;
}
