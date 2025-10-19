using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200047E RID: 1150
public class GClass589 : GInterface12
{
	// Token: 0x1700066A RID: 1642
	// (get) Token: 0x06002621 RID: 9761 RVA: 0x00190295 File Offset: 0x0018E495
	// (set) Token: 0x06002622 RID: 9762 RVA: 0x0019029D File Offset: 0x0018E49D
	public NavGraphVoxel Voxel { get; set; }

	// Token: 0x06002623 RID: 9763 RVA: 0x001902A6 File Offset: 0x0018E4A6
	public void SetPos(Vector3 pos, bool withLogs = false)
	{
	}

	// Token: 0x06002624 RID: 9764 RVA: 0x001902A8 File Offset: 0x0018E4A8
	public int AffectedElements()
	{
		return this.List_0.Count;
	}

	// Token: 0x06002625 RID: 9765 RVA: 0x001902B5 File Offset: 0x0018E4B5
	public int AffectedDoorElements()
	{
		if (this.NavMeshDoorLink_0 == null)
		{
			return 0;
		}
		return this.NavMeshDoorLink_0.Length;
	}

	// Token: 0x06002626 RID: 9766 RVA: 0x001902C9 File Offset: 0x0018E4C9
	public Vector3 GetVoxelPos()
	{
		return this.Voxel.Position;
	}

	// Token: 0x06002627 RID: 9767 RVA: 0x0030D624 File Offset: 0x0030B824
	public void TryDrawAffectionGizmos()
	{
		if (this.Voxel != null)
		{
			this.Voxel.OnDrawGizmos(Color.red, 0.95f);
			Color color = Color.yellow;
			color.a = 0.5f;
			Gizmos.color = color;
			foreach (NavGraphEditorPoint navGraphEditorPoint in this.Voxel.Points)
			{
				Gizmos.DrawSphere(navGraphEditorPoint.Position, 0.3f);
			}
			color = Color.green;
			color.a = 0.5f;
			Gizmos.color = color;
			NavMeshDoorLink[] doorLinks = this.Voxel.DoorLinks;
			for (int i = 0; i < doorLinks.Length; i++)
			{
				Gizmos.DrawCube(doorLinks[i].Close1, new Vector3(0.2f, 1f, 0.2f));
			}
		}
	}

	// Token: 0x06002628 RID: 9768 RVA: 0x0030D710 File Offset: 0x0030B910
	public void method_0()
	{
		if (this.List_0 != null)
		{
			foreach (NavGraphEditorPathValue navGraphEditorPathValue in this.List_0)
			{
				navGraphEditorPathValue.DropCoef();
			}
		}
		if (this.NavMeshDoorLink_0 != null)
		{
			NavMeshDoorLink[] navMeshDoorLink_ = this.NavMeshDoorLink_0;
			for (int i = 0; i < navMeshDoorLink_.Length; i++)
			{
				navMeshDoorLink_[i].DropCoef();
			}
		}
	}

	// Token: 0x06002629 RID: 9769 RVA: 0x001902D6 File Offset: 0x0018E4D6
	public void Dispose()
	{
		this.method_0();
	}

	// Token: 0x04001AAC RID: 6828
	public const float COEF = 100f;

	// Token: 0x04001AAD RID: 6829
	[NonSerialized]
	public List<NavGraphEditorPathValue> List_0 = new List<NavGraphEditorPathValue>();

	// Token: 0x04001AAE RID: 6830
	[NonSerialized]
	public NavMeshDoorLink[] NavMeshDoorLink_0;

	// Token: 0x04001AAF RID: 6831
	[CompilerGenerated]
	[NonSerialized]
	public NavGraphVoxel NavGraphVoxel_0;
}
