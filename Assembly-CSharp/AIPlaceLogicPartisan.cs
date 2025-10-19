using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020004ED RID: 1261
public class AIPlaceLogicPartisan : AIPlaceInfoLogic
{
	// Token: 0x060029D8 RID: 10712 RVA: 0x0031DE30 File Offset: 0x0031C030
	public override void Init(AIPlaceInfo aiPlaceInfo, BotsController botsController)
	{
		this.list_0 = Singleton<IBotGame>.Instance.BossSpawnScenario.BossSpawnWaves.Where(new Func<BossLocationSpawn, bool>(AIPlaceLogicPartisan.Class294.class294_0.method_0)).ToList<BossLocationSpawn>();
		this.bool_1 = (this.list_0.Count > 0);
		base.Init(aiPlaceInfo, botsController);
		this.aiplaceInfo_0 = aiPlaceInfo;
		List<AIPlaceInfo> places = botsController.CoversData.AIPlaceInfoHolder.Places;
		bool flag = false;
		foreach (AIPlaceInfo aiplaceInfo in places)
		{
			AIPlaceLogicPartisan aiplaceLogicPartisan = aiplaceInfo.InfoLogicAllEnemy as AIPlaceLogicPartisan;
			if (aiplaceLogicPartisan != null && aiplaceLogicPartisan != this && aiplaceLogicPartisan.IsEnableTimeTest)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			this.IsEnableTimeTest = false;
		}
		else
		{
			this.IsEnableTimeTest = true;
		}
		this.aiplaceInfo_0.OnPlayerEnter += this.method_1;
		this.botSettingsComponents_0 = LocalBotSettingsProviderClass.GetSettings(BotDifficulty.normal, WildSpawnType.bossPartisan, botsController.IsPvE);
		if (!(this.aiplaceInfo_0 == null) && !AIPlaceLogicPartisan.bool_0)
		{
			AIPlaceLogicPartisan.bool_0 = true;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (WildSpawnType wildSpawnType in this.botSettingsComponents_0.Mind.ENEMY_BOT_TYPES)
			{
				stringBuilder.Append(" " + wildSpawnType.ToString() + " ");
			}
		}
	}

	// Token: 0x060029D9 RID: 10713 RVA: 0x0031DFBC File Offset: 0x0031C1BC
	public void Update()
	{
		if (!this.bool_1)
		{
			return;
		}
		if (!this.IsEnableTimeTest)
		{
			return;
		}
		if (this.float_2 < Time.time)
		{
			this.float_2 = Time.time + 15f;
			IPlayer player = this.method_0();
			if (player != null)
			{
				foreach (BossLocationSpawn bossLocationSpawn in this.list_0)
				{
					Vector3 b = new Vector3(this.method_2(), 0f, this.method_2());
					Vector3 value = player.Position + b;
					bossLocationSpawn.PerfectPos = new Vector3?(value);
				}
			}
		}
	}

	// Token: 0x060029DA RID: 10714 RVA: 0x0031E074 File Offset: 0x0031C274
	public IPlayer method_0()
	{
		List<Player> allAlivePlayersList = Singleton<GameWorld>.Instance.AllAlivePlayersList;
		Player result = null;
		float num = float.MaxValue;
		foreach (Player player in allAlivePlayersList)
		{
			if (!player.IsAI)
			{
				float karmaValue = player.Profile.KarmaValue;
				if (karmaValue < num)
				{
					num = karmaValue;
					result = player;
				}
			}
		}
		return result;
	}

	// Token: 0x060029DB RID: 10715 RVA: 0x0031E0F0 File Offset: 0x0031C2F0
	public void method_1(Player player)
	{
		if (!GClass442.CanPersuit(player, this.botSettingsComponents_0))
		{
			return;
		}
		Vector3 position = player.Position;
		bool flag;
		if (flag = (player.Profile.KarmaValue > 0.5f))
		{
			IPlayer player2 = this.method_0();
			if (player2 != null)
			{
				position = player2.Position;
			}
		}
		this.bool_1 = false;
		foreach (BossLocationSpawn bossLocationSpawn in this.list_0)
		{
			Vector3 b = new Vector3(this.method_2(), 0f, this.method_2());
			Vector3 value = position + b;
			bossLocationSpawn.PerfectPos = new Vector3?(value);
		}
		if (!flag)
		{
			this.IdsOfVisitedPlayers.Add(player.ProfileId);
			foreach (IPlayer player3 in Singleton<GameWorld>.Instance.AllAlivePlayersList.GroupPlayers(player.GroupId, player.TeamId).ToArray<IPlayer>())
			{
				this.IdsOfVisitedPlayers.Add(player3.ProfileId);
			}
		}
		Singleton<BotEventHandler>.Instance.AnyEvent("PARTISAN_TRIGGER");
	}

	// Token: 0x060029DC RID: 10716 RVA: 0x001926AB File Offset: 0x001908AB
	public float method_2()
	{
		return GClass856.Random(this.float_0, this.float_1) * (float)GClass856.RandomSing();
	}

	// Token: 0x060029DD RID: 10717 RVA: 0x001926C5 File Offset: 0x001908C5
	public override void Dispose()
	{
		if (this.aiplaceInfo_0 != null)
		{
			this.aiplaceInfo_0.OnPlayerEnter -= this.method_1;
		}
		base.Dispose();
	}

	// Token: 0x04002167 RID: 8551
	private AIPlaceInfo aiplaceInfo_0;

	// Token: 0x04002168 RID: 8552
	public const string PARTISAN_TRIGGER = "PARTISAN_TRIGGER";

	// Token: 0x04002169 RID: 8553
	public HashSet<string> IdsOfVisitedPlayers = new HashSet<string>();

	// Token: 0x0400216A RID: 8554
	private float float_0 = 35f;

	// Token: 0x0400216B RID: 8555
	private float float_1 = 50f;

	// Token: 0x0400216C RID: 8556
	private BotSettingsComponents botSettingsComponents_0;

	// Token: 0x0400216D RID: 8557
	private static bool bool_0;

	// Token: 0x0400216E RID: 8558
	private List<BossLocationSpawn> list_0;

	// Token: 0x0400216F RID: 8559
	private bool bool_1;

	// Token: 0x04002170 RID: 8560
	private float float_2;

	// Token: 0x04002171 RID: 8561
	public bool IsEnableTimeTest;

	// Token: 0x020022EF RID: 8943
	[CompilerGenerated]
	[Serializable]
	public class Class294
	{
		// Token: 0x06010F71 RID: 69489 RVA: 0x00230931 File Offset: 0x0022EB31
		public bool method_0(BossLocationSpawn x)
		{
			return x.BossType == WildSpawnType.bossPartisan;
		}

		// Token: 0x0400D20F RID: 53775
		public static readonly AIPlaceLogicPartisan.Class294 class294_0 = new AIPlaceLogicPartisan.Class294();

		// Token: 0x0400D210 RID: 53776
		public static Func<BossLocationSpawn, bool> func_0;
	}
}
