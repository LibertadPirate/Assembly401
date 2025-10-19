using System;
using UnityEngine;

// Token: 0x020008FE RID: 2302
public class TracerController : MonoBehaviour
{
	// Token: 0x06004A51 RID: 19025 RVA: 0x001A9479 File Offset: 0x001A7679
	public void Start()
	{
		this.tracerSystem_0 = GClass870.FindUnityObjectOfType<TracerSystem>();
	}

	// Token: 0x06004A52 RID: 19026 RVA: 0x003A5EA4 File Offset: 0x003A40A4
	public void DrawTracers(EftBulletClass shotResults)
	{
		if (shotResults.PositionHistory.Count == 0)
		{
			return;
		}
		for (int i = 1; i < shotResults.PositionHistory.Count; i++)
		{
			Vector3 start = shotResults.PositionHistory[i - 1];
			Vector3 end = shotResults.PositionHistory[i];
			this.tracerSystem_0.Add(start, end, Color.red, 0.01f, 0.01f);
		}
	}

	// Token: 0x040040A6 RID: 16550
	private TracerSystem tracerSystem_0;
}
