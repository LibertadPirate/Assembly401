using System;
using System.Collections.Generic;

// Token: 0x02001B8E RID: 7054
public class GClass3549 : GClass3542
{
	// Token: 0x0600D658 RID: 54872 RVA: 0x00205E52 File Offset: 0x00204052
	public void Invoke(string victimProfileId, string aggressorProfileId)
	{
		this.ProfileId = victimProfileId;
		this.AggressorProfileId = aggressorProfileId;
		base.Invoke();
	}

	// Token: 0x0600D659 RID: 54873 RVA: 0x00205E68 File Offset: 0x00204068
	public override void Reset()
	{
		this.ProfileId = string.Empty;
		this.AggressorProfileId = string.Empty;
	}

	// Token: 0x0600D65A RID: 54874 RVA: 0x00205E80 File Offset: 0x00204080
	public override void ParseParams(Dictionary<string, object> data)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0400A52A RID: 42282
	public string ProfileId;

	// Token: 0x0400A52B RID: 42283
	public string AggressorProfileId;
}
