using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004F7 RID: 1271
public class NavMeshCutGroup : MonoBehaviour
{
	// Token: 0x06002A04 RID: 10756 RVA: 0x0031E9CC File Offset: 0x0031CBCC
	public bool HaveFreeToCut(NavMeshCutElement element)
	{
		if (element.IsCut)
		{
			return true;
		}
		int num = 0;
		for (int i = 0; i < this._elements.Count; i++)
		{
			if (this._elements[i].IsCut)
			{
				num++;
			}
		}
		return num < this._elements.Count - 1;
	}

	// Token: 0x06002A05 RID: 10757 RVA: 0x0019290D File Offset: 0x00190B0D
	public void OnDrawGizmosSelected()
	{
		this.DrawGizmo();
	}

	// Token: 0x06002A06 RID: 10758 RVA: 0x0031EA24 File Offset: 0x0031CC24
	public void DrawGizmo()
	{
		Gizmos.color = Color.yellow;
		for (int i = 0; i < this._elements.Count; i++)
		{
			NavMeshCutElement navMeshCutElement = this._elements[i];
			Gizmos.DrawWireSphere(navMeshCutElement.Position, 0.2f);
			Gizmos.DrawWireSphere(navMeshCutElement.Position, 0.3f);
		}
		for (int j = 0; j < this._elements.Count; j++)
		{
			for (int k = j; k < this._elements.Count; k++)
			{
				NavMeshCutElement navMeshCutElement2 = this._elements[j];
				NavMeshCutElement navMeshCutElement3 = this._elements[k];
				Gizmos.DrawLine(navMeshCutElement2.Position, navMeshCutElement3.Position);
			}
		}
	}

	// Token: 0x06002A07 RID: 10759 RVA: 0x0031EAD4 File Offset: 0x0031CCD4
	public bool UnCutOldest()
	{
		if (this.list_0.Count > 0)
		{
			NavMeshCutElement element = this.list_0[0];
			this.UnCut(element);
			return true;
		}
		return false;
	}

	// Token: 0x06002A08 RID: 10760 RVA: 0x00192915 File Offset: 0x00190B15
	public void Cut(NavMeshCutElement element)
	{
		this.list_0.Add(element);
		element.Obstacle.carving = true;
		element.SetUncutTime();
	}

	// Token: 0x06002A09 RID: 10761 RVA: 0x00192935 File Offset: 0x00190B35
	public void UnCut(NavMeshCutElement element)
	{
		this.list_0.Remove(element);
		element.Obstacle.carving = false;
	}

	// Token: 0x0400218C RID: 8588
	public List<NavMeshCutElement> _elements = new List<NavMeshCutElement>();

	// Token: 0x0400218D RID: 8589
	private List<NavMeshCutElement> list_0 = new List<NavMeshCutElement>();
}
