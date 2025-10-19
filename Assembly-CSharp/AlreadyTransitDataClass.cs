using System;
using System.Collections.Generic;
using EFT;
using JsonType;

// Token: 0x0200118A RID: 4490
public class AlreadyTransitDataClass
{
	// Token: 0x06008DA8 RID: 36264 RVA: 0x004A2EC0 File Offset: 0x004A10C0
	public override string ToString()
	{
		return string.Format("hash: {0}, players: {1}, location: {2}, raidId: {3}, ip: {4}", new object[]
		{
			this.hash,
			this.playersCount,
			this.location,
			this.transitionRaidId,
			this.ip
		});
	}

	// Token: 0x0400754C RID: 30028
	public string hash;

	// Token: 0x0400754D RID: 30029
	public int playersCount;

	// Token: 0x0400754E RID: 30030
	public string ip;

	// Token: 0x0400754F RID: 30031
	public string location;

	// Token: 0x04007550 RID: 30032
	public Dictionary<string, ProfileKey> profiles;

	// Token: 0x04007551 RID: 30033
	public string transitionRaidId;

	// Token: 0x04007552 RID: 30034
	public ERaidMode raidMode;

	// Token: 0x04007553 RID: 30035
	public ESideType side;

	// Token: 0x04007554 RID: 30036
	public EDateTime dayTime;
}
