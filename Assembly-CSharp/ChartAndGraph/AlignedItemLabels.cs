using System;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000F06 RID: 3846
	public abstract class AlignedItemLabels : ItemLabelsBase
	{
		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x060077CD RID: 30669 RVA: 0x001C8583 File Offset: 0x001C6783
		// (set) Token: 0x060077CE RID: 30670 RVA: 0x001C858B File Offset: 0x001C678B
		public ChartLabelAlignment Alignment
		{
			get
			{
				return this.alignment;
			}
			set
			{
				this.alignment = value;
				this.RaiseOnUpdate();
			}
		}

		// Token: 0x060077CF RID: 30671 RVA: 0x001C859A File Offset: 0x001C679A
		public AlignedItemLabels()
		{
		}

		// Token: 0x04006593 RID: 26003
		[SerializeField]
		[Tooltip("Select the alignment of the label relative to the item")]
		private ChartLabelAlignment alignment;
	}
}
