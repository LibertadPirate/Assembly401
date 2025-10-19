using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x020020B6 RID: 8374
public class GClass3774 : ContextInteractionsAbstractClass
{
	// Token: 0x17002B46 RID: 11078
	// (get) Token: 0x0601059E RID: 66974 RVA: 0x00229E66 File Offset: 0x00228066
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3774.Ienumerable_2;
		}
	}

	// Token: 0x0601059F RID: 66975 RVA: 0x00229E6D File Offset: 0x0022806D
	public GClass3774(InsuranceCompanyClass insurance, GClass3466 itemContext, ItemUiContext itemUiContext, Action onClose) : base(itemContext, itemUiContext, onClose)
	{
		this.ItemClass = itemContext.InsuredItem;
		this.InsuranceCompanyClass = insurance;
		this.ItemUiContext_2 = itemUiContext;
	}

	// Token: 0x060105A0 RID: 66976 RVA: 0x00229E93 File Offset: 0x00228093
	public override void ExecuteInteractionInternal(EItemInfoButton interaction)
	{
		if (interaction == EItemInfoButton.Uncover)
		{
			this.method_46();
			return;
		}
		base.ExecuteInteractionInternal(interaction);
	}

	// Token: 0x060105A1 RID: 66977 RVA: 0x006270C0 File Offset: 0x006252C0
	public override bool IsActive(EItemInfoButton button)
	{
		bool flag = this.InsuranceCompanyClass.InInsuranceQueue(this.ItemClass.Id);
		bool flag2 = this.InsuranceCompanyClass.Examined(this.ItemClass.Item);
		if (button == EItemInfoButton.Insure)
		{
			return !flag && flag2;
		}
		if (button != EItemInfoButton.Uncover)
		{
			return base.IsActive(button);
		}
		return flag && flag2;
	}

	// Token: 0x060105A2 RID: 66978 RVA: 0x00229EA8 File Offset: 0x002280A8
	public override void RequestRedrawForItem()
	{
		ContextInteractionsAbstractClass.RequestRedrawForItem(this.ItemClass.Item.TemplateId);
	}

	// Token: 0x060105A3 RID: 66979 RVA: 0x00229EC4 File Offset: 0x002280C4
	public override void Insure()
	{
		this.ItemUiContext_2.Insure(this.ItemClass);
		this.RequestRedrawForItem();
	}

	// Token: 0x060105A4 RID: 66980 RVA: 0x00229EDD File Offset: 0x002280DD
	public void method_46()
	{
		this.ItemUiContext_2.Uncover(this.ItemClass);
		this.RequestRedrawForItem();
	}

	// Token: 0x0400C96D RID: 51565
	[NonSerialized]
	public static IEnumerable<EItemInfoButton> Ienumerable_2 = new List<EItemInfoButton>
	{
		EItemInfoButton.Examine,
		EItemInfoButton.Insure,
		EItemInfoButton.Uncover,
		EItemInfoButton.Inspect
	};

	// Token: 0x0400C96E RID: 51566
	[NonSerialized]
	public InsuranceCompanyClass InsuranceCompanyClass;

	// Token: 0x0400C96F RID: 51567
	[NonSerialized]
	public ItemClass ItemClass;

	// Token: 0x0400C970 RID: 51568
	[NonSerialized]
	public ItemUiContext ItemUiContext_2;
}
