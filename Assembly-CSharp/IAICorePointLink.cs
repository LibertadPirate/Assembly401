using System;
using UnityEngine;

// Token: 0x02000201 RID: 513
public interface IAICorePointLink
{
	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06000BEF RID: 3055
	AICorePoint CorePointInGame { get; }

	// Token: 0x17000315 RID: 789
	// (get) Token: 0x06000BF0 RID: 3056
	Vector3 Position { get; }
}
