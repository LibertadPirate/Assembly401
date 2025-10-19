using System;

// Token: 0x02000653 RID: 1619
public class GClass790
{
	// Token: 0x0600369C RID: 13980 RVA: 0x0019B150 File Offset: 0x00199350
	public GClass790(bool isBoss, bool isFollower, bool isHostileToEverybody, string scavRoleKey, ETagStatus phraseTag = (ETagStatus)0)
	{
		this.IsBoss = isBoss;
		this.IsFollower = isFollower;
		this.IsHostileToEverybody = isHostileToEverybody;
		this.ScavRoleKey = scavRoleKey;
		this.CountAsBossForStatistics = null;
		this.PhraseTag = phraseTag;
	}

	// Token: 0x04002B31 RID: 11057
	public bool IsBoss;

	// Token: 0x04002B32 RID: 11058
	public bool IsFollower;

	// Token: 0x04002B33 RID: 11059
	public bool IsHostileToEverybody;

	// Token: 0x04002B34 RID: 11060
	public bool? CountAsBossForStatistics;

	// Token: 0x04002B35 RID: 11061
	public string ScavRoleKey;

	// Token: 0x04002B36 RID: 11062
	public ETagStatus PhraseTag;
}
