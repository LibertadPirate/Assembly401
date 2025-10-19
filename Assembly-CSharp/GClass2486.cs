using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Communications;

// Token: 0x020014BC RID: 5308
public class GClass2486 : GClass2482
{
	// Token: 0x17001978 RID: 6520
	// (get) Token: 0x0600AA2A RID: 43562 RVA: 0x001E93C5 File Offset: 0x001E75C5
	public override ENotificationRequirements Requirement
	{
		get
		{
			return ENotificationRequirements.ReturnToMainMenu;
		}
	}

	// Token: 0x0600AA2B RID: 43563 RVA: 0x004FDB20 File Offset: 0x004FBD20
	public override void ApplySingleChange(ISession session, string profileId, double? experienceDelta)
	{
		GClass2486.Class2056 @class = new GClass2486.Class2056();
		@class.profileId = profileId;
		Profile profile = session.AllProfiles.FirstOrDefault(new Func<Profile, bool>(@class.method_0));
		if (profile != null)
		{
			profile.Info.Experience += (int)experienceDelta.Value;
		}
	}

	// Token: 0x02002EA0 RID: 11936
	[CompilerGenerated]
	public class Class2056
	{
		// Token: 0x060136BE RID: 79550 RVA: 0x0024AE44 File Offset: 0x00249044
		public bool method_0(Profile prof)
		{
			return prof.Id == this.profileId;
		}

		// Token: 0x04010280 RID: 66176
		public string profileId;
	}
}
