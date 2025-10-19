using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000217 RID: 535
public class AITriangleData : MonoBehaviour
{
	// Token: 0x1700034E RID: 846
	// (get) Token: 0x06000CBD RID: 3261 RVA: 0x0017E0FD File Offset: 0x0017C2FD
	public int LastUsedId
	{
		get
		{
			return this._idIndex;
		}
	}

	// Token: 0x06000CBE RID: 3262 RVA: 0x0017E105 File Offset: 0x0017C305
	public int GetId()
	{
		this._idIndex++;
		return this._idIndex;
	}

	// Token: 0x06000CBF RID: 3263 RVA: 0x0029A2E4 File Offset: 0x002984E4
	public static AITriangleData CreateOrFind(bool withClear)
	{
		AITriangleData aitriangleData = UnityEngine.Object.FindObjectOfType<AITriangleData>();
		if (aitriangleData != null)
		{
			if (withClear)
			{
				aitriangleData.Clear();
			}
		}
		else
		{
			aitriangleData = new GameObject("AITriangleData").AddComponent<AITriangleData>();
			BotZone botZone = UnityEngine.Object.FindObjectOfType<BotZone>();
			aitriangleData.transform.SetParent(botZone.gameObject.transform);
			aitriangleData.transform.SetParent(null);
		}
		aitriangleData.transform.SetAsFirstSibling();
		return aitriangleData;
	}

	// Token: 0x06000CC0 RID: 3264 RVA: 0x0029A350 File Offset: 0x00298550
	public void OnDrawGizmosSelected()
	{
		if (!this.Restored)
		{
			return;
		}
		int num = this.DistDraw * this.DistDraw;
		Vector3 position = Camera.current.transform.position;
		if (this.DrawPoints)
		{
			int num2 = 0;
			float radius = 0.1f;
			foreach (NavPoint navPoint in this.Points)
			{
				float sqrMagnitude = (navPoint.Pos - position).sqrMagnitude;
				num2++;
				if (sqrMagnitude < (float)num)
				{
					Vector3 vector = this.DrawWithIndex ? (navPoint.Pos + (float)num2 * this.vector3_0) : (navPoint.Pos + this.vector3_0);
					bool flag = false;
					bool flag2 = false;
					if (this.DrawPointsWithEdges)
					{
						radius = 0.01f;
						flag = (navPoint.Edges.Count > 0);
						int num3 = 0;
						foreach (NavEdge navEdge in navPoint.Edges)
						{
							Vector3 vector2 = navEdge.GetOther(navPoint).Pos - navPoint.Pos;
							float magnitude = vector2.magnitude;
							if (!(flag2 = (magnitude <= 0f)))
							{
								vector2 = GClass855.NormalizeFastSelf(vector2);
								Gizmos.DrawRay(vector + Vector3.up * (float)num3 * 0.004f, vector2 * 0.4f * magnitude);
								num3++;
							}
						}
					}
					if (flag2)
					{
						Gizmos.color = Color.red;
					}
					else
					{
						Gizmos.color = (flag ? Color.cyan : Color.blue);
					}
					Gizmos.DrawSphere(vector, radius);
				}
			}
		}
		if (this.DrawEdges)
		{
			int num4 = 0;
			foreach (NavEdge navEdge2 in this.Edge)
			{
				float sqrMagnitude2 = ((navEdge2.Point1.Pos + navEdge2.Point2.Pos) * 0.5f - position).sqrMagnitude;
				num4++;
				if (sqrMagnitude2 < (float)num)
				{
					Gizmos.color = ((navEdge2.Pair != null) ? Color.green : Color.yellow);
					if (this.DrawWithIndex)
					{
						Gizmos.DrawLine(navEdge2.Point1.Pos + this.vector3_1 * (float)num4, navEdge2.Point2.Pos + this.vector3_1 * (float)num4);
					}
					else
					{
						Gizmos.DrawLine(navEdge2.Point1.Pos + this.vector3_1, navEdge2.Point2.Pos + this.vector3_1);
					}
				}
			}
		}
		if (this.DrawTriags)
		{
			int num5 = 0;
			foreach (NavTriangle navTriangle in this.Triangles)
			{
				if ((navTriangle.Position - position).sqrMagnitude < (float)num)
				{
					num5++;
					foreach (NavEdge navEdge3 in navTriangle.NavEgdes)
					{
						Gizmos.color = ((navEdge3.Pair != null) ? Color.green : Color.yellow);
						if (this.DrawWithIndex)
						{
							Gizmos.DrawLine(navEdge3.Point1.Pos + this.vector3_2 * (float)num5, navEdge3.Point2.Pos + this.vector3_2 * (float)num5);
						}
						else
						{
							Gizmos.DrawLine(navEdge3.Point1.Pos + this.vector3_2, navEdge3.Point2.Pos + this.vector3_2);
						}
					}
				}
			}
		}
		if (this.DrawCounters && this.Counters != null && this.Counters.Counters.Count > 0)
		{
			Gizmos.color = Color.red;
			foreach (TriangleCounter triangleCounter in this.Counters.Counters)
			{
				NavPoint navPoint2 = this.dictionary_0[triangleCounter.Points[0]];
				if ((navPoint2.Pos - position).sqrMagnitude < (float)num)
				{
					int num6 = 0;
					NavPoint navPoint3 = this.dictionary_0[triangleCounter.Points[triangleCounter.Points.Count - 1]];
					Gizmos.DrawLine(navPoint2.Pos + this.vector3_3, navPoint3.Pos + this.vector3_3);
					for (int i = 0; i < triangleCounter.Points.Count - 1; i++)
					{
						num6++;
						navPoint2 = this.dictionary_0[triangleCounter.Points[i]];
						navPoint3 = this.dictionary_0[triangleCounter.Points[i + 1]];
						if (this.DrawWithIndex)
						{
							Vector3 a = Vector3.up * 0.1f;
							Gizmos.DrawLine(navPoint2.Pos + this.vector3_3 + a * (float)(num6 - 1), navPoint3.Pos + this.vector3_3 + a * (float)num6);
						}
						else
						{
							Gizmos.DrawLine(navPoint2.Pos + this.vector3_3, navPoint3.Pos + this.vector3_3);
						}
					}
				}
			}
		}
	}

	// Token: 0x06000CC1 RID: 3265 RVA: 0x0029AA10 File Offset: 0x00298C10
	public void Clear()
	{
		this.Restored = false;
		this.goodAddsToCutList = 0;
		this.wrongAddsToCutList = 0;
		this._idIndex = 0;
		this.dictionary_1.Clear();
		this.dictionary_2.Clear();
		this.dictionary_0.Clear();
		this.Triangles.Clear();
		this.Points.Clear();
		this.Edge.Clear();
		TriangleCounters counters = this.Counters;
		if (counters == null)
		{
			return;
		}
		counters.Clear();
	}

	// Token: 0x06000CC2 RID: 3266 RVA: 0x0017E11B File Offset: 0x0017C31B
	public void SetDictionaries(Dictionary<int, NavPoint> dcPoints, Dictionary<int, NavEdge> dcEdge, Dictionary<int, NavTriangle> dcTriangles)
	{
		this.dictionary_1 = dcTriangles;
		this.dictionary_0 = dcPoints;
		this.dictionary_2 = dcEdge;
		this.Restored = true;
	}

	// Token: 0x06000CC3 RID: 3267 RVA: 0x0029AA8C File Offset: 0x00298C8C
	public void DeleteTriangle(NavTriangle triagToDel)
	{
		this.Triangles.Remove(triagToDel);
		this.dictionary_1.Remove(triagToDel.Id);
		foreach (NavEdge navEdge in triagToDel.NavEgdes)
		{
			this.dictionary_2.Remove(navEdge.Id);
			this.Edge.Remove(navEdge);
			if (navEdge.Pair != null)
			{
				navEdge.Pair.Pair = null;
			}
			navEdge.MarkDeleted();
			HashSet<NavEdge> edges = navEdge.Point1.Edges;
			if (edges != null)
			{
				edges.Remove(navEdge);
			}
			HashSet<NavEdge> edges2 = navEdge.Point2.Edges;
			if (edges2 != null)
			{
				edges2.Remove(navEdge);
			}
		}
	}

	// Token: 0x06000CC4 RID: 3268 RVA: 0x0029AB64 File Offset: 0x00298D64
	public void AddTriag(NavTriangle trianlge)
	{
		this.Triangles.Add(trianlge);
		this.Edge.AddRange(trianlge.NavEgdes);
		foreach (NavEdge navEdge in trianlge.NavEgdes)
		{
			this.dictionary_2.Add(navEdge.Id, navEdge);
		}
	}

	// Token: 0x06000CC5 RID: 3269 RVA: 0x0017E139 File Offset: 0x0017C339
	public NavPoint GetPointNew(Vector3 pos)
	{
		return new NavPoint(this.GetId(), pos);
	}

	// Token: 0x06000CC6 RID: 3270 RVA: 0x0029ABE0 File Offset: 0x00298DE0
	public NavPoint GetPoint(int id)
	{
		NavPoint result;
		if (this.dictionary_0.TryGetValue(id, out result))
		{
			return result;
		}
		Debug.LogError(string.Format("can't find nav point id:{0}.   _dcPoints:{1}", id, this.dictionary_0.Count));
		return this.dictionary_0[id];
	}

	// Token: 0x06000CC7 RID: 3271 RVA: 0x0029AC30 File Offset: 0x00298E30
	public NavEdge GetEdge(int index)
	{
		NavEdge result;
		if (this.dictionary_2.TryGetValue(index, out result))
		{
			return result;
		}
		Debug.LogError(string.Format("can't find edge with id:{0} _dcEdge:{1}", index, this.dictionary_2.Count));
		return null;
	}

	// Token: 0x06000CC8 RID: 3272 RVA: 0x0029AC78 File Offset: 0x00298E78
	public bool AddCut(GClass392 point, NavEdge edge)
	{
		NavPoint point2 = point.Point;
		if (point2 == null)
		{
			Debug.LogError("point with null navpoint");
			return false;
		}
		List<NavPoint> list;
		if (!this.ToCut.TryGetValue(edge, out list))
		{
			list = new List<NavPoint>();
			this.ToCut.Add(edge, list);
		}
		bool flag = true;
		int i = 0;
		while (i < list.Count)
		{
			NavPoint navPoint = list[i];
			if ((point2.Pos - navPoint.Pos).magnitude > 0f)
			{
				i++;
			}
			else
			{
				flag = false;
				IL_7B:
				if (flag)
				{
					this.goodAddsToCutList++;
					list.Add(point2);
					return true;
				}
				this.wrongAddsToCutList++;
				return false;
			}
		}
		goto IL_7B;
	}

	// Token: 0x06000CC9 RID: 3273 RVA: 0x0029AD2C File Offset: 0x00298F2C
	public void RemoveEdge(NavEdge navEgde)
	{
		this.Edge.Remove(navEgde);
		this.dictionary_2.Remove(navEgde.Id);
		navEgde.MarkDeleted();
		HashSet<NavEdge> edges = navEgde.Point1.Edges;
		if (edges != null)
		{
			edges.Remove(navEgde);
		}
		HashSet<NavEdge> edges2 = navEgde.Point2.Edges;
		if (edges2 == null)
		{
			return;
		}
		edges2.Remove(navEgde);
	}

	// Token: 0x06000CCA RID: 3274 RVA: 0x0017E147 File Offset: 0x0017C347
	public void AddEdgeExternal(NavEdge nEdge)
	{
		this.CountExternalEdges++;
		this.Edge.Add(nEdge);
		this.dictionary_2.Add(nEdge.Id, nEdge);
		this.HaveExternalEdges = true;
	}

	// Token: 0x06000CCB RID: 3275 RVA: 0x0017E17C File Offset: 0x0017C37C
	public string EdgeDebug()
	{
		return string.Format("List.Count:{0} dcEdge:{1}", this.Edge.Count, this.dictionary_2.Count);
	}

	// Token: 0x06000CCC RID: 3276 RVA: 0x0029AD90 File Offset: 0x00298F90
	public int CalcZeroDistEdges()
	{
		int num = 0;
		using (List<NavEdge>.Enumerator enumerator = this.Edge.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.CalcDist() <= 0f)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x06000CCD RID: 3277 RVA: 0x0017E1A8 File Offset: 0x0017C3A8
	public void TryAddPoint(NavPoint p)
	{
		if (this.dictionary_0.ContainsKey(p.Id))
		{
			return;
		}
		this.dictionary_0.Add(p.Id, p);
		this.Points.Add(p);
	}

	// Token: 0x04000B1A RID: 2842
	public List<NavPoint> Points;

	// Token: 0x04000B1B RID: 2843
	public List<NavTriangle> Triangles;

	// Token: 0x04000B1C RID: 2844
	public List<NavEdge> Edge;

	// Token: 0x04000B1D RID: 2845
	public TriangleCounters Counters;

	// Token: 0x04000B1E RID: 2846
	[NonSerialized]
	public bool Restored;

	// Token: 0x04000B1F RID: 2847
	[NonSerialized]
	public Dictionary<NavEdge, List<NavPoint>> ToCut = new Dictionary<NavEdge, List<NavPoint>>();

	// Token: 0x04000B20 RID: 2848
	public bool HaveExternalEdges;

	// Token: 0x04000B21 RID: 2849
	public bool DrawPoints;

	// Token: 0x04000B22 RID: 2850
	public bool DrawPointsWithEdges;

	// Token: 0x04000B23 RID: 2851
	public bool DrawEdges;

	// Token: 0x04000B24 RID: 2852
	public bool DrawTriags;

	// Token: 0x04000B25 RID: 2853
	public bool DrawCounters;

	// Token: 0x04000B26 RID: 2854
	public bool DrawWithIndex;

	// Token: 0x04000B27 RID: 2855
	public int DistDraw = 20;

	// Token: 0x04000B28 RID: 2856
	public int CountExternalEdges;

	// Token: 0x04000B29 RID: 2857
	[SerializeField]
	private int _idIndex;

	// Token: 0x04000B2A RID: 2858
	public int wrongAddsToCutList;

	// Token: 0x04000B2B RID: 2859
	public int goodAddsToCutList;

	// Token: 0x04000B2C RID: 2860
	private Dictionary<int, NavPoint> dictionary_0 = new Dictionary<int, NavPoint>();

	// Token: 0x04000B2D RID: 2861
	private Dictionary<int, NavTriangle> dictionary_1 = new Dictionary<int, NavTriangle>();

	// Token: 0x04000B2E RID: 2862
	private Dictionary<int, NavEdge> dictionary_2 = new Dictionary<int, NavEdge>();

	// Token: 0x04000B2F RID: 2863
	private readonly Vector3 vector3_0 = Vector3.up * 0.03f;

	// Token: 0x04000B30 RID: 2864
	private readonly Vector3 vector3_1 = Vector3.up * 0.2f;

	// Token: 0x04000B31 RID: 2865
	private readonly Vector3 vector3_2 = Vector3.up * 0.1f;

	// Token: 0x04000B32 RID: 2866
	private readonly Vector3 vector3_3 = Vector3.up * 0.3f;

	// Token: 0x04000B33 RID: 2867
	public float SizeToCutOff = 2f;

	// Token: 0x04000B34 RID: 2868
	public List<GameObject> ObjectsToDelete;
}
