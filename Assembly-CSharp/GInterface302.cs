using System;
using UnityEngine;

// Token: 0x02001658 RID: 5720
public interface GInterface302
{
	// Token: 0x17001CC4 RID: 7364
	// (get) Token: 0x0600B5A5 RID: 46501
	float? AverageHeight { get; }

	// Token: 0x17001CC5 RID: 7365
	// (get) Token: 0x0600B5A6 RID: 46502
	float? AverageLength { get; }

	// Token: 0x17001CC6 RID: 7366
	// (get) Token: 0x0600B5A7 RID: 46503
	float? AverageDistance { get; }

	// Token: 0x17001CC7 RID: 7367
	// (get) Token: 0x0600B5A8 RID: 46504
	// (set) Token: 0x0600B5A9 RID: 46505
	Vector3? CurrentMotion { get; set; }

	// Token: 0x17001CC8 RID: 7368
	// (get) Token: 0x0600B5AA RID: 46506
	// (set) Token: 0x0600B5AB RID: 46507
	float VerticalOffset { get; set; }

	// Token: 0x0600B5AC RID: 46508
	void CalculateParameters(GStruct324 data);
}
