using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000230 RID: 560
[Serializable]
public class NavGraphEditorPath
{
	// Token: 0x06000D8D RID: 3469 RVA: 0x0017E89C File Offset: 0x0017CA9C
	public static NavGraphEditorPath Create(NavGraphEditorPoint from, NavGraphEditorPoint to, float dist, NavGraphContainer container)
	{
		if (from.Id == to.Id)
		{
			Debug.LogError(string.Format("NavGraphEditorPath have same ids:{0}", from.Id));
		}
		return new NavGraphEditorPath(from, to, dist, container);
	}

	// Token: 0x17000365 RID: 869
	// (get) Token: 0x06000D8E RID: 3470 RVA: 0x0017E8CF File Offset: 0x0017CACF
	public float Value
	{
		get
		{
			return this.Dist * this.Float_0;
		}
	}

	// Token: 0x06000D8F RID: 3471 RVA: 0x0029EFCC File Offset: 0x0029D1CC
	public NavGraphEditorPath(NavGraphEditorPoint newPoint, NavGraphEditorPoint prevPoint, float dist, NavGraphContainer container)
	{
		this.Id = container.GetNewId();
		this.To = newPoint;
		this.From = prevPoint;
		this.FromId = this.From.Id;
		this.ToId = this.To.Id;
		this.Dist = dist;
		Debug.DrawRay(this.From.Position, Vector3.up * 20f, Color.yellow, 5f);
		Debug.DrawRay(this.To.Position, Vector3.up * 20f, Color.green, 5f);
		if (this.From.ClosestPointsAsPoints.Contains(this.To))
		{
			Debug.LogError("contains test");
		}
		else
		{
			NavGraphEditorPointWay navGraphEditorPointWay = new NavGraphEditorPointWay(this.To, this.From, this, container.GetNewId());
			NavGraphEditorPointWay navGraphEditorPointWay2 = new NavGraphEditorPointWay(this.From, this.To, this, container.GetNewId());
			this.From.AddWay(navGraphEditorPointWay);
			this.To.AddWay(navGraphEditorPointWay2);
			navGraphEditorPointWay.Reverse = navGraphEditorPointWay2;
			navGraphEditorPointWay2.Reverse = navGraphEditorPointWay;
			navGraphEditorPointWay.TargetPoint = (navGraphEditorPointWay2.StartPoint = this.To);
			navGraphEditorPointWay.StartPoint = (navGraphEditorPointWay2.TargetPoint = this.From);
			NavGraphEditorPointWay navGraphEditorPointWay3 = navGraphEditorPointWay;
			navGraphEditorPointWay2.Path = this;
			navGraphEditorPointWay3.Path = this;
			navGraphEditorPointWay.ReverseId = navGraphEditorPointWay2.Id;
			navGraphEditorPointWay2.ReverseId = navGraphEditorPointWay.Id;
			container.AddWay(navGraphEditorPointWay);
			container.AddWay(navGraphEditorPointWay2);
		}
		container.AddPath(this);
	}

	// Token: 0x06000D90 RID: 3472 RVA: 0x0017E8DE File Offset: 0x0017CADE
	public Vector3 MidPos()
	{
		return (this.To.Position + this.From.Position) / 2f;
	}

	// Token: 0x06000D91 RID: 3473 RVA: 0x0017E905 File Offset: 0x0017CB05
	public void SetBaseCoef()
	{
		this.Float_0 = 1f;
	}

	// Token: 0x06000D92 RID: 3474 RVA: 0x0029F180 File Offset: 0x0029D380
	public void DropCoef(float coef)
	{
		float float_ = this.Float_0 / coef;
		this.Float_0 = float_;
	}

	// Token: 0x06000D93 RID: 3475 RVA: 0x0029F1A0 File Offset: 0x0029D3A0
	public void SetCoef(float coef)
	{
		float float_ = this.Float_0 * coef;
		this.Float_0 = float_;
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x0017E912 File Offset: 0x0017CB12
	public void SetDoorLinkForOpenState(NavMeshDoorLink link)
	{
		this.DoorLinkId = link.Id;
		link.ShallTryInteract = true;
		link.ConnectedNavGraphPathOpenStateId = this.Id;
	}

	// Token: 0x06000D95 RID: 3477 RVA: 0x0017E933 File Offset: 0x0017CB33
	public void SetDoorLinkForCloseState(NavMeshDoorLink link)
	{
		this.DoorLinkId = link.Id;
		link.ConnectedNavGraphPathCloseStateId = this.Id;
	}

	// Token: 0x06000D96 RID: 3478 RVA: 0x0029F1C0 File Offset: 0x0029D3C0
	public void DrawGizmosSelected(Vector3 up)
	{
		float num = 1f;
		float max = 100f;
		float t = (Mathf.Clamp(this.Float_0, num, max) - num) / 99f;
		Color color = Color.Lerp(Color.green, Color.red, t);
		color.a = 0.7f;
		Gizmos.color = color;
		Gizmos.DrawLine(this.From.Position + up, this.To.Position + up);
		if (this.DoorLinkId > 0)
		{
			Gizmos.color = Color.yellow;
			Gizmos.DrawLine(this.From.Position + up * 1.1f, this.To.Position + up * 1.1f);
		}
	}

	// Token: 0x04000BAD RID: 2989
	public int FromId;

	// Token: 0x04000BAE RID: 2990
	public int ToId;

	// Token: 0x04000BAF RID: 2991
	public float Dist;

	// Token: 0x04000BB0 RID: 2992
	public int Id;

	// Token: 0x04000BB1 RID: 2993
	[NonSerialized]
	public NavGraphEditorPoint From;

	// Token: 0x04000BB2 RID: 2994
	[NonSerialized]
	public NavGraphEditorPoint To;

	// Token: 0x04000BB3 RID: 2995
	[NonSerialized]
	public HashSet<NavGraphEditorPoint> WaysTo = new HashSet<NavGraphEditorPoint>();

	// Token: 0x04000BB4 RID: 2996
	public int DoorLinkId = -1;

	// Token: 0x04000BB5 RID: 2997
	[NonSerialized]
	public float Float_0 = 1f;
}
