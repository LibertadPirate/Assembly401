using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200023A RID: 570
public class GClass420
{
	// Token: 0x06000DF8 RID: 3576 RVA: 0x0029FE20 File Offset: 0x0029E020
	public static void DrawWayGizmos(IPositionPoint[] way, int restrict = 900)
	{
		if (way == null)
		{
			return;
		}
		IPositionPoint positionPoint = way[way.Length - 1];
		IPositionPoint positionPoint2 = way[0];
		Vector3 b = Vector3.up * 0.8f;
		Gizmos.color = Color.cyan;
		Vector3 center = positionPoint.Position + b;
		Gizmos.DrawSphere(center, 0.2f);
		Gizmos.DrawSphere(center, 0.1f);
		Gizmos.color = Color.yellow;
		Vector3 center2 = positionPoint2.Position + b;
		Gizmos.DrawSphere(center2, 0.2f);
		Gizmos.DrawSphere(center2, 0.1f);
		for (int i = 0; i < way.Length - 1; i++)
		{
			if (i > restrict)
			{
				return;
			}
			IPositionPoint positionPoint3 = way[i];
			IPositionPoint positionPoint4 = way[i + 1];
			Gizmos.color = Color.cyan;
			Gizmos.DrawLine(positionPoint3.Position + b, positionPoint4.Position + b);
		}
	}

	// Token: 0x06000DF9 RID: 3577 RVA: 0x0017EED2 File Offset: 0x0017D0D2
	public static int smethod_0()
	{
		GClass420.Int_0++;
		return GClass420.Int_0;
	}

	// Token: 0x06000DFA RID: 3578 RVA: 0x0029FEE8 File Offset: 0x0029E0E8
	public bool GetWayPoints(NavGraphEditorPoint beginPoint, NavGraphEditorPoint endPoint, out NavGraphEditorPoint[] wayOut, bool disableLogs = false)
	{
		GClass420.Int_0 = GClass420.smethod_0();
		bool flag = GClass398.Instance.IsTraceEnable();
		if (disableLogs)
		{
			flag = false;
		}
		this.NavGraphEditorPoint_1 = beginPoint;
		this.NavGraphEditorPoint_2 = endPoint;
		this.Int_1 = GClass420.Int_0;
		GClass416 gclass = new GClass416(this.Int_1);
		this.Gclass422_0.Enqueue(0f, beginPoint);
		int num = 0;
		while (this.Gclass422_0.Count > 0)
		{
			num++;
			NavGraphEditorPoint navGraphEditorPoint = this.Gclass422_0.Dequeue();
			if (flag)
			{
				gclass.AddStep(num, navGraphEditorPoint);
			}
			this.method_6(navGraphEditorPoint, this.Int_1);
			float num2 = this.method_4(navGraphEditorPoint);
			for (int i = 0; i < navGraphEditorPoint.ClosestPointsWaysArray.Count; i++)
			{
				if (flag)
				{
					gclass.TestNeighbour(i);
				}
				NavGraphEditorPointWay navGraphEditorPointWay = navGraphEditorPoint.ClosestPointsWaysArray[i];
				NavGraphEditorPoint targetPoint = navGraphEditorPointWay.TargetPoint;
				bool flag2 = this.method_5(targetPoint, this.Int_1);
				if (flag)
				{
					gclass.TestNeighbourVisited(targetPoint, flag2);
				}
				if (!flag2)
				{
					float num3 = -this.method_2(navGraphEditorPointWay, endPoint.Position);
					this.Gclass422_0.Enqueue(num3, targetPoint);
					this.method_6(targetPoint, this.Int_1);
					targetPoint.nodeFrom = navGraphEditorPoint;
					this.method_3(targetPoint, num2 + navGraphEditorPointWay.Value);
					if (flag)
					{
						gclass.TestNeighbourHeuristic(targetPoint, num3);
					}
				}
				if (targetPoint.Id == endPoint.Id)
				{
					if (flag)
					{
						gclass.Finish();
					}
					NavGraphEditorPoint[] array = this.method_0(targetPoint, beginPoint);
					wayOut = array;
					return true;
				}
			}
		}
		wayOut = null;
		return false;
	}

	// Token: 0x06000DFB RID: 3579 RVA: 0x002A0080 File Offset: 0x0029E280
	public void OnDrawGizmosSelected()
	{
		IPositionPoint[] navGraphEditorPoint_ = this.NavGraphEditorPoint_0;
		GClass420.DrawWayGizmos(navGraphEditorPoint_, 900);
	}

	// Token: 0x06000DFC RID: 3580 RVA: 0x0017EEE5 File Offset: 0x0017D0E5
	public float CalcDist()
	{
		return this.Float_0;
	}

	// Token: 0x06000DFD RID: 3581 RVA: 0x002A00A0 File Offset: 0x0029E2A0
	public NavGraphEditorPoint[] method_0(NavGraphEditorPoint lastNode, NavGraphEditorPoint firstNode)
	{
		try
		{
			this.List_0.Clear();
			NavGraphEditorPoint navGraphEditorPoint = lastNode;
			float num = this.method_4(navGraphEditorPoint);
			while (num > 0f)
			{
				if (navGraphEditorPoint == firstNode)
				{
					break;
				}
				this.List_0.Add(navGraphEditorPoint);
				NavGraphEditorPoint nodeFrom = navGraphEditorPoint.nodeFrom;
				float num2 = this.method_4(nodeFrom);
				navGraphEditorPoint = nodeFrom;
				num = num2;
				this.Float_0 += num;
			}
			this.List_0.Add(navGraphEditorPoint);
			this.List_0.Reverse();
			this.NavGraphEditorPoint_0 = this.List_0.ToArray();
			return this.NavGraphEditorPoint_0;
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("can't RestorePath lastNode:{0}  firstNode:{1}   error:{2}", lastNode.Id, firstNode.Id, arg));
		}
		return null;
	}

	// Token: 0x06000DFE RID: 3582 RVA: 0x0017EEED File Offset: 0x0017D0ED
	public float method_1(NavGraphEditorPointWay node, Vector3 targetPosition)
	{
		return Vector3.Distance(node.TargetPoint.Position, targetPosition);
	}

	// Token: 0x06000DFF RID: 3583 RVA: 0x002A016C File Offset: 0x0029E36C
	public float method_2(NavGraphEditorPointWay node, Vector3 targetPosition)
	{
		float num = Vector3.Distance(node.TargetPoint.Position, targetPosition);
		float value = node.Value;
		return num + value;
	}

	// Token: 0x06000E00 RID: 3584 RVA: 0x0017EF00 File Offset: 0x0017D100
	public void method_3(NavGraphEditorPoint neighbour, float length)
	{
		neighbour.pathLength = length;
	}

	// Token: 0x06000E01 RID: 3585 RVA: 0x0017EF09 File Offset: 0x0017D109
	public float method_4(NavGraphEditorPoint currentNode)
	{
		return currentNode.pathLength;
	}

	// Token: 0x06000E02 RID: 3586 RVA: 0x0017EF11 File Offset: 0x0017D111
	public bool method_5(NavGraphEditorPoint currentNode, int searchId)
	{
		return currentNode.SearchWayId == searchId;
	}

	// Token: 0x06000E03 RID: 3587 RVA: 0x0017EF1C File Offset: 0x0017D11C
	public void method_6(NavGraphEditorPoint currentNode, int searchId)
	{
		currentNode.SearchWayId = searchId;
	}

	// Token: 0x04000BFA RID: 3066
	[NonSerialized]
	public static int Int_0;

	// Token: 0x04000BFB RID: 3067
	[NonSerialized]
	public List<NavGraphEditorPoint> List_0 = new List<NavGraphEditorPoint>();

	// Token: 0x04000BFC RID: 3068
	[NonSerialized]
	public NavGraphEditorPoint[] NavGraphEditorPoint_0;

	// Token: 0x04000BFD RID: 3069
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000BFE RID: 3070
	[NonSerialized]
	public GClass422<NavGraphEditorPoint> Gclass422_0 = new GClass422<NavGraphEditorPoint>();

	// Token: 0x04000BFF RID: 3071
	[NonSerialized]
	public int Int_1 = 1;

	// Token: 0x04000C00 RID: 3072
	[NonSerialized]
	public NavGraphEditorPoint NavGraphEditorPoint_1;

	// Token: 0x04000C01 RID: 3073
	[NonSerialized]
	public NavGraphEditorPoint NavGraphEditorPoint_2;
}
