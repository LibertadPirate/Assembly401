using System;
using UnityEngine;

// Token: 0x02000719 RID: 1817
public class GClass888
{
	// Token: 0x06003C07 RID: 15367 RVA: 0x0019F4B6 File Offset: 0x0019D6B6
	public GClass888()
	{
	}

	// Token: 0x06003C08 RID: 15368 RVA: 0x0019F4BE File Offset: 0x0019D6BE
	public GClass888(BetterSource[] audioSources)
	{
		this.AudioSources = audioSources;
	}

	// Token: 0x06003C09 RID: 15369 RVA: 0x003610C8 File Offset: 0x0035F2C8
	public void Pose(Vector3 worldPosition)
	{
		foreach (BetterSource betterSource in this.AudioSources)
		{
			if (betterSource != null)
			{
				betterSource.transform.position = worldPosition;
			}
		}
	}

	// Token: 0x06003C0A RID: 15370 RVA: 0x0019F4CD File Offset: 0x0019D6CD
	public virtual void Update()
	{
	}

	// Token: 0x06003C0B RID: 15371 RVA: 0x0019F4CF File Offset: 0x0019D6CF
	public double method_0(double startTime)
	{
		return startTime;
	}

	// Token: 0x06003C0C RID: 15372 RVA: 0x0019F4D2 File Offset: 0x0019D6D2
	public double method_1(float clipTime, double calculatedStart)
	{
		if (clipTime != 0f)
		{
			return calculatedStart + (double)clipTime;
		}
		return 0.0;
	}

	// Token: 0x0400318A RID: 12682
	public BetterSource[] AudioSources;
}
