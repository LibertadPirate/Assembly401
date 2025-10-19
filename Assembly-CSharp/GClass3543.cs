using System;
using System.Runtime.CompilerServices;

// Token: 0x02000E3C RID: 3644
public class GClass3543 : GClass3542
{
	// Token: 0x17000FCC RID: 4044
	// (get) Token: 0x0600714A RID: 29002 RVA: 0x001C404D File Offset: 0x001C224D
	// (set) Token: 0x0600714B RID: 29003 RVA: 0x001C4055 File Offset: 0x001C2255
	public RainController.ERainIntensity RainIntensity { get; set; }

	// Token: 0x0600714C RID: 29004 RVA: 0x001C405E File Offset: 0x001C225E
	public void Invoke(RainController.ERainIntensity rainIntensity)
	{
		this.RainIntensity = rainIntensity;
		base.Invoke();
	}

	// Token: 0x0600714D RID: 29005 RVA: 0x001C406D File Offset: 0x001C226D
	public override void Reset()
	{
		this.RainIntensity = RainController.ERainIntensity.None;
	}

	// Token: 0x04006236 RID: 25142
	[CompilerGenerated]
	[NonSerialized]
	public RainController.ERainIntensity ErainIntensity_0;
}
