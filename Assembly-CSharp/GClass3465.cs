using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x0200202C RID: 8236
public class GClass3465 : ItemContextAbstractClass
{
	// Token: 0x17002A7F RID: 10879
	// (get) Token: 0x06010028 RID: 65576 RVA: 0x00225A0D File Offset: 0x00223C0D
	public RagfairOfferSellHelperClass OfferContext { get; }

	// Token: 0x06010029 RID: 65577 RVA: 0x00225A15 File Offset: 0x00223C15
	public GClass3465(Item item, RagfairOfferSellHelperClass newOfferContext) : base(item, EItemViewType.NewOffer, null)
	{
		this.OfferContext = newOfferContext;
	}

	// Token: 0x0601002A RID: 65578 RVA: 0x00225A28 File Offset: 0x00223C28
	public GClass3465(Item item, GClass3465 source) : base(item, EItemViewType.NewOffer, source)
	{
		this.OfferContext = source.OfferContext;
	}

	// Token: 0x0601002B RID: 65579 RVA: 0x00225A40 File Offset: 0x00223C40
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		return new GClass3465(item, this);
	}

	// Token: 0x0400C44C RID: 50252
	[CompilerGenerated]
	[NonSerialized]
	public RagfairOfferSellHelperClass RagfairOfferSellHelperClass;
}
