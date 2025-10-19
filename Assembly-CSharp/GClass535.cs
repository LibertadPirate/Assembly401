using System;

// Token: 0x020002B7 RID: 695
public class GClass535
{
	// Token: 0x0600135F RID: 4959 RVA: 0x00182C27 File Offset: 0x00180E27
	public GClass535(EPhraseTrigger type, bool demand, float delay, ETagStatus mask)
	{
		this.type = type;
		this.demand = demand;
		this.delay = delay;
		this.mask = mask;
	}

	// Token: 0x04000EEC RID: 3820
	public EPhraseTrigger type;

	// Token: 0x04000EED RID: 3821
	public bool demand;

	// Token: 0x04000EEE RID: 3822
	public float delay;

	// Token: 0x04000EEF RID: 3823
	public ETagStatus mask;
}
