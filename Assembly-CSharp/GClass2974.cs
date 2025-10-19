using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x020017A2 RID: 6050
public class GClass2974
{
	// Token: 0x0600BF39 RID: 48953 RVA: 0x001F6CF9 File Offset: 0x001F4EF9
	public void SetUpSpawnInfo(GStruct330 spawnMessage)
	{
		this.Id = spawnMessage.ProfileID;
		this.Side = spawnMessage.Side;
		this.NickName = spawnMessage.NickName;
	}

	// Token: 0x0600BF3A RID: 48954 RVA: 0x005390A0 File Offset: 0x005372A0
	public void Execute(ICommandMessage command)
	{
		CommandMessageType type = command.Type;
		if (type == CommandMessageType.SkillParameters)
		{
			this.method_0(command as GClass2836);
			return;
		}
		if (type != CommandMessageType.PhysicalParameters)
		{
			return;
		}
		this.method_1(command as GClass2825);
	}

	// Token: 0x0600BF3B RID: 48955 RVA: 0x001F6D1F File Offset: 0x001F4F1F
	public void method_0(GClass2836 skillsParamsCommandMessage)
	{
		this.BotSoundCoef = skillsParamsCommandMessage.BotSoundCoef;
		this.HeavyVestNoBodyDamageDeflectChance = skillsParamsCommandMessage.HeavyVestNoBodyDamageDeflectChance;
		this.WeaponDurabilityLosOnShotReduce = skillsParamsCommandMessage.WeaponDurabilityLosOnShotReduce;
	}

	// Token: 0x0600BF3C RID: 48956 RVA: 0x001F6D45 File Offset: 0x001F4F45
	public void method_1(GClass2825 physicalParametersCommandMessage)
	{
		this.SoundRadius = physicalParametersCommandMessage.SoundRadius;
	}

	// Token: 0x0400980F RID: 38927
	public string Id;

	// Token: 0x04009810 RID: 38928
	public EPlayerSide Side;

	// Token: 0x04009811 RID: 38929
	public string NickName;

	// Token: 0x04009812 RID: 38930
	public float SoundRadius = 1f;

	// Token: 0x04009813 RID: 38931
	public float BotSoundCoef;

	// Token: 0x04009814 RID: 38932
	public bool HeavyVestNoBodyDamageDeflectChance;

	// Token: 0x04009815 RID: 38933
	public float WeaponDurabilityLosOnShotReduce;
}
