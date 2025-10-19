using System;
using System.Collections.Generic;

// Token: 0x020004A5 RID: 1189
public class LookAllDataClass
{
	// Token: 0x06002856 RID: 10326 RVA: 0x00191840 File Offset: 0x0018FA40
	public void Reset()
	{
		this.ShallRecalcGoal = false;
		this.MinDistance = float.MaxValue;
		this.ReportsData.Clear();
	}

	// Token: 0x04001BFC RID: 7164
	public bool ShallRecalcGoal;

	// Token: 0x04001BFD RID: 7165
	public float MinDistance = float.MaxValue;

	// Token: 0x04001BFE RID: 7166
	public readonly List<BotReportsDataClass> ReportsData = new List<BotReportsDataClass>();
}
