using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001224 RID: 4644
	[Serializable]
	public class FastGameInfo
	{
		// Token: 0x17001615 RID: 5653
		// (get) Token: 0x060091CD RID: 37325 RVA: 0x001D9B2F File Offset: 0x001D7D2F
		// (set) Token: 0x060091CE RID: 37326 RVA: 0x001D9B37 File Offset: 0x001D7D37
		public string[] MapsCollection
		{
			get
			{
				return this.MapsCollection_1;
			}
			set
			{
				this.MapsCollection_1 = value;
			}
		}

		// Token: 0x060091CF RID: 37327 RVA: 0x001D9B40 File Offset: 0x001D7D40
		public void method_0()
		{
			this.IsCustomGameSessionLimit = !this.IsLocationGameSessionLimit;
		}

		// Token: 0x060091D0 RID: 37328 RVA: 0x001D9B51 File Offset: 0x001D7D51
		public void method_1()
		{
			this.IsLocationGameSessionLimit = !this.IsCustomGameSessionLimit;
		}

		// Token: 0x040079EE RID: 31214
		[NonSerialized]
		public const string SCENES_JSON_CONFIG_PATH = "Assets/Editor/ScenesJsonConfig.asset";

		// Token: 0x040079EF RID: 31215
		[NonSerialized]
		public TarkovApplication TarkovApplication;

		// Token: 0x040079F0 RID: 31216
		[NonSerialized]
		public string[] MapsCollection_1;

		// Token: 0x040079F1 RID: 31217
		public bool IsAutoLoginEnabled;

		// Token: 0x040079F2 RID: 31218
		public bool UseLoginFromInspector;

		// Token: 0x040079F3 RID: 31219
		public string LoginForAutoLogin;

		// Token: 0x040079F4 RID: 31220
		public string PasswordForAutoLogin;

		// Token: 0x040079F5 RID: 31221
		[Header("Fast start enable settings")]
		public bool IsFastStartEnabled;

		// Token: 0x040079F6 RID: 31222
		public string FastGameMap;

		// Token: 0x040079F7 RID: 31223
		public bool IsLocalGame;

		// Token: 0x040079F8 RID: 31224
		public bool IsNoLootForLocalGame;

		// Token: 0x040079F9 RID: 31225
		public bool IsAIEnabledInLocalGame;

		// Token: 0x040079FA RID: 31226
		public bool IsLocationGameSessionLimit;

		// Token: 0x040079FB RID: 31227
		public bool IsCustomGameSessionLimit;

		// Token: 0x040079FC RID: 31228
		public int CustomGameSessionTimeLimit = 100000;
	}
}
