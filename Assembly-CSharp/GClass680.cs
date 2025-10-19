using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;

// Token: 0x02000586 RID: 1414
public abstract class GClass680 : GInterface21
{
	// Token: 0x06002DEB RID: 11755 RVA: 0x0032C098 File Offset: 0x0032A298
	public GClass624<WildSpawnType, BotDifficulty, GClass679> CurCacheddProfilesCount()
	{
		GClass624<WildSpawnType, BotDifficulty, GClass679> gclass = new GClass624<WildSpawnType, BotDifficulty, GClass679>();
		foreach (Profile profile in this.List_0)
		{
			GClass679 gclass2;
			if (gclass.TryGet(profile.Info.Settings.Role, profile.Info.Settings.BotDifficulty, out gclass2))
			{
				gclass2.Val++;
			}
			else
			{
				gclass.Add(profile.Info.Settings.Role, profile.Info.Settings.BotDifficulty, new GClass679(1));
			}
		}
		return gclass;
	}

	// Token: 0x06002DEC RID: 11756 RVA: 0x0032C154 File Offset: 0x0032A354
	public static List<List<WaveInfoClass>> DelemiterCountBotTypes(List<WaveInfoClass> listWaves)
	{
		List<WaveInfoClass> list = GClass855.ServerOptimizeCountWaves(listWaves);
		int num = list.Sum(new Func<WaveInfoClass, int>(GClass680.Class352.class352_0.method_0));
		if (num <= 100)
		{
			return new List<List<WaveInfoClass>>
			{
				list
			};
		}
		List<List<WaveInfoClass>> list2 = new List<List<WaveInfoClass>>();
		List<WaveInfoClass> list3 = new List<WaveInfoClass>();
		foreach (WaveInfoClass waveInfoClass in list)
		{
			list3.Add(waveInfoClass.Copy());
		}
		int num2 = num;
		int num3 = 20;
		bool flag = true;
		while (flag && num3 > 0)
		{
			num3--;
			flag = false;
			List<WaveInfoClass> list4 = new List<WaveInfoClass>();
			int num4 = 100;
			foreach (WaveInfoClass waveInfoClass2 in list3)
			{
				if (waveInfoClass2.Limit != 0)
				{
					WaveInfoClass waveInfoClass3 = waveInfoClass2.Copy();
					if (waveInfoClass2.Limit >= num4)
					{
						waveInfoClass3.Limit = num4;
						num4 -= waveInfoClass3.Limit;
						list4.Add(waveInfoClass3);
						list2.Add(list4);
						flag = true;
						waveInfoClass2.Limit -= waveInfoClass3.Limit;
						num2 -= waveInfoClass3.Limit;
						break;
					}
					num4 -= waveInfoClass2.Limit;
					list4.Add(waveInfoClass3);
					waveInfoClass2.Limit = 0;
					num2 -= waveInfoClass3.Limit;
					if (num2 <= 0)
					{
						list2.Add(list4);
						break;
					}
				}
			}
		}
		int num5 = 0;
		foreach (List<WaveInfoClass> source in list2)
		{
			num5 += source.Sum(new Func<WaveInfoClass, int>(GClass680.Class352.class352_0.method_1));
		}
		return list2;
	}

	// Token: 0x06002DED RID: 11757 RVA: 0x001954DF File Offset: 0x001936DF
	public virtual void CreateProfile(EPlayerSide side, WildSpawnType type, BotDifficulty botDifficulty, Action<Profile> callback, bool withDelete)
	{
	}

	// Token: 0x06002DEE RID: 11758 RVA: 0x001954E1 File Offset: 0x001936E1
	public virtual Task<Profile> CreateProfile(BotCreationDataClass data, CancellationToken cancellationToken, bool withDelete)
	{
		throw new InvalidOperationException();
	}

	// Token: 0x170007D5 RID: 2005
	// (get) Token: 0x06002DEF RID: 11759 RVA: 0x001954E8 File Offset: 0x001936E8
	public bool StartProfilesLoaded
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x170007D6 RID: 2006
	// (get) Token: 0x06002DF0 RID: 11760
	public abstract int BundlesLoading { get; }

	// Token: 0x06002DF1 RID: 11761 RVA: 0x0032C36C File Offset: 0x0032A56C
	public virtual void FillBackupProfilesData(GClass406 resultCache)
	{
		GClass624<WildSpawnType, BotDifficulty, GClass679> gclass = new GClass624<WildSpawnType, BotDifficulty, GClass679>();
		foreach (Profile profile in this.List_0)
		{
			WildSpawnType role = profile.Info.Settings.Role;
			BotDifficulty botDifficulty = profile.Info.Settings.BotDifficulty;
			GClass679 gclass2;
			if (gclass.TryGet(role, botDifficulty, out gclass2))
			{
				gclass2.Val++;
			}
			else
			{
				gclass.Add(role, botDifficulty, new GClass679(1));
			}
		}
		resultCache.Struct = new GClass407();
		resultCache.Struct.SetData(gclass);
	}

	// Token: 0x06002DF2 RID: 11762
	public abstract void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count);

	// Token: 0x06002DF3 RID: 11763 RVA: 0x0032C424 File Offset: 0x0032A624
	public Profile GetNewProfile()
	{
		if (this.List_0.Count > 0)
		{
			Profile profile = this.List_0[0];
			this.List_0.Remove(profile);
			return profile;
		}
		return null;
	}

	// Token: 0x06002DF4 RID: 11764 RVA: 0x001954F0 File Offset: 0x001936F0
	public virtual Profile GetNewProfile(BotCreationDataClass data, bool withDelete)
	{
		if (this.List_0.Count > 0)
		{
			return data.ChooseProfile(this.List_0, withDelete);
		}
		return null;
	}

	// Token: 0x06002DF5 RID: 11765 RVA: 0x0019550F File Offset: 0x0019370F
	public GClass680()
	{
	}

	// Token: 0x0400248D RID: 9357
	public const int BACKEND_MAX = 100;

	// Token: 0x0400248E RID: 9358
	[NonSerialized]
	public List<Profile> List_0 = new List<Profile>();

	// Token: 0x0400248F RID: 9359
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x02002364 RID: 9060
	// (Invoke) Token: 0x060110A2 RID: 69794
	public delegate Task<Profile[]> GDelegate9(List<WaveInfoClass> data, EProfilesAskingStat stat);

	// Token: 0x02002365 RID: 9061
	[CompilerGenerated]
	[Serializable]
	public class Class352
	{
		// Token: 0x060110A7 RID: 69799 RVA: 0x00231655 File Offset: 0x0022F855
		public int method_0(WaveInfoClass x)
		{
			return x.Limit;
		}

		// Token: 0x060110A8 RID: 69800 RVA: 0x0023165D File Offset: 0x0022F85D
		public int method_1(WaveInfoClass x)
		{
			return x.Limit;
		}

		// Token: 0x0400D419 RID: 54297
		public static readonly GClass680.Class352 class352_0 = new GClass680.Class352();

		// Token: 0x0400D41A RID: 54298
		public static Func<WaveInfoClass, int> func_0;

		// Token: 0x0400D41B RID: 54299
		public static Func<WaveInfoClass, int> func_1;
	}
}
