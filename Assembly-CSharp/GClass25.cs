using System;
using UnityEngine;

// Token: 0x020000E5 RID: 229
public class GClass25
{
	// Token: 0x06000608 RID: 1544 RVA: 0x001797BF File Offset: 0x001779BF
	public GClass25(float period, Action callback, bool withStep = false)
	{
		this.Float_1 = period;
		this.Action_0 = callback;
		if (withStep)
		{
			this.Float_0 = Time.time + this.Float_1;
		}
	}

	// Token: 0x06000609 RID: 1545 RVA: 0x001797F5 File Offset: 0x001779F5
	public void Update()
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + this.Float_1;
			this.Action_0();
		}
	}

	// Token: 0x040005CB RID: 1483
	[NonSerialized]
	public float Float_0;

	// Token: 0x040005CC RID: 1484
	[NonSerialized]
	public float Float_1 = 1f;

	// Token: 0x040005CD RID: 1485
	[NonSerialized]
	public Action Action_0;
}
