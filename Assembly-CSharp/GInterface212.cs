using System;
using System.Collections.Generic;
using AnimationEventSystem;

// Token: 0x02001131 RID: 4401
public interface GInterface212
{
	// Token: 0x170014D2 RID: 5330
	// (get) Token: 0x06008965 RID: 35173
	Dictionary<int, Action<IAnimatorEventParameter>> BindedFunctions { get; }
}
