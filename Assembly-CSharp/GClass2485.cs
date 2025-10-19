using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Communications;

// Token: 0x020014BA RID: 5306
public class GClass2485 : GClass2482
{
	// Token: 0x17001975 RID: 6517
	// (get) Token: 0x0600AA24 RID: 43556 RVA: 0x001E93A2 File Offset: 0x001E75A2
	public override ENotificationRequirements Requirement
	{
		get
		{
			return ENotificationRequirements.ReturnToMainMenu;
		}
	}

	// Token: 0x0600AA25 RID: 43557 RVA: 0x004FDAD8 File Offset: 0x004FBCD8
	public override void ApplySingleChange(ISession session, string profileId, double? experience)
	{
		GClass2485.Class2055 @class = new GClass2485.Class2055();
		@class.profileId = profileId;
		Profile profile = session.AllProfiles.FirstOrDefault(new Func<Profile, bool>(@class.method_0));
		if (profile != null)
		{
			profile.Info.Experience = (int)experience.Value;
		}
	}

	// Token: 0x02002E9F RID: 11935
	[CompilerGenerated]
	public class Class2055
	{
		// Token: 0x060136BC RID: 79548 RVA: 0x0024AE29 File Offset: 0x00249029
		public bool method_0(Profile prof)
		{
			return prof.Id == this.profileId;
		}

		// Token: 0x0401027F RID: 66175
		public string profileId;
	}
}
