using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009B0 RID: 2480
public interface GInterface59
{
	// Token: 0x17000BDD RID: 3037
	// (get) Token: 0x0600513F RID: 20799
	// (set) Token: 0x06005140 RID: 20800
	bool IsDebugModeEnabled { get; set; }

	// Token: 0x06005141 RID: 20801
	IEnumerable<Camera> GetCameras();

	// Token: 0x06005142 RID: 20802
	IEnumerable<GInterface58> GetBatches();
}
