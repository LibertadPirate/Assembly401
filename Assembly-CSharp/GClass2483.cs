using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Communications;
using UnityEngine;

// Token: 0x020014B8 RID: 5304
public class GClass2483 : GClass2482
{
	// Token: 0x17001973 RID: 6515
	// (get) Token: 0x0600AA1E RID: 43550 RVA: 0x001E938C File Offset: 0x001E758C
	public override ENotificationRequirements Requirement
	{
		get
		{
			return ENotificationRequirements.ReturnToMainMenu;
		}
	}

	// Token: 0x0600AA1F RID: 43551 RVA: 0x004FD9F4 File Offset: 0x004FBBF4
	public override void ApplySingleChange(ISession session, string profileId, double? numberOfRows)
	{
		GClass2483.Class2053 @class = new GClass2483.Class2053();
		@class.profileId = profileId;
		Profile profile = session.AllProfiles.FirstOrDefault(new Func<Profile, bool>(@class.method_0));
		if (profile == null)
		{
			Debug.LogError(string.Format("{0}: Profile {1} not found.", this.Type, @class.profileId));
			return;
		}
		GClass1835 bonus = new GClass1835(new ProfileBonusesClass
		{
			Id = MongoID.Generate(true),
			Value = (double)((int)numberOfRows.Value),
			BonusType = EBonusType.StashRows
		});
		profile.BonusController.AddBonus(bonus, false);
	}

	// Token: 0x02002E9D RID: 11933
	[CompilerGenerated]
	public class Class2053
	{
		// Token: 0x060136B8 RID: 79544 RVA: 0x0024ADF3 File Offset: 0x00248FF3
		public bool method_0(Profile prof)
		{
			return prof.Id == this.profileId;
		}

		// Token: 0x0401027D RID: 66173
		public string profileId;
	}
}
