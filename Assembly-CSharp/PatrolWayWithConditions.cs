using System;
using EFT;

// Token: 0x02000501 RID: 1281
public class PatrolWayWithConditions : PatrolWay
{
	// Token: 0x06002A62 RID: 10850 RVA: 0x003206A0 File Offset: 0x0031E8A0
	public override bool Suitable(BotOwner bot, IGetProfileData data)
	{
		BotSpawnParams spawnParams = data.SpawnParams;
		if (spawnParams == null)
		{
			return true;
		}
		if (spawnParams.TriggerType == SpawnTriggerType.none)
		{
			return true;
		}
		if (spawnParams.TriggerType == this.TriggerType)
		{
			if (spawnParams.Id_spawn.Length <= 0 || this.Id.Length <= 0)
			{
				return true;
			}
			if (spawnParams.Id_spawn == this.Id)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x040021CD RID: 8653
	public SpawnTriggerType TriggerType;

	// Token: 0x040021CE RID: 8654
	public string Id;
}
