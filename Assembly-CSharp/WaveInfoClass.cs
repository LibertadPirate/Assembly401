using System;
using EFT;

// Token: 0x02000FEE RID: 4078
public class WaveInfoClass
{
	// Token: 0x06007E68 RID: 32360 RVA: 0x001CC604 File Offset: 0x001CA804
	public WaveInfoClass(int count, WildSpawnType roleType, BotDifficulty difficulty)
	{
		this.Limit = count;
		this.Difficulty = difficulty;
		this.Role = roleType;
	}

	// Token: 0x06007E69 RID: 32361 RVA: 0x001CC621 File Offset: 0x001CA821
	public WaveInfoClass Copy()
	{
		return new WaveInfoClass(this.Limit, this.Role, this.Difficulty);
	}

	// Token: 0x06007E6A RID: 32362 RVA: 0x001CC63A File Offset: 0x001CA83A
	public string DebugData()
	{
		return string.Format("Role:{0} Limit:{1}  Duf:{2}", this.Role.ToString(), this.Limit, this.Difficulty.ToString());
	}

	// Token: 0x04006B16 RID: 27414
	public WildSpawnType Role;

	// Token: 0x04006B17 RID: 27415
	public int Limit;

	// Token: 0x04006B18 RID: 27416
	public BotDifficulty Difficulty;
}
