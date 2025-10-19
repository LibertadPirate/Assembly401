using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000273 RID: 627
public class GClass457 : GClass456
{
	// Token: 0x170003E3 RID: 995
	// (get) Token: 0x0600109F RID: 4255 RVA: 0x00180AC0 File Offset: 0x0017ECC0
	public int SECURITY
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_FOLLOWERS_SECURITY;
		}
	}

	// Token: 0x170003E4 RID: 996
	// (get) Token: 0x060010A0 RID: 4256 RVA: 0x00180ADC File Offset: 0x0017ECDC
	public int ASSAULT
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_FOLLOWERS_ASSAULT;
		}
	}

	// Token: 0x170003E5 RID: 997
	// (get) Token: 0x060010A1 RID: 4257 RVA: 0x00180AF8 File Offset: 0x0017ECF8
	public int SCOUT
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_FOLLOWERS_SCOUT;
		}
	}

	// Token: 0x170003E6 RID: 998
	// (get) Token: 0x060010A2 RID: 4258 RVA: 0x00180B14 File Offset: 0x0017ED14
	public int SNIPE
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_FOLLOWERS_SNIPE;
		}
	}

	// Token: 0x170003E7 RID: 999
	// (get) Token: 0x060010A3 RID: 4259 RVA: 0x00180B30 File Offset: 0x0017ED30
	public override int TargetFollowersCount
	{
		get
		{
			return this.SECURITY + this.ASSAULT + this.SCOUT + this.SNIPE;
		}
	}

	// Token: 0x060010A4 RID: 4260 RVA: 0x002AA1E4 File Offset: 0x002A83E4
	public GClass457([NotNull] BotOwner owner) : base(owner)
	{
		this.Dictionary_1 = new Dictionary<WildSpawnType, int>
		{
			{
				WildSpawnType.followerGluharSecurity,
				this.SECURITY
			},
			{
				WildSpawnType.followerGluharAssault,
				this.ASSAULT
			},
			{
				WildSpawnType.followerGluharScout,
				this.SCOUT
			},
			{
				WildSpawnType.followerGluharSnipe,
				this.SNIPE
			}
		};
	}

	// Token: 0x060010A5 RID: 4261 RVA: 0x002AA27C File Offset: 0x002A847C
	public override void Activate()
	{
		if (this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_SEC_TO_REINFORSMENTS > 0f)
		{
			StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromMilliseconds((double)this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_SEC_TO_REINFORSMENTS), false).OnTimer += this.method_3;
		}
		BotEventHandler instance = Singleton<BotEventHandler>.Instance;
		if (instance != null)
		{
			if (this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_REINFORSMENTS_BY_EXIT)
			{
				instance.OnExitActivated += this.method_2;
			}
			if (this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_REINFORSMENTS_BY_EVENT)
			{
				instance.OnEvent += this.method_1;
			}
			if (this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_REINFORSMENTS_BY_PLAYER_COME_TO_ZONE)
			{
				instance.OnPlayerComeToPlace += this.method_0;
			}
		}
	}

	// Token: 0x060010A6 RID: 4262 RVA: 0x002AA384 File Offset: 0x002A8584
	public override void AddFollower(BotOwner botFollower)
	{
		WildSpawnType role = botFollower.Profile.Info.Settings.Role;
		if (role - WildSpawnType.followerGluharAssault <= 3)
		{
			List<BotOwner> list = this.Dictionary_0[role];
			int num = this.Dictionary_1[role];
			bool flag = false;
			if (list.Count < num)
			{
				list.Add(botFollower);
				this.List_0.Add(botFollower);
				flag = true;
			}
			else
			{
				foreach (KeyValuePair<WildSpawnType, List<BotOwner>> keyValuePair in this.Dictionary_0)
				{
					List<BotOwner> value = keyValuePair.Value;
					int num2 = this.Dictionary_1[keyValuePair.Key];
					if (value.Count < num2)
					{
						value.Add(botFollower);
						this.List_0.Add(botFollower);
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Gluhar wrong add follower. 1No free place. ",
					role.ToString(),
					"   cur:",
					this.Dictionary_0[role].Count.ToString(),
					"   target:",
					this.Dictionary_1[role].ToString()
				}));
			}
		}
		else
		{
			bool flag2 = false;
			foreach (KeyValuePair<WildSpawnType, List<BotOwner>> keyValuePair2 in this.Dictionary_0)
			{
				List<BotOwner> value2 = keyValuePair2.Value;
				int num3 = this.Dictionary_1[keyValuePair2.Key];
				if (value2.Count < num3)
				{
					value2.Add(botFollower);
					this.List_0.Add(botFollower);
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				Debug.LogError("Gluhar wrong add follower. 2No free place." + role.ToString());
			}
		}
		if (!this.Bool_1)
		{
			int count = this.List_0.Count;
			this.Bool_1 = (count >= this.TargetFollowersCount);
		}
	}

	// Token: 0x060010A7 RID: 4263 RVA: 0x002AA5B4 File Offset: 0x002A87B4
	public override List<string> DebugInfo()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<WildSpawnType, List<BotOwner>> keyValuePair in this.Dictionary_0)
		{
			list.Add(string.Concat(new string[]
			{
				keyValuePair.Key.ToString(),
				":: ",
				keyValuePair.Value.Count.ToString(),
				"/",
				this.Dictionary_1[keyValuePair.Key].ToString()
			}));
		}
		return list;
	}

	// Token: 0x060010A8 RID: 4264 RVA: 0x002AA678 File Offset: 0x002A8878
	public override void Remove(BotOwner botFollower)
	{
		if (this.List_0.Remove(botFollower))
		{
			foreach (KeyValuePair<WildSpawnType, List<BotOwner>> keyValuePair in this.Dictionary_0)
			{
				if (keyValuePair.Value.Remove(botFollower))
				{
					break;
				}
			}
		}
		if (!this.Bool_0)
		{
			int num = 0;
			foreach (KeyValuePair<WildSpawnType, List<BotOwner>> keyValuePair2 in this.Dictionary_0)
			{
				num += keyValuePair2.Value.Count;
			}
			if (num <= this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_FOLLOWERS_TO_REINFORSMENTS)
			{
				this.Bool_0 = true;
				this.method_4();
			}
		}
	}

	// Token: 0x060010A9 RID: 4265 RVA: 0x00180B4D File Offset: 0x0017ED4D
	public override void CheckFollowers()
	{
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + 0.97f;
			this.BotOwner_0.BotsGroup.BotGroupWarnData.UpdateDistToScavsPlayersAndWarnIntruders();
		}
	}

	// Token: 0x060010AA RID: 4266 RVA: 0x002AA764 File Offset: 0x002A8964
	public override void Clear()
	{
		this.List_0.Clear();
		foreach (KeyValuePair<WildSpawnType, List<BotOwner>> keyValuePair in this.Dictionary_0)
		{
			keyValuePair.Value.Clear();
		}
	}

	// Token: 0x060010AB RID: 4267 RVA: 0x00180B82 File Offset: 0x0017ED82
	public void method_0(string obj)
	{
		if (obj == "TrainZone")
		{
			Singleton<BotEventHandler>.Instance.OnPlayerComeToPlace -= this.method_0;
			this.method_4();
		}
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x00180BAD File Offset: 0x0017EDAD
	public void method_1(string obj)
	{
		if (obj == "455")
		{
			Singleton<BotEventHandler>.Instance.OnEvent -= this.method_1;
			this.method_4();
		}
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x00180BD8 File Offset: 0x0017EDD8
	public void method_2(int obj)
	{
		if (obj == 435)
		{
			Singleton<BotEventHandler>.Instance.OnExitActivated -= this.method_2;
			this.method_4();
		}
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x00180BFE File Offset: 0x0017EDFE
	public void method_3()
	{
		this.method_4();
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x002AA7C8 File Offset: 0x002A89C8
	public void method_4()
	{
		if (!this.Bool_1)
		{
			return;
		}
		WildSpawnType? wildSpawnType = null;
		int botsCount = 0;
		foreach (KeyValuePair<WildSpawnType, int> keyValuePair in this.Dictionary_1)
		{
			int count = this.Dictionary_0[keyValuePair.Key].Count;
			if (count < keyValuePair.Value)
			{
				botsCount = keyValuePair.Value - count;
				wildSpawnType = new WildSpawnType?(keyValuePair.Key);
				break;
			}
		}
		if (wildSpawnType != null)
		{
			float time = Time.time;
			BotWaveDataClass wave = new BotWaveDataClass
			{
				BotsCount = botsCount,
				Time = time,
				Difficulty = BotDifficulty.normal,
				IsPlayers = false,
				Side = EPlayerSide.Savage,
				SpawnAreaName = this.BotOwner_0.BotsGroup.BotZone.NameZone,
				WildSpawnType = wildSpawnType.Value
			};
			this.BotOwner_0.BotsGroup.BotGame.BotsController.ActivateBotsByWave(wave).HandleExceptions();
		}
	}

	// Token: 0x060010B0 RID: 4272 RVA: 0x002AA8EC File Offset: 0x002A8AEC
	public override void Dispose()
	{
		BotEventHandler instance = Singleton<BotEventHandler>.Instance;
		if (instance != null)
		{
			instance.OnExitActivated -= this.method_2;
			instance.OnEvent -= this.method_1;
			instance.OnPlayerComeToPlace -= this.method_0;
		}
	}

	// Token: 0x04000D4F RID: 3407
	public const string COMEZONE_TO_REINFORSMENTS_ID = "TrainZone";

	// Token: 0x04000D50 RID: 3408
	public const string EVENT_TO_REINFORSMENTS_ID = "455";

	// Token: 0x04000D51 RID: 3409
	public const int EXIT_TO_REINFORSMENTS_ID = 435;

	// Token: 0x04000D52 RID: 3410
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000D53 RID: 3411
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04000D54 RID: 3412
	[NonSerialized]
	public Dictionary<WildSpawnType, List<BotOwner>> Dictionary_0 = new Dictionary<WildSpawnType, List<BotOwner>>
	{
		{
			WildSpawnType.followerGluharSecurity,
			new List<BotOwner>()
		},
		{
			WildSpawnType.followerGluharAssault,
			new List<BotOwner>()
		},
		{
			WildSpawnType.followerGluharScout,
			new List<BotOwner>()
		},
		{
			WildSpawnType.followerGluharSnipe,
			new List<BotOwner>()
		}
	};

	// Token: 0x04000D55 RID: 3413
	[NonSerialized]
	public Dictionary<WildSpawnType, int> Dictionary_1;
}
