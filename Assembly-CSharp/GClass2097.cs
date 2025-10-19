using System;
using System.Collections.Generic;
using AnimationEventSystem;

// Token: 0x02001130 RID: 4400
public abstract class GClass2097 : GInterface212
{
	// Token: 0x170014D1 RID: 5329
	// (get) Token: 0x06008963 RID: 35171 RVA: 0x001D3BEA File Offset: 0x001D1DEA
	public Dictionary<int, Action<IAnimatorEventParameter>> BindedFunctions
	{
		get
		{
			return this.Dictionary_0;
		}
	}

	// Token: 0x06008964 RID: 35172 RVA: 0x001D3BF2 File Offset: 0x001D1DF2
	public GClass2097()
	{
	}

	// Token: 0x0400727C RID: 29308
	[NonSerialized]
	public Dictionary<int, Action<IAnimatorEventParameter>> Dictionary_0;
}
