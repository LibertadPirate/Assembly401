using System;
using EFT.InventoryLogic;

// Token: 0x020019DB RID: 6619
public class MuzzleItemClass : FunctionalModItemClass
{
	// Token: 0x170021DE RID: 8670
	// (get) Token: 0x0600CB1E RID: 51998 RVA: 0x001FE169 File Offset: 0x001FC369
	public override float DurabilityBurnModificator
	{
		get
		{
			return base.GetTemplate<MuzzleTemplateClass>().DurabilityBurnModificator;
		}
	}

	// Token: 0x170021DF RID: 8671
	// (get) Token: 0x0600CB1F RID: 51999 RVA: 0x001FE176 File Offset: 0x001FC376
	public override float HeatFactor
	{
		get
		{
			return base.GetTemplate<MuzzleTemplateClass>().HeatFactor;
		}
	}

	// Token: 0x170021E0 RID: 8672
	// (get) Token: 0x0600CB20 RID: 52000 RVA: 0x001FE183 File Offset: 0x001FC383
	public override float CoolFactor
	{
		get
		{
			return base.GetTemplate<MuzzleTemplateClass>().CoolFactor;
		}
	}

	// Token: 0x0600CB21 RID: 52001 RVA: 0x001FE190 File Offset: 0x001FC390
	public MuzzleItemClass(string id, MuzzleTemplateClass template) : base(id, template)
	{
		this.Components.Add(new MuzzleComponent(this, template));
	}
}
