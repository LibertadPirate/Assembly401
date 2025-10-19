using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Communications;

// Token: 0x020014B9 RID: 5305
public class GClass2484 : GClass2482
{
	// Token: 0x17001974 RID: 6516
	// (get) Token: 0x0600AA21 RID: 43553 RVA: 0x001E9397 File Offset: 0x001E7597
	public override ENotificationRequirements Requirement
	{
		get
		{
			return ENotificationRequirements.None;
		}
	}

	// Token: 0x0600AA22 RID: 43554 RVA: 0x004FDA88 File Offset: 0x004FBC88
	public override void ApplySingleChange(ISession session, string profileId, double? cooldownSeconds)
	{
		GClass2484.Class2054 @class = new GClass2484.Class2054();
		@class.profileId = profileId;
		Profile profile = session.AllProfiles.FirstOrDefault(new Func<Profile, bool>(@class.method_0));
		if (profile != null)
		{
			profile.Info.SavageLockTime = (double)EFTDateTimeClass.UtcNowUnixInt + cooldownSeconds.Value;
		}
	}

	// Token: 0x02002E9E RID: 11934
	[CompilerGenerated]
	public class Class2054
	{
		// Token: 0x060136BA RID: 79546 RVA: 0x0024AE0E File Offset: 0x0024900E
		public bool method_0(Profile prof)
		{
			return prof.Id == this.profileId;
		}

		// Token: 0x0401027E RID: 66174
		public string profileId;
	}
}
