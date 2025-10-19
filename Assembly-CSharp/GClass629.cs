using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x020004D5 RID: 1237
public class GClass629
{
	// Token: 0x06002963 RID: 10595 RVA: 0x0019219D File Offset: 0x0019039D
	public void UseProfile(Profile profile)
	{
		this.Used++;
	}

	// Token: 0x06002964 RID: 10596 RVA: 0x0031C598 File Offset: 0x0031A798
	public void AddProfileExteranl(List<WaveInfoClass> data, EProfilesAskingStat onStart)
	{
		int num = data.Sum(new Func<WaveInfoClass, int>(GClass629.Class291.class291_0.method_0));
		switch (onStart)
		{
		case EProfilesAskingStat.onStart:
			this.OnStart++;
			this.OnStartProfiles += num;
			return;
		case EProfilesAskingStat.byBackup:
			this.Backup++;
			this.BackupProfiles += num;
			return;
		case EProfilesAskingStat.external:
			this.AtProcess++;
			this.AtProcessProfiles += num;
			return;
		default:
			return;
		}
	}

	// Token: 0x06002965 RID: 10597 RVA: 0x001921AD File Offset: 0x001903AD
	public void DoTotalLog()
	{
	}

	// Token: 0x040020D6 RID: 8406
	public int OnStart;

	// Token: 0x040020D7 RID: 8407
	public int AtProcess;

	// Token: 0x040020D8 RID: 8408
	public int OnStartProfiles;

	// Token: 0x040020D9 RID: 8409
	public int AtProcessProfiles;

	// Token: 0x040020DA RID: 8410
	public int Backup;

	// Token: 0x040020DB RID: 8411
	public int BackupProfiles;

	// Token: 0x040020DC RID: 8412
	public int Used;

	// Token: 0x020022EB RID: 8939
	[CompilerGenerated]
	[Serializable]
	public class Class291
	{
		// Token: 0x06010F66 RID: 69478 RVA: 0x002308D0 File Offset: 0x0022EAD0
		public int method_0(WaveInfoClass x)
		{
			return x.Limit;
		}

		// Token: 0x0400D202 RID: 53762
		public static readonly GClass629.Class291 class291_0 = new GClass629.Class291();

		// Token: 0x0400D203 RID: 53763
		public static Func<WaveInfoClass, int> func_0;
	}
}
