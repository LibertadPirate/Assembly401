using System;
using UnityEngine;

// Token: 0x0200046A RID: 1130
public class GClass579
{
	// Token: 0x060024FB RID: 9467 RVA: 0x0018F703 File Offset: 0x0018D903
	public GClass579(Vector3 postion)
	{
		this.Postion = postion;
		this.TimeDamage = Time.time;
	}

	// Token: 0x060024FC RID: 9468 RVA: 0x0018F71D File Offset: 0x0018D91D
	public bool IsActive()
	{
		return Time.time - this.TimeDamage < LocalBotSettingsProviderClass.Core.LAST_DAMAGE_ACTIVE;
	}

	// Token: 0x04001A28 RID: 6696
	public float TimeDamage;

	// Token: 0x04001A29 RID: 6697
	public Vector3 Postion;
}
