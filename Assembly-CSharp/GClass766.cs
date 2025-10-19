using System;

// Token: 0x0200060F RID: 1551
public class GClass766
{
	// Token: 0x0600340B RID: 13323 RVA: 0x001994F2 File Offset: 0x001976F2
	public virtual GClass766 Clone()
	{
		return new GClass766
		{
			StateName = this.StateName
		};
	}

	// Token: 0x04002860 RID: 10336
	public EPlayerState StateName;
}
