using System;
using EFT;

// Token: 0x02001172 RID: 4466
public abstract class GClass2179
{
	// Token: 0x06008D6F RID: 36207 RVA: 0x001D6D56 File Offset: 0x001D4F56
	public static bool Contain(this EPlayerSideMask mask, EPlayerSide side)
	{
		return (mask & (EPlayerSideMask)side) == (EPlayerSideMask)side;
	}

	// Token: 0x06008D70 RID: 36208 RVA: 0x001D6D5E File Offset: 0x001D4F5E
	public static bool Contain(this ETaskPlayerSide mask, EPlayerSide side)
	{
		return (mask & (ETaskPlayerSide)side) == (ETaskPlayerSide)side;
	}

	// Token: 0x06008D71 RID: 36209 RVA: 0x001D6D66 File Offset: 0x001D4F66
	public static bool Any(this EPlayerSideMask mask, EPlayerSideMask side)
	{
		return (mask & side) > EPlayerSideMask.None;
	}

	// Token: 0x06008D72 RID: 36210 RVA: 0x001D6D6E File Offset: 0x001D4F6E
	public static bool CheckSide(this EPlayerSideMask mask, EPlayerSide side)
	{
		return mask.Contain(side);
	}

	// Token: 0x06008D73 RID: 36211 RVA: 0x001D6D77 File Offset: 0x001D4F77
	public static bool CheckSide(this EPlayerSide side, EPlayerSideMask mask)
	{
		return mask.Contain(side);
	}

	// Token: 0x06008D74 RID: 36212 RVA: 0x001D6D80 File Offset: 0x001D4F80
	public static bool CheckSide(this ETaskPlayerSide mask, EPlayerSide side)
	{
		return mask.Contain(side);
	}
}
