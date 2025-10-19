using System;
using System.Collections.Generic;

// Token: 0x020005AB RID: 1451
[Serializable]
public class PathConfig
{
	// Token: 0x06002F8B RID: 12171 RVA: 0x0033052C File Offset: 0x0032E72C
	public List<string> GetAllPathPoints()
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(this.enterPoint))
		{
			list.Add(this.enterPoint);
		}
		foreach (string item in this.pathPoints)
		{
			list.Add(item);
		}
		if (!string.IsNullOrEmpty(this.exitPoint))
		{
			list.Add(this.exitPoint);
		}
		return list;
	}

	// Token: 0x0400254C RID: 9548
	public string id;

	// Token: 0x0400254D RID: 9549
	public string enterPoint;

	// Token: 0x0400254E RID: 9550
	public string exitPoint;

	// Token: 0x0400254F RID: 9551
	public List<string> pathPoints;

	// Token: 0x04002550 RID: 9552
	public bool once;

	// Token: 0x04002551 RID: 9553
	public bool flipFlop;

	// Token: 0x04002552 RID: 9554
	public int flipCount;

	// Token: 0x04002553 RID: 9555
	public bool circle;

	// Token: 0x04002554 RID: 9556
	public int circleCount;

	// Token: 0x04002555 RID: 9557
	public bool active;
}
