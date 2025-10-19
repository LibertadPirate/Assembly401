using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020004E3 RID: 1251
public class AIPlaceInfoHalloweenCircle : AIPlaceInfoLogic
{
	// Token: 0x060029A9 RID: 10665 RVA: 0x0031D470 File Offset: 0x0031B670
	public override void EditorCheck()
	{
		if (this.CenterPoint == null)
		{
			Debug.LogError("AIPlaceInfoHalloweenCircle error. CenterPoint == null. Holder: " + base.transform.name + " ");
			return;
		}
		if (this.CastPoints != null && this.CastPoints.Count > 0)
		{
			this.method_0(this.CenterPoint);
			foreach (Transform castPoint in this.CastPoints)
			{
				this.method_0(castPoint);
			}
			foreach (Transform transform in this.CastPoints)
			{
				Vector3[] array;
				if (!BotPathFinderClass.FindPath(transform.position, this.CenterPoint.position, out array))
				{
					Debug.LogError("AIPlaceInfoHalloweenCircle error. WRONG WAY FROM " + this.method_1(transform) + " to center. Holder: " + base.transform.name);
				}
				if (AICorePointHolder.GetAnyPointToConnect(transform.position) == null)
				{
					Debug.LogError("AIPlaceInfoHalloweenCircle error. WRONG WAY FROM (corePoint == null) " + this.method_1(transform) + " to ANY core point. Holder: " + base.transform.name);
				}
			}
			base.EditorCheck();
			return;
		}
		Debug.LogError("AIPlaceInfoHalloweenCircle error.CastPoints == null || CastPoints.Count <= 0. Holder: " + this.method_1(base.transform) + " ");
	}

	// Token: 0x060029AA RID: 10666 RVA: 0x0031D5FC File Offset: 0x0031B7FC
	public void method_0(Transform castPoint)
	{
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(castPoint.position, out navMeshHit, 1f, -1))
		{
			castPoint.position = navMeshHit.position;
			return;
		}
		Debug.LogError(string.Concat(new string[]
		{
			"AIPlaceInfoHalloweenCircle error. ",
			this.method_1(castPoint),
			" of ",
			base.transform.name,
			" NOT at navmesh "
		}));
	}

	// Token: 0x060029AB RID: 10667 RVA: 0x0031D66C File Offset: 0x0031B86C
	public string method_1(Transform go)
	{
		string str = (base.transform.parent != null) ? base.transform.parent.name : "no parent";
		return go.name + " parent:" + str;
	}

	// Token: 0x060029AC RID: 10668 RVA: 0x00192407 File Offset: 0x00190607
	public void OnDrawGizmosSelected()
	{
		if (this.AlwaysDraw)
		{
			return;
		}
		this.method_2();
	}

	// Token: 0x060029AD RID: 10669 RVA: 0x00192418 File Offset: 0x00190618
	public void OnDrawGizmos()
	{
		if (!this.AlwaysDraw)
		{
			return;
		}
		this.method_2();
	}

	// Token: 0x060029AE RID: 10670 RVA: 0x0031D6B8 File Offset: 0x0031B8B8
	public void method_2()
	{
		Gizmos.color = Color.yellow;
		if (this.CenterPoint != null)
		{
			Gizmos.DrawSphere(this.CenterPoint.position, 0.3f);
		}
		Gizmos.color = Color.blue;
		foreach (Transform transform in this.CastPoints)
		{
			if (transform != null)
			{
				Gizmos.DrawLine(transform.position, this.CenterPoint.position);
				Gizmos.DrawSphere(transform.position, 0.3f);
			}
		}
	}

	// Token: 0x04002141 RID: 8513
	public Transform CenterPoint;

	// Token: 0x04002142 RID: 8514
	public List<Transform> CastPoints;

	// Token: 0x04002143 RID: 8515
	public List<Vector3> CoverPoints;

	// Token: 0x04002144 RID: 8516
	public bool AlwaysDraw;
}
