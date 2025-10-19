using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000FF2 RID: 4082
public class GClass1883 : GClass1882<GClass1883>
{
	// Token: 0x06007E7B RID: 32379 RVA: 0x001CC6CD File Offset: 0x001CA8CD
	public GClass1883(BossLocationSpawn wave, BotSpawnParams spawnParams, int count, BotCreationDataClass creationData, Action<GClass1883> callback) : base(count, creationData, callback)
	{
		this.Wave = wave;
		this.SpawnParams = spawnParams;
	}

	// Token: 0x06007E7C RID: 32380 RVA: 0x004709F0 File Offset: 0x0046EBF0
	public override string ToString()
	{
		return string.Format("Delay params. Count:{0} Zone:{1} Data:{2}", base.Count.ToString(), this.Wave.BornZone, base.Data.Profiles.Select(new Func<Profile, WildSpawnType>(GClass1883.Class1159.class1159_0.method_0)));
	}

	// Token: 0x04006B2B RID: 27435
	public readonly BossLocationSpawn Wave;

	// Token: 0x04006B2C RID: 27436
	public readonly BotSpawnParams SpawnParams;

	// Token: 0x0200293A RID: 10554
	[CompilerGenerated]
	[Serializable]
	public class Class1159
	{
		// Token: 0x0601224C RID: 74316 RVA: 0x0023D551 File Offset: 0x0023B751
		public WildSpawnType method_0(Profile profile)
		{
			return profile.Info.Settings.Role;
		}

		// Token: 0x0400EC60 RID: 60512
		public static readonly GClass1883.Class1159 class1159_0 = new GClass1883.Class1159();

		// Token: 0x0400EC61 RID: 60513
		public static Func<Profile, WildSpawnType> func_0;
	}
}
