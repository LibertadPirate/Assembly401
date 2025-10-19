using System;

// Token: 0x020019F4 RID: 6644
public class ReceiverItemClass : MasterModItemClass
{
	// Token: 0x170021ED RID: 8685
	// (get) Token: 0x0600CB51 RID: 52049 RVA: 0x001FE32B File Offset: 0x001FC52B
	public override float DurabilityBurnModificator
	{
		get
		{
			return base.GetTemplate<ReceiverTemplateClass>().DurabilityBurnModificator;
		}
	}

	// Token: 0x170021EE RID: 8686
	// (get) Token: 0x0600CB52 RID: 52050 RVA: 0x001FE338 File Offset: 0x001FC538
	public override float HeatFactor
	{
		get
		{
			return base.GetTemplate<ReceiverTemplateClass>().HeatFactor;
		}
	}

	// Token: 0x170021EF RID: 8687
	// (get) Token: 0x0600CB53 RID: 52051 RVA: 0x001FE345 File Offset: 0x001FC545
	public override float CoolFactor
	{
		get
		{
			return base.GetTemplate<ReceiverTemplateClass>().CoolFactor;
		}
	}

	// Token: 0x0600CB54 RID: 52052 RVA: 0x001FE352 File Offset: 0x001FC552
	public ReceiverItemClass(string id, ReceiverTemplateClass template) : base(id, template)
	{
	}
}
