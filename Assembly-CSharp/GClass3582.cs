using System;
using System.Runtime.CompilerServices;
using EFT.Game.Spawning;

// Token: 0x02001BC8 RID: 7112
public abstract class GClass3582
{
	// Token: 0x0600D7BB RID: 55227 RVA: 0x0020706A File Offset: 0x0020526A
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool Contain(this ESpawnCategoryMask mask, ESpawnCategory category)
	{
		return (mask & (ESpawnCategoryMask)category) == (ESpawnCategoryMask)category;
	}

	// Token: 0x0600D7BC RID: 55228 RVA: 0x00207072 File Offset: 0x00205272
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool Any(this ESpawnCategoryMask mask, ESpawnCategoryMask category)
	{
		return (mask & category) > ESpawnCategoryMask.None;
	}

	// Token: 0x0600D7BD RID: 55229 RVA: 0x0020707A File Offset: 0x0020527A
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool ContainPlayerCategory(this ESpawnCategoryMask mask)
	{
		return mask.Contain(ESpawnCategory.Player);
	}

	// Token: 0x0600D7BE RID: 55230 RVA: 0x00207083 File Offset: 0x00205283
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool ContainBotCategory(this ESpawnCategoryMask mask)
	{
		return mask.Contain(ESpawnCategory.Bot);
	}

	// Token: 0x0600D7BF RID: 55231 RVA: 0x0020708C File Offset: 0x0020528C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool ContainBossCategory(this ESpawnCategoryMask mask)
	{
		return mask.Contain(ESpawnCategory.Boss);
	}

	// Token: 0x0600D7C0 RID: 55232 RVA: 0x00207095 File Offset: 0x00205295
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool ContainBotPmcCategory(this ESpawnCategoryMask mask)
	{
		return mask.Contain(ESpawnCategory.BotPmc);
	}
}
