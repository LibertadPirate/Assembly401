using System;

namespace ChartAndGraph
{
	// Token: 0x02000ED3 RID: 3795
	[Serializable]
	public class ChartMainDivisionInfo : ChartDivisionInfo
	{
		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06007535 RID: 30005 RVA: 0x001C67BB File Offset: 0x001C49BB
		// (set) Token: 0x06007536 RID: 30006 RVA: 0x001C67C3 File Offset: 0x001C49C3
		public ChartDivisionInfo.DivisionMessure Messure
		{
			get
			{
				return this.messure;
			}
			set
			{
				this.messure = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x06007537 RID: 30007 RVA: 0x001C67D2 File Offset: 0x001C49D2
		// (set) Token: 0x06007538 RID: 30008 RVA: 0x001C67DA File Offset: 0x001C49DA
		public float UnitsPerDivision
		{
			get
			{
				return this.unitsPerDivision;
			}
			set
			{
				this.unitsPerDivision = value;
				this.RaiseOnChanged();
			}
		}
	}
}
