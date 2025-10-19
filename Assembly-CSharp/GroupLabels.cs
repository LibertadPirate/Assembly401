using System;
using System.Runtime.CompilerServices;
using ChartAndGraph;
using UnityEngine;

// Token: 0x020000CA RID: 202
[Serializable]
public class GroupLabels : ItemLabelsBase
{
	// Token: 0x170001AC RID: 428
	// (get) Token: 0x06000536 RID: 1334 RVA: 0x00178E1B File Offset: 0x0017701B
	// (set) Token: 0x06000537 RID: 1335 RVA: 0x00178E23 File Offset: 0x00177023
	public GroupLabelAlignment Alignment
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

	// Token: 0x170001AD RID: 429
	// (get) Token: 0x06000538 RID: 1336 RVA: 0x00178E32 File Offset: 0x00177032
	public override Action<IInternalUse, bool> Assign
	{
		get
		{
			return new Action<IInternalUse, bool>(this.method_4);
		}
	}

	// Token: 0x0600053A RID: 1338 RVA: 0x00178E48 File Offset: 0x00177048
	[CompilerGenerated]
	public void method_4(IInternalUse x, bool clear)
	{
		if (clear)
		{
			if (x.GroupLabels == this)
			{
				x.GroupLabels = null;
				return;
			}
		}
		else if (x.GroupLabels != this)
		{
			x.GroupLabels = this;
		}
	}

	// Token: 0x040004A3 RID: 1187
	[SerializeField]
	[Tooltip("Detemines the alignment of the group labels")]
	private GroupLabelAlignment alignment;
}
