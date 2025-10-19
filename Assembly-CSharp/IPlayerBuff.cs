using System;
using EFT;

// Token: 0x02001828 RID: 6184
public interface IPlayerBuff : GInterface324
{
	// Token: 0x17001F02 RID: 7938
	// (get) Token: 0x0600C356 RID: 50006
	bool Active { get; }

	// Token: 0x17001F03 RID: 7939
	// (get) Token: 0x0600C357 RID: 50007
	float Value { get; }

	// Token: 0x17001F04 RID: 7940
	// (get) Token: 0x0600C358 RID: 50008
	GClass3019.GClass3044.GClass3045 Settings { get; }

	// Token: 0x17001F05 RID: 7941
	// (get) Token: 0x0600C359 RID: 50009
	EBodyPart BodyPart { get; }

	// Token: 0x17001F06 RID: 7942
	// (get) Token: 0x0600C35A RID: 50010
	Type BuffType { get; }

	// Token: 0x17001F07 RID: 7943
	// (get) Token: 0x0600C35B RID: 50011
	string BuffName { get; }

	// Token: 0x17001F08 RID: 7944
	// (get) Token: 0x0600C35C RID: 50012
	// (set) Token: 0x0600C35D RID: 50013
	float WholeTime { get; set; }

	// Token: 0x0600C35E RID: 50014
	void IncreaseBySameBuff(float curStimulatorTime, float strength, SkillManager skills);
}
