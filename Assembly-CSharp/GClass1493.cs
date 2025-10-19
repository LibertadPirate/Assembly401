using System;
using UnityEngine;

// Token: 0x02000E37 RID: 3639
public class GClass1493
{
	// Token: 0x17000FC2 RID: 4034
	// (get) Token: 0x06007112 RID: 28946 RVA: 0x001C3D46 File Offset: 0x001C1F46
	public bool IsThresholdReached
	{
		get
		{
			return this.Int_1 >= this.Int_0;
		}
	}

	// Token: 0x06007113 RID: 28947 RVA: 0x001C3D59 File Offset: 0x001C1F59
	public void SetTargetCount(int targetCount)
	{
		if (targetCount <= 0)
		{
			Debug.LogError("Target count must be positive! Setting to 1.");
		}
		this.Int_0 = Mathf.Max(1, targetCount);
	}

	// Token: 0x06007114 RID: 28948 RVA: 0x001C3D76 File Offset: 0x001C1F76
	public bool TryReachThreshold()
	{
		this.Int_1++;
		if (this.Int_1 >= this.Int_0)
		{
			this.ResetCounter();
			return true;
		}
		return false;
	}

	// Token: 0x06007115 RID: 28949 RVA: 0x001C3D9D File Offset: 0x001C1F9D
	public void ResetCounter()
	{
		this.Int_1 = 0;
	}

	// Token: 0x04006221 RID: 25121
	[NonSerialized]
	public int Int_0;

	// Token: 0x04006222 RID: 25122
	[NonSerialized]
	public int Int_1;
}
