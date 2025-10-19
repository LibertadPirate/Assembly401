using System;
using System.Collections.Generic;
using System.Text;

// Token: 0x0200022B RID: 555
public class GClass416
{
	// Token: 0x06000D53 RID: 3411 RVA: 0x0017E6F6 File Offset: 0x0017C8F6
	public GClass416(int searchId)
	{
		this.Int_0 = searchId;
	}

	// Token: 0x06000D54 RID: 3412 RVA: 0x0029D0DC File Offset: 0x0029B2DC
	public string Print()
	{
		StringBuilder stringBuilder = new StringBuilder(string.Format("searchId:{0} ", this.Int_0));
		foreach (KeyValuePair<int, GClass415> keyValuePair in this.Dictionary_0)
		{
			stringBuilder.AppendLine(keyValuePair.Value.Print());
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000D55 RID: 3413 RVA: 0x0017E710 File Offset: 0x0017C910
	public void Finish()
	{
	}

	// Token: 0x06000D56 RID: 3414 RVA: 0x0029D160 File Offset: 0x0029B360
	public void AddStep(int step, NavGraphEditorPoint currentNode)
	{
		GClass415 gclass = new GClass415(step, currentNode);
		this.Dictionary_0.Add(step, gclass);
		this.Gclass415_0 = gclass;
	}

	// Token: 0x06000D57 RID: 3415 RVA: 0x0017E712 File Offset: 0x0017C912
	public void TestNeighbour(int neighbour)
	{
		this.Gclass415_0.TestNeighbour(neighbour);
	}

	// Token: 0x06000D58 RID: 3416 RVA: 0x0017E720 File Offset: 0x0017C920
	public void TestNeighbourVisited(NavGraphEditorPoint neighbour, bool isVisited)
	{
		this.Gclass415_0.TestNeighbourVisited(neighbour, isVisited);
	}

	// Token: 0x06000D59 RID: 3417 RVA: 0x0017E72F File Offset: 0x0017C92F
	public void TestNeighbourHeuristic(NavGraphEditorPoint neighbour, float heuristic)
	{
		this.Gclass415_0.TestNeighbourHeuristic(neighbour, heuristic);
	}

	// Token: 0x04000B8C RID: 2956
	[NonSerialized]
	public Dictionary<int, GClass415> Dictionary_0 = new Dictionary<int, GClass415>();

	// Token: 0x04000B8D RID: 2957
	[NonSerialized]
	public GClass415 Gclass415_0;

	// Token: 0x04000B8E RID: 2958
	[NonSerialized]
	public int Int_0;
}
