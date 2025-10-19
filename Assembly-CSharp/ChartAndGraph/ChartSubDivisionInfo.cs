using System;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000ED4 RID: 3796
	[Serializable]
	public class ChartSubDivisionInfo : ChartDivisionInfo
	{
		// Token: 0x0600753A RID: 30010 RVA: 0x001C67F1 File Offset: 0x001C49F1
		public override float ValidateTotal(float total)
		{
			return Mathf.Round(total);
		}
	}
}
