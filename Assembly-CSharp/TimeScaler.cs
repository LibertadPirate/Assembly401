using System;
using UnityEngine;

// Token: 0x02000749 RID: 1865
public class TimeScaler : MonoBehaviour
{
	// Token: 0x06003E01 RID: 15873 RVA: 0x001A0BF1 File Offset: 0x0019EDF1
	public void Awake()
	{
		this.float_0 = Time.fixedDeltaTime;
	}

	// Token: 0x04003272 RID: 12914
	public bool IgnoreFixedUpdates = true;

	// Token: 0x04003273 RID: 12915
	private float float_0;

	// Token: 0x04003274 RID: 12916
	public Vector2 TimeScaleRange = new Vector2(0.01f, 1f);

	// Token: 0x04003275 RID: 12917
	[Range(0.01f, 1f)]
	public float TimeScale = 1f;
}
