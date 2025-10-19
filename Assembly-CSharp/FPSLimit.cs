using System;
using UnityEngine;

// Token: 0x020006D4 RID: 1748
public class FPSLimit : MonoBehaviour
{
	// Token: 0x060039F3 RID: 14835 RVA: 0x0019DC23 File Offset: 0x0019BE23
	public void Update()
	{
		if (this.SetFps)
		{
			this.SetFps = false;
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = this.FPS;
		}
	}

	// Token: 0x04002E38 RID: 11832
	public bool SetFps;

	// Token: 0x04002E39 RID: 11833
	public int FPS = -1;
}
