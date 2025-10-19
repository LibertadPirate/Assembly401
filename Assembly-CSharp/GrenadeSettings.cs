using System;
using UnityEngine;

// Token: 0x02000615 RID: 1557
public class GrenadeSettings : ThrowableSettings
{
	// Token: 0x17000864 RID: 2148
	// (get) Token: 0x06003422 RID: 13346 RVA: 0x001995AE File Offset: 0x001977AE
	public string EmmisionEffect
	{
		get
		{
			return base.name.Replace("(Clone)", "");
		}
	}

	// Token: 0x04002867 RID: 10343
	public GrenadeSettings.CollisionSounds CollisionSound;

	// Token: 0x04002868 RID: 10344
	public Transform Skoba;

	// Token: 0x020023CF RID: 9167
	public enum CollisionSounds
	{
		// Token: 0x0400D58F RID: 54671
		frag,
		// Token: 0x0400D590 RID: 54672
		smoke,
		// Token: 0x0400D591 RID: 54673
		stun,
		// Token: 0x0400D592 RID: 54674
		smokeM18,
		// Token: 0x0400D593 RID: 54675
		stunM7920
	}
}
