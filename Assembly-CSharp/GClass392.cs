using System;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200012C RID: 300
public class GClass392
{
	// Token: 0x060007F4 RID: 2036 RVA: 0x002866F4 File Offset: 0x002848F4
	public GClass392(NavPoint point, Vector3 pos, Vector3 wallDirection, int corePoint)
	{
		this.CorePoint = corePoint;
		this.Id = GClass392.Int_0++;
		this.Pos = pos;
		this.Point = point;
		this.WallDirection = wallDirection;
		Vector3 b = -this.WallDirection * 0.6f;
		Vector3 targetPosition = pos + b;
		b.y = 0f;
		float sqrMagnitude = b.sqrMagnitude;
		NavMeshPath navMeshPath = new NavMeshPath();
		if (NavMesh.CalculatePath(pos, targetPosition, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete)
		{
			Vector3 vector = navMeshPath.corners[navMeshPath.corners.Length - 1];
			Vector3 vector2 = vector - pos;
			if (Mathf.Abs(vector2.y) < 0.2f)
			{
				vector2.y = 0f;
				if (Mathf.Abs(sqrMagnitude - vector2.sqrMagnitude) < 0.01f)
				{
					this.AltPos = new Vector3?(vector);
				}
			}
		}
	}

	// Token: 0x0400071F RID: 1823
	public CoverLevel CoverLevel;

	// Token: 0x04000720 RID: 1824
	public Vector3 FirePosition;

	// Token: 0x04000721 RID: 1825
	public Vector3 PointHit;

	// Token: 0x04000722 RID: 1826
	public Vector3 Pos;

	// Token: 0x04000723 RID: 1827
	public Vector3? AltPos;

	// Token: 0x04000724 RID: 1828
	public Vector3 WallDirection;

	// Token: 0x04000725 RID: 1829
	public int Id;

	// Token: 0x04000726 RID: 1830
	public bool AlwaysGood;

	// Token: 0x04000727 RID: 1831
	public PointWithNeighborType NeighborType;

	// Token: 0x04000728 RID: 1832
	[NonSerialized]
	public static int Int_0;

	// Token: 0x04000729 RID: 1833
	public float MagnitudeForSort;

	// Token: 0x0400072A RID: 1834
	public NavPoint Point;

	// Token: 0x0400072B RID: 1835
	public int CorePoint;
}
