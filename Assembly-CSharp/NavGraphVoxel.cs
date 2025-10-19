using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000235 RID: 565
[Serializable]
public class NavGraphVoxel : NavGraphVoxelBase
{
	// Token: 0x06000DBE RID: 3518 RVA: 0x0029F4BC File Offset: 0x0029D6BC
	public NavGraphVoxel(Vector3 pos, int indexX, int indexY, int indexZ, int id) : base(pos, indexX, indexY, indexZ, id)
	{
	}

	// Token: 0x06000DBF RID: 3519 RVA: 0x0017EBD7 File Offset: 0x0017CDD7
	public void AddPoint(NavGraphEditorPoint newPoint)
	{
		this.Points.Add(newPoint);
		this.PointsIds.Add(newPoint.Id);
	}

	// Token: 0x06000DC0 RID: 3520 RVA: 0x0029F510 File Offset: 0x0029D710
	public NavGraphEditorPoint GetClosestPoint(Vector3 crn, out float sDist, int excuedPoint = -1)
	{
		sDist = float.MaxValue;
		if (this.Points.Count == 0)
		{
			return null;
		}
		NavGraphEditorPoint result = null;
		foreach (NavGraphEditorPoint navGraphEditorPoint in this.Points)
		{
			if (excuedPoint <= 0 || navGraphEditorPoint.Id != excuedPoint)
			{
				float sqrMagnitude = (navGraphEditorPoint.Position - crn).sqrMagnitude;
				if (sqrMagnitude < sDist)
				{
					sDist = sqrMagnitude;
					result = navGraphEditorPoint;
				}
			}
		}
		return result;
	}

	// Token: 0x06000DC1 RID: 3521 RVA: 0x0017EBF6 File Offset: 0x0017CDF6
	public Vector3 GetSize()
	{
		return new Vector3(10f, 5f, 10f);
	}

	// Token: 0x06000DC2 RID: 3522 RVA: 0x0029F5A4 File Offset: 0x0029D7A4
	public void OnDrawGizmos(Color color, float sizeCoef = 1f)
	{
		Gizmos.color = color;
		Vector3 size = this.GetSize();
		Gizmos.DrawWireCube(this.Position + size * 0.5f, size * sizeCoef);
		Gizmos.DrawWireCube(this.Position, Vector3.one * 0.01f);
		if (this.DoorLinks != null)
		{
			foreach (NavMeshDoorLink navMeshDoorLink in this.DoorLinks)
			{
				Gizmos.color = Color.yellow;
				Gizmos.DrawWireCube(navMeshDoorLink.Close1, new Vector3(0.1f, 2f, 0.1f));
			}
		}
	}

	// Token: 0x06000DC3 RID: 3523 RVA: 0x0017EC0C File Offset: 0x0017CE0C
	public void AddNeightbourhood(NavGraphVoxel voxeles)
	{
		this.Neightbourhoods.Add(voxeles);
		this.NeightbourhoodsIds.Add((int)voxeles.Id);
	}

	// Token: 0x06000DC4 RID: 3524 RVA: 0x0029F644 File Offset: 0x0029D844
	public override string ToString()
	{
		return string.Format("Voxel:{0} X:{1} Y:{2} Z:{3}", new object[]
		{
			this.Position,
			this.IndexX,
			this.IndexY,
			this.IndexZ
		});
	}

	// Token: 0x06000DC5 RID: 3525 RVA: 0x0017EC2B File Offset: 0x0017CE2B
	public void RemovePoint(NavGraphEditorPoint point)
	{
		this.Points.Remove(point);
		this.PointsIds.Remove(point.Id);
	}

	// Token: 0x04000BD4 RID: 3028
	[NonSerialized]
	public List<NavGraphEditorPoint> Points = new List<NavGraphEditorPoint>();

	// Token: 0x04000BD5 RID: 3029
	[NonSerialized]
	public List<NavGraphEditorPathValue> Pathes = new List<NavGraphEditorPathValue>();

	// Token: 0x04000BD6 RID: 3030
	[NonSerialized]
	public List<NavGraphVoxel> Neightbourhoods = new List<NavGraphVoxel>();

	// Token: 0x04000BD7 RID: 3031
	public NavMeshDoorLink[] DoorLinks;

	// Token: 0x04000BD8 RID: 3032
	public NavMeshDoorLink[] DoorLinksAffected;

	// Token: 0x04000BD9 RID: 3033
	public List<int> PointsIds = new List<int>();

	// Token: 0x04000BDA RID: 3034
	public List<int> NeightbourhoodsIds = new List<int>();
}
