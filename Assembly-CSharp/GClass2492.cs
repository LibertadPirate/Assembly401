using System;
using EFT;
using EFT.Communications;

// Token: 0x020014C2 RID: 5314
public class GClass2492 : GClass2482
{
	// Token: 0x1700197A RID: 6522
	// (get) Token: 0x0600AA38 RID: 43576 RVA: 0x001E9422 File Offset: 0x001E7622
	public override ENotificationRequirements Requirement
	{
		get
		{
			return ENotificationRequirements.ReturnToMainMenu;
		}
	}

	// Token: 0x0600AA39 RID: 43577 RVA: 0x004FDC70 File Offset: 0x004FBE70
	public override void ApplySingleChange(ISession session, string templateId, double? status)
	{
		foreach (Profile profile in session.AllProfiles)
		{
			double? num = status;
			double num2 = 0.0;
			if (num.GetValueOrDefault() > num2 & num != null)
			{
				profile.Encyclopedia.Add(templateId, false);
			}
			else
			{
				profile.Encyclopedia.Remove(templateId);
			}
		}
	}
}
