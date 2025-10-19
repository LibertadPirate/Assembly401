using System;

// Token: 0x02000A60 RID: 2656
public interface GInterface78
{
	// Token: 0x17000C58 RID: 3160
	// (get) Token: 0x0600556D RID: 21869
	bool EnableReverb { get; }

	// Token: 0x17000C59 RID: 3161
	// (get) Token: 0x0600556E RID: 21870
	bool EnableDirectSound { get; }

	// Token: 0x17000C5A RID: 3162
	// (get) Token: 0x0600556F RID: 21871
	float ReverbSendDB { get; }

	// Token: 0x17000C5B RID: 3163
	// (get) Token: 0x06005570 RID: 21872
	float EarlyReflectionsSendDB { get; }

	// Token: 0x17000C5C RID: 3164
	// (get) Token: 0x06005571 RID: 21873
	float ReverbReach { get; }
}
