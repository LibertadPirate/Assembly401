using System;
using EFT.InputSystem;

// Token: 0x0200131A RID: 4890
public class GClass2387
{
	// Token: 0x06009CE7 RID: 40167 RVA: 0x001E016E File Offset: 0x001DE36E
	public GClass2387(EGameKey sourceKey, EGameKey targetKey, EPressType newPressType, params EPressType[] enableForSourcePressType)
	{
		this.SourceKey = sourceKey;
		this.TargetKey = targetKey;
		this.NewPressType = newPressType;
		this.EnableForSourcePressType = enableForSourcePressType;
	}

	// Token: 0x04007F68 RID: 32616
	public EGameKey SourceKey;

	// Token: 0x04007F69 RID: 32617
	public EGameKey TargetKey;

	// Token: 0x04007F6A RID: 32618
	public EPressType NewPressType;

	// Token: 0x04007F6B RID: 32619
	public EPressType[] EnableForSourcePressType;
}
