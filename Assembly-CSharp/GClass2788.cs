using System;

// Token: 0x020016C8 RID: 5832
public class GClass2788
{
	// Token: 0x0600B767 RID: 46951 RVA: 0x001F09FE File Offset: 0x001EEBFE
	public GClass2788(GInterface314 obstacleCalculatorModel)
	{
		this.Ginterface314_0 = obstacleCalculatorModel;
	}

	// Token: 0x0600B768 RID: 46952 RVA: 0x001F0A0D File Offset: 0x001EEC0D
	public void Tick()
	{
		this.Ginterface314_0.TryUnlock();
	}

	// Token: 0x0600B769 RID: 46953 RVA: 0x001F0A1A File Offset: 0x001EEC1A
	public void Recalculate(float velocityThreshold)
	{
		this.Ginterface314_0.Recalculate(velocityThreshold);
	}

	// Token: 0x0600B76A RID: 46954 RVA: 0x001F0A28 File Offset: 0x001EEC28
	public void Reset()
	{
		this.Ginterface314_0.Reset();
	}

	// Token: 0x0600B76B RID: 46955 RVA: 0x001F0A35 File Offset: 0x001EEC35
	public bool CanMove()
	{
		return this.Ginterface314_0.CanMove;
	}

	// Token: 0x040092D8 RID: 37592
	[NonSerialized]
	public GInterface314 Ginterface314_0;
}
