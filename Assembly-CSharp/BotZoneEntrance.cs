using System;
using UnityEngine;

// Token: 0x02000223 RID: 547
[Serializable]
public class BotZoneEntrance
{
	// Token: 0x06000D3F RID: 3391 RVA: 0x0017E5F6 File Offset: 0x0017C7F6
	public BotZoneEntrance(Vector3 center, int connectedAreaId, Vector3 pointOutSide, Vector3 pointInside)
	{
		this.PointInside = pointInside;
		this.PointOutSide = pointOutSide;
		this.CenterPoint = center;
		this.ConnectedAreaId = connectedAreaId;
	}

	// Token: 0x06000D40 RID: 3392 RVA: 0x0029CB5C File Offset: 0x0029AD5C
	public void DrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawSphere(this.CenterPoint, 0.5f);
		Gizmos.DrawWireSphere(this.CenterPoint, 0.52f);
		Gizmos.color = new Color(1f, 0.5f, 0.1f);
		Gizmos.DrawLine(this.CenterPoint, this.PointInside);
		Gizmos.DrawSphere(this.PointInside, 0.2f);
		Gizmos.DrawWireSphere(this.PointInside, 0.22f);
		Gizmos.color = new Color(1f, 0.1f, 0.5f);
		Gizmos.DrawLine(this.CenterPoint, this.PointOutSide);
		Gizmos.DrawSphere(this.PointOutSide, 0.2f);
		Gizmos.DrawWireSphere(this.PointOutSide, 0.22f);
	}

	// Token: 0x04000B76 RID: 2934
	public Vector3 PointOutSide;

	// Token: 0x04000B77 RID: 2935
	public Vector3 PointInside;

	// Token: 0x04000B78 RID: 2936
	public Vector3 CenterPoint;

	// Token: 0x04000B79 RID: 2937
	public int ConnectedAreaId;

	// Token: 0x04000B7A RID: 2938
	public int Id;
}
