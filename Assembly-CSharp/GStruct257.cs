using System;

// Token: 0x0200116B RID: 4459
public struct GStruct257
{
	// Token: 0x06008D6D RID: 36205 RVA: 0x004A2878 File Offset: 0x004A0A78
	public static GStruct257 Create(in AnimatorStateInfoWrapper stateInfo)
	{
		return new GStruct257
		{
			shortNameHash = stateInfo.shortNameHash,
			normalizedTime = stateInfo.normalizedTime,
			fullNameHash = stateInfo.fullPathHash
		};
	}

	// Token: 0x04007484 RID: 29828
	public int shortNameHash;

	// Token: 0x04007485 RID: 29829
	public int fullNameHash;

	// Token: 0x04007486 RID: 29830
	public float normalizedTime;
}
