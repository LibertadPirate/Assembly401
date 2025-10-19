using System;

// Token: 0x02001A24 RID: 6692
public class StockTemplateClass : GearModTemplateClass, GInterface389
{
	// Token: 0x17002238 RID: 8760
	// (get) Token: 0x0600CBDE RID: 52190 RVA: 0x001FE86F File Offset: 0x001FCA6F
	public int SizeReduceRight
	{
		get
		{
			return this.SizeReduceRight;
		}
	}

	// Token: 0x17002239 RID: 8761
	// (get) Token: 0x0600CBDF RID: 52191 RVA: 0x001FE877 File Offset: 0x001FCA77
	public string FoldedSlot
	{
		get
		{
			return this.FoldedSlot;
		}
	}

	// Token: 0x04009EF4 RID: 40692
	public bool Foldable;

	// Token: 0x04009EF5 RID: 40693
	public bool Retractable;

	// Token: 0x04009EF6 RID: 40694
	public float HeatFactor = 1f;

	// Token: 0x04009EF7 RID: 40695
	public float CoolFactor = 1f;

	// Token: 0x04009EF8 RID: 40696
	public float DurabilityBurnModificator = 1f;

	// Token: 0x04009EF9 RID: 40697
	public int SizeReduceRight;

	// Token: 0x04009EFA RID: 40698
	public string FoldedSlot;
}
