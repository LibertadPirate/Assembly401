using System;
using EFT.Communications;

// Token: 0x020014C4 RID: 5316
public class GClass2494 : GClass2482
{
	// Token: 0x1700197C RID: 6524
	// (get) Token: 0x0600AA3E RID: 43582 RVA: 0x001E946A File Offset: 0x001E766A
	public override ENotificationRequirements Requirement
	{
		get
		{
			return ENotificationRequirements.ReloadProfile;
		}
	}

	// Token: 0x0600AA3F RID: 43583 RVA: 0x001E946D File Offset: 0x001E766D
	public override void ApplySingleChange(ISession session, string _, double? __)
	{
	}

	// Token: 0x1700197D RID: 6525
	// (get) Token: 0x0600AA40 RID: 43584 RVA: 0x001E946F File Offset: 0x001E766F
	public override string Description
	{
		get
		{
			return new ProfileChangeEvent
			{
				Type = ENotificationType.ExamineAllItems
			}.Description;
		}
	}
}
