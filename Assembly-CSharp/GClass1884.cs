using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000FF3 RID: 4083
public class GClass1884 : GClass1882<GClass1884>
{
	// Token: 0x06007E7D RID: 32381 RVA: 0x001CC6E8 File Offset: 0x001CA8E8
	public GClass1884(BotZone botZone, int count, BotCreationDataClass creationData, Action<GClass1884> callback) : base(count, creationData, callback)
	{
		this.BotZone = botZone;
	}

	// Token: 0x06007E7E RID: 32382 RVA: 0x00470A50 File Offset: 0x0046EC50
	public override string ToString()
	{
		string arg = (this.BotZone == null) ? "free" : this.BotZone.name;
		return string.Format("Delay params. Count:{0} Zone:{1} Data:{2}", base.Count.ToString(), arg, base.Data.Profiles.Select(new Func<Profile, WildSpawnType>(GClass1884.Class1160.class1160_0.method_0)));
	}

	// Token: 0x04006B2D RID: 27437
	public BotZone BotZone;

	// Token: 0x0200293B RID: 10555
	[CompilerGenerated]
	[Serializable]
	public class Class1160
	{
		// Token: 0x0601224F RID: 74319 RVA: 0x0023D577 File Offset: 0x0023B777
		public WildSpawnType method_0(Profile profile)
		{
			return profile.Info.Settings.Role;
		}

		// Token: 0x0400EC62 RID: 60514
		public static readonly GClass1884.Class1160 class1160_0 = new GClass1884.Class1160();

		// Token: 0x0400EC63 RID: 60515
		public static Func<Profile, WildSpawnType> func_0;
	}
}
