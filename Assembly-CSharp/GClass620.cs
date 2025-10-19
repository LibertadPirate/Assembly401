using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020004BA RID: 1210
public class GClass620 : Singleton<GClass620>
{
	// Token: 0x060028F8 RID: 10488 RVA: 0x00318E08 File Offset: 0x00317008
	public void SetSettings(BotPresetClass[] botPresets, GClass612[] botScatterings, BotLocationModifier botLocationModifier, bool isPve)
	{
		if (botLocationModifier == null)
		{
			this.BotLocationModifier = new BotLocationModifier();
		}
		else
		{
			this.BotLocationModifier = botLocationModifier;
		}
		WildSpawnType[] allTypes = BotsController.AllTypes;
		for (int i = 0; i < allTypes.Length; i++)
		{
			GClass620.Class289 @class = new GClass620.Class289();
			@class.role = allTypes[i];
			using (IEnumerator enumerator = Enum.GetValues(typeof(BotDifficulty)).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass620.Class290 class2 = new GClass620.Class290();
					class2.class289_0 = @class;
					class2.difficulty = (BotDifficulty)enumerator.Current;
					BotPresetClass botPresetClass = null;
					if (botPresets != null)
					{
						botPresetClass = botPresets.FirstOrDefault(new Func<BotPresetClass, bool>(class2.method_0));
					}
					if (BotCurvSettings.Instance == null)
					{
						Debug.LogError("But curv settings is null!");
						return;
					}
					BotCurvSettings curv = BotCurvSettings.Instance.Copy();
					GClass612[] array;
					if (botScatterings != null)
					{
						array = new GClass612[botScatterings.Length];
						for (int j = 0; j < botScatterings.Length; j++)
						{
							GClass612 gclass = new GClass612(botScatterings[j], botPresetClass);
							array[j] = gclass;
						}
					}
					else
					{
						array = new GClass612[0];
					}
					BotDifficultySettingsClass botDifficultySettingsClass = new BotDifficultySettingsClass(class2.difficulty, class2.class289_0.role, curv, array, isPve);
					if (botPresetClass != null)
					{
						botDifficultySettingsClass.ApplyPreset(botPresetClass);
					}
					botDifficultySettingsClass.ApplyPresetLocation(this.BotLocationModifier);
					this.Gclass624_0.Add(class2.difficulty, class2.class289_0.role, botDifficultySettingsClass);
				}
			}
		}
	}

	// Token: 0x060028F9 RID: 10489 RVA: 0x00318FA8 File Offset: 0x003171A8
	public BotDifficultySettingsClass GetSettings(BotDifficulty difficulty, WildSpawnType role, bool isPve)
	{
		if (this.Gclass624_0 != null && this.Gclass624_0.ContainsKey(difficulty, role))
		{
			BotDifficulty primary = LocalBotSettingsProviderClass.CheckOnExclude(difficulty, role);
			return this.Gclass624_0.Get(primary, role).Copy();
		}
		return new BotDifficultySettingsClass(difficulty, role, this._CurvSettings, null, isPve);
	}

	// Token: 0x04001D4F RID: 7503
	public BotLocationModifier BotLocationModifier;

	// Token: 0x04001D50 RID: 7504
	public BotCurvSettings _CurvSettings;

	// Token: 0x04001D51 RID: 7505
	[NonSerialized]
	public GClass624<BotDifficulty, WildSpawnType, BotDifficultySettingsClass> Gclass624_0 = new GClass624<BotDifficulty, WildSpawnType, BotDifficultySettingsClass>();

	// Token: 0x020022E9 RID: 8937
	[CompilerGenerated]
	public class Class289
	{
		// Token: 0x0400D1FF RID: 53759
		public WildSpawnType role;
	}

	// Token: 0x020022EA RID: 8938
	[CompilerGenerated]
	public class Class290
	{
		// Token: 0x06010F63 RID: 69475 RVA: 0x00230897 File Offset: 0x0022EA97
		public bool method_0(BotPresetClass x)
		{
			return x.BotDifficulty == this.difficulty && x.Role == this.class289_0.role;
		}

		// Token: 0x0400D200 RID: 53760
		public BotDifficulty difficulty;

		// Token: 0x0400D201 RID: 53761
		public GClass620.Class289 class289_0;
	}
}
