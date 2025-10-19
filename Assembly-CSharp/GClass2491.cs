using System;
using EFT.Communications;

// Token: 0x020014C1 RID: 5313
public class GClass2491 : GClass2482
{
	// Token: 0x17001979 RID: 6521
	// (get) Token: 0x0600AA35 RID: 43573 RVA: 0x001E9415 File Offset: 0x001E7615
	public override ENotificationRequirements Requirement
	{
		get
		{
			return ENotificationRequirements.UnloadHideout;
		}
	}

	// Token: 0x0600AA36 RID: 43574 RVA: 0x001E9418 File Offset: 0x001E7618
	public override void ApplySingleChange(ISession session, string areaName, double? areaLevel)
	{
	}
}
