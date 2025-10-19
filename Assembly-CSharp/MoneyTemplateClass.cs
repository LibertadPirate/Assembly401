using System;
using EFT.InventoryLogic;

// Token: 0x020019D2 RID: 6610
public class MoneyTemplateClass : StackableItemTemplateClass
{
	// Token: 0x04009EA1 RID: 40609
	public ECurrencyType type;

	// Token: 0x04009EA2 RID: 40610
	public int eqMin;

	// Token: 0x04009EA3 RID: 40611
	public int eqMax;

	// Token: 0x04009EA4 RID: 40612
	public float rate;

	// Token: 0x04009EA5 RID: 40613
	public bool IsRagfairCurrency;
}
