using System;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020004F6 RID: 1270
public class NavMeshCutElement : MonoBehaviour
{
	// Token: 0x1700071E RID: 1822
	// (get) Token: 0x060029FB RID: 10747 RVA: 0x0019286C File Offset: 0x00190A6C
	public bool IsCut
	{
		get
		{
			return this.Obstacle.carving;
		}
	}

	// Token: 0x1700071F RID: 1823
	// (get) Token: 0x060029FC RID: 10748 RVA: 0x00192879 File Offset: 0x00190A79
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x060029FD RID: 10749 RVA: 0x0031E97C File Offset: 0x0031CB7C
	public bool TryCut()
	{
		if (this.HaveFreeToCut())
		{
			if (this.Obstacle.carving)
			{
				return true;
			}
			this.Group.Cut(this);
			return true;
		}
		else
		{
			if (this.Group.UnCutOldest())
			{
				this.Group.Cut(this);
				return true;
			}
			return false;
		}
	}

	// Token: 0x060029FE RID: 10750 RVA: 0x00192886 File Offset: 0x00190A86
	public void Update()
	{
		if (!this.Obstacle.carving)
		{
			return;
		}
		if (this.float_0 < Time.time)
		{
			this.Group.UnCut(this);
		}
	}

	// Token: 0x060029FF RID: 10751 RVA: 0x001928AF File Offset: 0x00190AAF
	public bool HaveFreeToCut()
	{
		return this.Group.HaveFreeToCut(this);
	}

	// Token: 0x06002A00 RID: 10752 RVA: 0x001928BD File Offset: 0x00190ABD
	public void OnDrawGizmosSelected()
	{
		if (this.Group != null)
		{
			this.Group.DrawGizmo();
		}
	}

	// Token: 0x06002A01 RID: 10753 RVA: 0x001928D8 File Offset: 0x00190AD8
	public bool IsInside(Vector3 pos)
	{
		return GClass369.PointInOABB(pos, this.Collider);
	}

	// Token: 0x06002A02 RID: 10754 RVA: 0x001928E6 File Offset: 0x00190AE6
	public void SetUncutTime()
	{
		this.float_0 = Time.time + this.CutPeriodSec;
	}

	// Token: 0x04002187 RID: 8583
	public NavMeshCutGroup Group;

	// Token: 0x04002188 RID: 8584
	public NavMeshObstacle Obstacle;

	// Token: 0x04002189 RID: 8585
	public BoxCollider Collider;

	// Token: 0x0400218A RID: 8586
	private float float_0;

	// Token: 0x0400218B RID: 8587
	public float CutPeriodSec = 300f;
}
