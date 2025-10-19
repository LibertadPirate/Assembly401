using System;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000EDF RID: 3807
	[Serializable]
	public class ChartDynamicMaterial
	{
		// Token: 0x060075A2 RID: 30114 RVA: 0x001C6C12 File Offset: 0x001C4E12
		public ChartDynamicMaterial() : this(null, Color.clear, Color.clear)
		{
		}

		// Token: 0x060075A3 RID: 30115 RVA: 0x001C6C25 File Offset: 0x001C4E25
		public ChartDynamicMaterial(Material normal) : this(normal, Color.clear, Color.clear)
		{
		}

		// Token: 0x060075A4 RID: 30116 RVA: 0x001C6C38 File Offset: 0x001C4E38
		public ChartDynamicMaterial(Material normal, Color hover, Color selected)
		{
			this.Normal = normal;
			this.Hover = hover;
			this.Selected = selected;
		}

		// Token: 0x040064CC RID: 25804
		public Material Normal;

		// Token: 0x040064CD RID: 25805
		public Color Hover;

		// Token: 0x040064CE RID: 25806
		public Color Selected;
	}
}
