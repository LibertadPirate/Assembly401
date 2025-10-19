using System;

// Token: 0x02001187 RID: 4487
public abstract class GClass2190
{
	// Token: 0x06008DA3 RID: 36259 RVA: 0x001D6FEF File Offset: 0x001D51EF
	public static bool IsBossOrFollower(this ProfileInfoSettingsClass settings)
	{
		return settings.Role.IsBossOrFollower();
	}

	// Token: 0x06008DA4 RID: 36260 RVA: 0x001D6FFC File Offset: 0x001D51FC
	public static bool IsBoss(this ProfileInfoSettingsClass settings)
	{
		return settings.Role.IsBoss();
	}

	// Token: 0x06008DA5 RID: 36261 RVA: 0x001D7009 File Offset: 0x001D5209
	public static bool IsFollower(this ProfileInfoSettingsClass settings)
	{
		return settings.Role.IsFollower();
	}
}
