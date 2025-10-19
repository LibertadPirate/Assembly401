using System;
using UnityEngine;

// Token: 0x02001551 RID: 5457
public class Class2099 : Class2097, Interface16, Interface14, IDisposable
{
	// Token: 0x0600AD49 RID: 44361 RVA: 0x001EB1CC File Offset: 0x001E93CC
	public Class2099(Camera camera, Interface15 mainCameraContext) : base(camera)
	{
		this.Interface15_0 = mainCameraContext;
	}

	// Token: 0x0600AD4A RID: 44362 RVA: 0x001EB1DC File Offset: 0x001E93DC
	public override void Dispose()
	{
		this.Interface15_0 = null;
		base.Dispose();
	}

	// Token: 0x0600AD4B RID: 44363 RVA: 0x001EB1EB File Offset: 0x001E93EB
	public void OnPreCull()
	{
		if (base.Camera == null)
		{
			return;
		}
		this.Interface15_0.OnPreCull(base.CameraCommandBuffer);
	}

	// Token: 0x04008BA1 RID: 35745
	[NonSerialized]
	public Interface15 Interface15_0;
}
