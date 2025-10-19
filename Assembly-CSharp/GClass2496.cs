using System;
using EFT;
using EFT.Communications;

// Token: 0x020014C6 RID: 5318
public class GClass2496 : GClass2482
{
	// Token: 0x1700197E RID: 6526
	// (get) Token: 0x0600AA44 RID: 43588 RVA: 0x001E9493 File Offset: 0x001E7693
	public override ENotificationRequirements Requirement
	{
		get
		{
			return ENotificationRequirements.None;
		}
	}

	// Token: 0x0600AA45 RID: 43589 RVA: 0x004FDD18 File Offset: 0x004FBF18
	public override void ApplySingleChange(ISession session, string traderId, double? status)
	{
		Profile.TraderInfo info = session.GetTrader(traderId).Info;
		double? num = status;
		double num2 = 0.0;
		info.SetUnlocked(num.GetValueOrDefault() > num2 & num != null);
	}
}
