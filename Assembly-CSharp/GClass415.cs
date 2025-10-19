using System;
using System.Collections.Generic;
using System.Text;

// Token: 0x0200022A RID: 554
public class GClass415
{
	// Token: 0x06000D4E RID: 3406 RVA: 0x0029CE68 File Offset: 0x0029B068
	public GClass415(int step, NavGraphEditorPoint currentNode)
	{
		this.Int_0 = step;
		this.Bool_0 = currentNode.IsInited;
		this.NavGraphEditorPoint_0 = currentNode;
		this.Int_1 = currentNode.ClosestPointsWaysArray.Count;
		for (int i = 0; i < this.Int_1; i++)
		{
			NavGraphEditorPointWay navGraphEditorPointWay = currentNode.ClosestPointsWaysArray[i];
			this.StringBuilder_0.Append(string.Format(" {0},", navGraphEditorPointWay.Id));
		}
	}

	// Token: 0x06000D4F RID: 3407 RVA: 0x0017E691 File Offset: 0x0017C891
	public void TestNeighbour(int neighbour)
	{
		if (!this.HashSet_0.Contains(neighbour))
		{
			this.HashSet_0.Add(neighbour);
		}
	}

	// Token: 0x06000D50 RID: 3408 RVA: 0x0017E6AE File Offset: 0x0017C8AE
	public void TestNeighbourVisited(NavGraphEditorPoint neighbour, bool isVisited)
	{
		if (!this.Dictionary_0.ContainsKey(neighbour))
		{
			this.Dictionary_0.Add(neighbour, isVisited);
		}
	}

	// Token: 0x06000D51 RID: 3409 RVA: 0x0017E6CB File Offset: 0x0017C8CB
	public void TestNeighbourHeuristic(NavGraphEditorPoint neighbour, float heuristic)
	{
		if (this.Dictionary_1.ContainsKey(neighbour))
		{
			this.Dictionary_1.Add(neighbour, heuristic);
			return;
		}
		this.Dictionary_1[neighbour] = heuristic;
	}

	// Token: 0x06000D52 RID: 3410 RVA: 0x0029CF14 File Offset: 0x0029B114
	public string Print()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format("step:{0}   currentNode:{1} pos:{2} NeighbourhoodCount:{3}  init:{4}  _idsList:{5}", new object[]
		{
			this.Int_0,
			this.NavGraphEditorPoint_0.Id,
			this.NavGraphEditorPoint_0.Position,
			this.Int_1,
			this.Bool_0,
			this.StringBuilder_0
		}));
		foreach (int num in this.HashSet_0)
		{
			stringBuilder.Append(string.Format(" [{0}],", num));
		}
		foreach (KeyValuePair<NavGraphEditorPoint, bool> keyValuePair in this.Dictionary_0)
		{
			stringBuilder.Append(string.Format(" <{0}:{1}:{2}> ", keyValuePair.Key.Id, keyValuePair.Key.SearchWayId, keyValuePair.Value));
		}
		foreach (KeyValuePair<NavGraphEditorPoint, float> keyValuePair2 in this.Dictionary_1)
		{
			stringBuilder.Append(string.Format(" ({0}:{1}) ", keyValuePair2.Key.Id, keyValuePair2.Value));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04000B84 RID: 2948
	[NonSerialized]
	public int Int_0;

	// Token: 0x04000B85 RID: 2949
	[NonSerialized]
	public int Int_1;

	// Token: 0x04000B86 RID: 2950
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000B87 RID: 2951
	[NonSerialized]
	public NavGraphEditorPoint NavGraphEditorPoint_0;

	// Token: 0x04000B88 RID: 2952
	[NonSerialized]
	public HashSet<int> HashSet_0 = new HashSet<int>();

	// Token: 0x04000B89 RID: 2953
	[NonSerialized]
	public Dictionary<NavGraphEditorPoint, bool> Dictionary_0 = new Dictionary<NavGraphEditorPoint, bool>();

	// Token: 0x04000B8A RID: 2954
	[NonSerialized]
	public Dictionary<NavGraphEditorPoint, float> Dictionary_1 = new Dictionary<NavGraphEditorPoint, float>();

	// Token: 0x04000B8B RID: 2955
	[NonSerialized]
	public StringBuilder StringBuilder_0 = new StringBuilder();
}
