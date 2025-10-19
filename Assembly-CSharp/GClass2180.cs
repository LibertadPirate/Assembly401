using System;
using EFT;

// Token: 0x02001173 RID: 4467
public abstract class GClass2180
{
	// Token: 0x06008D75 RID: 36213 RVA: 0x001D6D89 File Offset: 0x001D4F89
	public static bool IsScav(this EPlayerGroup playerGroup)
	{
		return playerGroup == EPlayerGroup.Scav;
	}

	// Token: 0x06008D76 RID: 36214 RVA: 0x001D6D8F File Offset: 0x001D4F8F
	public static EPlayerGroup ToPlayerGroup(this EPlayerSide playerSide)
	{
		if (playerSide != EPlayerSide.Savage)
		{
			return EPlayerGroup.Pmc;
		}
		return EPlayerGroup.Scav;
	}

	// Token: 0x06008D77 RID: 36215 RVA: 0x001D6D98 File Offset: 0x001D4F98
	public static EPlayerGroup ToPlayerGroup(this ESideType playerSide)
	{
		if (playerSide != ESideType.Savage)
		{
			return EPlayerGroup.Pmc;
		}
		return EPlayerGroup.Scav;
	}
}
