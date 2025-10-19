using System;
using UnityEngine;

// Token: 0x020005BC RID: 1468
public interface GInterface26
{
	// Token: 0x17000807 RID: 2055
	Quaternion this[int index]
	{
		get;
		set;
	}

	// Token: 0x17000808 RID: 2056
	// (get) Token: 0x0600300F RID: 12303
	bool IsAlternative { get; }

	// Token: 0x17000809 RID: 2057
	// (get) Token: 0x06003010 RID: 12304
	bool IsCached { get; }

	// Token: 0x1700080A RID: 2058
	// (get) Token: 0x06003011 RID: 12305
	Vector3 Position { get; }

	// Token: 0x1700080B RID: 2059
	// (get) Token: 0x06003012 RID: 12306
	Quaternion Rotation { get; }
}
