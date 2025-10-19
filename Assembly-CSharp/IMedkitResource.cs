using System;

// Token: 0x020018E4 RID: 6372
public interface IMedkitResource
{
	// Token: 0x17002004 RID: 8196
	// (get) Token: 0x0600C6A4 RID: 50852
	int MaxHpResource { get; }

	// Token: 0x17002005 RID: 8197
	// (get) Token: 0x0600C6A5 RID: 50853
	float HpResourceRate { get; }

	// Token: 0x17002006 RID: 8198
	// (get) Token: 0x0600C6A6 RID: 50854
	EBodyPart[] BodyPartPriority { get; }
}
