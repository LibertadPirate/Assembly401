using System;
using UnityEngine;

// Token: 0x020003F4 RID: 1012
public class GClass552
{
	// Token: 0x06002120 RID: 8480 RVA: 0x002FB660 File Offset: 0x002F9860
	public void DebugDraw()
	{
		Debug.DrawRay(this.BotPosAtStart, Vector3.up * 10f, Color.red, 5f);
		Vector3 point = this.Path.GetPoint(0);
		Vector3 vector = this.Path.LastCorner();
		Debug.DrawRay(this.Path.GetPoint(0), Vector3.up * 15f, Color.yellow, 5f);
		this.Path.DrawDebugWay(0.7f);
		float num = Time.time - this.CreateTime;
		Debug.LogError(string.Format("Last period:{0}", num));
		Debug.LogError("Info:" + this.Path.DebugInfo);
		Debug.LogError("CallstackPathComeFrom:" + this.CallstackPathComeFrom);
		Debug.LogError(string.Format("From:{0} last:{1}", point, vector));
	}

	// Token: 0x0400178D RID: 6029
	public Vector3 BotPosAtStart;

	// Token: 0x0400178E RID: 6030
	public BotCurrentPathAbstractClass Path;

	// Token: 0x0400178F RID: 6031
	public float CreateTime;

	// Token: 0x04001790 RID: 6032
	public string CallstackPathComeFrom;
}
