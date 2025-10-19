using System;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000851 RID: 2129
public class GClass954 : CustomYieldInstruction
{
	// Token: 0x17000A77 RID: 2679
	// (get) Token: 0x060044B7 RID: 17591 RVA: 0x001A5675 File Offset: 0x001A3875
	public override bool keepWaiting
	{
		get
		{
			if (this.Bool_0 && Time.frameCount >= this.Int_0)
			{
				this.JobHandle_0.Complete();
			}
			return !this.JobHandle_0.IsCompleted;
		}
	}

	// Token: 0x060044B8 RID: 17592 RVA: 0x001A56A5 File Offset: 0x001A38A5
	public GClass954(JobHandle jobHandle, bool isUsingTempJobAllocator = true)
	{
		this.JobHandle_0 = jobHandle;
		this.Bool_0 = isUsingTempJobAllocator;
		this.Int_0 = Time.frameCount + 4;
	}

	// Token: 0x04003856 RID: 14422
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04003857 RID: 14423
	[NonSerialized]
	public int Int_0;

	// Token: 0x04003858 RID: 14424
	[NonSerialized]
	public JobHandle JobHandle_0;
}
