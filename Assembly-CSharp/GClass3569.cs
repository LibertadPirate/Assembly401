using System;
using System.Runtime.CompilerServices;
using EFT.Weather;

// Token: 0x02001BB1 RID: 7089
public class GClass3569 : GClass3542
{
	// Token: 0x170024B7 RID: 9399
	// (get) Token: 0x0600D711 RID: 55057 RVA: 0x00206718 File Offset: 0x00204918
	// (set) Token: 0x0600D712 RID: 55058 RVA: 0x00206720 File Offset: 0x00204920
	public EWindSpeed WindSpeed { get; set; }

	// Token: 0x0600D713 RID: 55059 RVA: 0x00206729 File Offset: 0x00204929
	public void Invoke(EWindSpeed windSpeed)
	{
		this.WindSpeed = windSpeed;
		base.Invoke();
	}

	// Token: 0x0600D714 RID: 55060 RVA: 0x00206738 File Offset: 0x00204938
	public override void Reset()
	{
		this.WindSpeed = EWindSpeed.Light;
	}

	// Token: 0x0400A571 RID: 42353
	[CompilerGenerated]
	[NonSerialized]
	public EWindSpeed EwindSpeed_0;
}
