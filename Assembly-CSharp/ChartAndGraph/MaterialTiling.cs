using System;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000EF9 RID: 3833
	[Serializable]
	public struct MaterialTiling
	{
		// Token: 0x0600774D RID: 30541 RVA: 0x001C8149 File Offset: 0x001C6349
		public MaterialTiling(bool enable, float value)
		{
			this.EnableTiling = enable;
			this.TileFactor = value;
		}

		// Token: 0x0600774E RID: 30542 RVA: 0x0045D504 File Offset: 0x0045B704
		public override bool Equals(object obj)
		{
			if (obj is AutoFloat)
			{
				AutoFloat autoFloat = (AutoFloat)obj;
				return (autoFloat.Automatic && this.EnableTiling) || (!autoFloat.Automatic && !this.EnableTiling && Math.Abs(autoFloat.Value - this.TileFactor) < Mathf.Epsilon);
			}
			return false;
		}

		// Token: 0x0600774F RID: 30543 RVA: 0x001C8159 File Offset: 0x001C6359
		public override int GetHashCode()
		{
			if (!this.EnableTiling)
			{
				return this.TileFactor.GetHashCode();
			}
			return this.EnableTiling.GetHashCode();
		}

		// Token: 0x04006558 RID: 25944
		public bool EnableTiling;

		// Token: 0x04006559 RID: 25945
		public float TileFactor;
	}
}
