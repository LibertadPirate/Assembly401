using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using EFT;
using EFT.Game.Spawning;
using Newtonsoft.Json;
using NLog;
using UnityEngine;

// Token: 0x02000FF7 RID: 4087
public class LocalGameLoggerClass : LoggerClass
{
	// Token: 0x06007E9A RID: 32410 RVA: 0x001CC7F2 File Offset: 0x001CA9F2
	public LocalGameLoggerClass(LoggerMode mode, IDictionary<string, Player> players, IDictionary<string, Player> bots) : base("spawns", mode, false)
	{
		this.Idictionary_0 = players;
		this.Idictionary_1 = bots;
	}

	// Token: 0x06007E9B RID: 32411 RVA: 0x00470D18 File Offset: 0x0046EF18
	[Conditional("UNITY_EDITOR")]
	[Conditional("SERVER")]
	public void method_3(Player player)
	{
		LogEventInfo logEventInfo = new LogEventInfo(LogLevel.Info, "spawns", LocalGameLoggerClass.ActionId.PlayerSpawned.ToString());
		this.method_8(logEventInfo.Properties, player, ESpawnCategory.Player, null);
		base.Log(logEventInfo);
	}

	// Token: 0x06007E9C RID: 32412 RVA: 0x00470D64 File Offset: 0x0046EF64
	[Conditional("UNITY_EDITOR")]
	[Conditional("SERVER")]
	public void method_4(Player player, Vector3 discardedPosition)
	{
		LogEventInfo logEventInfo = new LogEventInfo(LogLevel.Info, "spawns", LocalGameLoggerClass.ActionId.PlayerSpawnedWithTeleport.ToString());
		this.method_8(logEventInfo.Properties, player, ESpawnCategory.Player, new Vector3?(discardedPosition));
		base.Log(logEventInfo);
	}

	// Token: 0x06007E9D RID: 32413 RVA: 0x00470DAC File Offset: 0x0046EFAC
	[Conditional("UNITY_EDITOR")]
	[Conditional("SERVER")]
	public void method_5(Player player, bool isBoss)
	{
		LogEventInfo logEventInfo = new LogEventInfo(LogLevel.Info, "spawns", LocalGameLoggerClass.ActionId.BotSpawned.ToString());
		this.method_8(logEventInfo.Properties, player, isBoss ? ESpawnCategory.Boss : ESpawnCategory.Bot, null);
		base.Log(logEventInfo);
	}

	// Token: 0x06007E9E RID: 32414 RVA: 0x00470DFC File Offset: 0x0046EFFC
	[Conditional("UNITY_EDITOR")]
	[Conditional("SERVER")]
	public void method_6(Player player, bool isBoss, Vector3 discardedPosition)
	{
		LogEventInfo logEventInfo = new LogEventInfo(LogLevel.Info, "spawns", LocalGameLoggerClass.ActionId.BotSpawnedWithTeleport.ToString());
		this.method_8(logEventInfo.Properties, player, isBoss ? ESpawnCategory.Boss : ESpawnCategory.Bot, new Vector3?(discardedPosition));
		base.Log(logEventInfo);
	}

	// Token: 0x06007E9F RID: 32415 RVA: 0x00470E4C File Offset: 0x0046F04C
	public void method_7(IDictionary<object, object> properties, Player player, ESpawnCategory category, Vector3? discardedPosition = null)
	{
		LocalGameLoggerClass.GClass1886 gclass = new LocalGameLoggerClass.GClass1886();
		gclass.ProfileId = player.ProfileId;
		gclass.Category = category;
		gclass.Side = player.Side;
		gclass.GroupId = player.Profile.Info.GroupId;
		gclass.Position = player.Position;
		gclass.DiscardedPosition = discardedPosition;
		gclass.Players = this.Idictionary_0.Select(new Func<KeyValuePair<string, Player>, LocalGameLoggerClass.GClass1887>(LocalGameLoggerClass.Class1162.class1162_0.method_0)).ToArray<LocalGameLoggerClass.GClass1887>();
		gclass.Bots = this.Idictionary_1.Where(new Func<KeyValuePair<string, Player>, bool>(LocalGameLoggerClass.Class1162.class1162_0.method_1)).Select(new Func<KeyValuePair<string, Player>, LocalGameLoggerClass.GClass1887>(LocalGameLoggerClass.Class1162.class1162_0.method_2)).ToArray<LocalGameLoggerClass.GClass1887>();
		string value = gclass.ToJson(Array.Empty<JsonConverter>());
		properties.Add("Json", value);
	}

	// Token: 0x06007EA0 RID: 32416 RVA: 0x00470F4C File Offset: 0x0046F14C
	public void method_8(IDictionary<object, object> properties, Player player, ESpawnCategory category, Vector3? discardedPosition = null)
	{
		LocalGameLoggerClass.GClass1886 gclass = new LocalGameLoggerClass.GClass1886();
		gclass.ProfileId = player.ProfileId;
		gclass.Category = category;
		gclass.Side = player.Side;
		gclass.GroupId = player.Profile.Info.GroupId;
		gclass.Position = player.Position;
		gclass.DiscardedPosition = discardedPosition;
		gclass.Players = this.Idictionary_0.Select(new Func<KeyValuePair<string, Player>, LocalGameLoggerClass.GClass1887>(LocalGameLoggerClass.Class1162.class1162_0.method_3)).ToArray<LocalGameLoggerClass.GClass1887>();
		gclass.Bots = this.Idictionary_1.Where(new Func<KeyValuePair<string, Player>, bool>(LocalGameLoggerClass.Class1162.class1162_0.method_4)).Select(new Func<KeyValuePair<string, Player>, LocalGameLoggerClass.GClass1887>(LocalGameLoggerClass.Class1162.class1162_0.method_5)).ToArray<LocalGameLoggerClass.GClass1887>();
		LocalGameLoggerClass.GClass1886 gclass2 = gclass;
		this.StringBuilder_1.Clear();
		foreach (LocalGameLoggerClass.GClass1887 gclass3 in gclass2.Players)
		{
			this.StringBuilder_1.Append(string.Format("[ProfileId: {0}, Category: {1}, Side: {2}, GroupId: {3}, Position: {4}], ", new object[]
			{
				gclass3.ProfileId,
				gclass3.Category,
				gclass3.Side,
				gclass3.GroupId,
				gclass3.Position
			}));
		}
		this.StringBuilder_2.Clear();
		foreach (LocalGameLoggerClass.GClass1887 gclass4 in gclass2.Bots)
		{
			this.StringBuilder_2.Append(string.Format("[ProfileId: {0}, Category: {1}, Side: {2}, GroupId: {3}, Position: {4}], ", new object[]
			{
				gclass4.ProfileId,
				gclass4.Category,
				gclass4.Side,
				gclass4.GroupId,
				gclass4.Position
			}));
		}
		string value = string.Format("ProfileId: {0}, Category: {1}, Side: {2}, GroupId:{3}, Position: {4}, DiscardedPosition: {5},Players: {6}, Bots: {7}", new object[]
		{
			gclass2.ProfileId,
			category,
			gclass2.Side,
			gclass2.GroupId,
			gclass2.Position,
			gclass2.DiscardedPosition,
			this.StringBuilder_1,
			this.StringBuilder_2
		});
		properties.Add("SpawnData", value);
	}

	// Token: 0x04006B39 RID: 27449
	[NonSerialized]
	public const string String_0 = "spawns";

	// Token: 0x04006B3A RID: 27450
	[NonSerialized]
	public IDictionary<string, Player> Idictionary_0;

	// Token: 0x04006B3B RID: 27451
	[NonSerialized]
	public IDictionary<string, Player> Idictionary_1;

	// Token: 0x04006B3C RID: 27452
	[NonSerialized]
	public StringBuilder StringBuilder_1 = new StringBuilder();

	// Token: 0x04006B3D RID: 27453
	[NonSerialized]
	public StringBuilder StringBuilder_2 = new StringBuilder();

	// Token: 0x0200293F RID: 10559
	// (Invoke) Token: 0x06012256 RID: 74326
	public delegate LocalGameLoggerClass Delegate7(IDictionary<string, Player> players, IDictionary<string, Player> bots);

	// Token: 0x02002940 RID: 10560
	public enum ActionId
	{
		// Token: 0x0400EC70 RID: 60528
		PlayerSpawned,
		// Token: 0x0400EC71 RID: 60529
		PlayerSpawnedWithTeleport,
		// Token: 0x0400EC72 RID: 60530
		BotSpawned,
		// Token: 0x0400EC73 RID: 60531
		BotSpawnedWithTeleport
	}

	// Token: 0x02002941 RID: 10561
	public class GClass1886
	{
		// Token: 0x0400EC74 RID: 60532
		public string ProfileId;

		// Token: 0x0400EC75 RID: 60533
		public int PlayerId;

		// Token: 0x0400EC76 RID: 60534
		public ESpawnCategory Category;

		// Token: 0x0400EC77 RID: 60535
		public EPlayerSide Side;

		// Token: 0x0400EC78 RID: 60536
		public Vector3 Position;

		// Token: 0x0400EC79 RID: 60537
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string GroupId;

		// Token: 0x0400EC7A RID: 60538
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public Vector3? DiscardedPosition;

		// Token: 0x0400EC7B RID: 60539
		public LocalGameLoggerClass.GClass1887[] Players;

		// Token: 0x0400EC7C RID: 60540
		public LocalGameLoggerClass.GClass1887[] Bots;
	}

	// Token: 0x02002942 RID: 10562
	public class GClass1887
	{
		// Token: 0x0400EC7D RID: 60541
		public string ProfileId;

		// Token: 0x0400EC7E RID: 60542
		public ESpawnCategory Category;

		// Token: 0x0400EC7F RID: 60543
		public EPlayerSide Side;

		// Token: 0x0400EC80 RID: 60544
		public Vector3 Position;

		// Token: 0x0400EC81 RID: 60545
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string GroupId;
	}

	// Token: 0x02002943 RID: 10563
	[CompilerGenerated]
	[Serializable]
	public class Class1162
	{
		// Token: 0x0601225D RID: 74333 RVA: 0x0067DAA8 File Offset: 0x0067BCA8
		public LocalGameLoggerClass.GClass1887 method_0(KeyValuePair<string, Player> pair)
		{
			return new LocalGameLoggerClass.GClass1887
			{
				ProfileId = pair.Key,
				Category = ESpawnCategory.Player,
				Side = pair.Value.Side,
				GroupId = pair.Value.Profile.Info.GroupId,
				Position = pair.Value.Position
			};
		}

		// Token: 0x0601225E RID: 74334 RVA: 0x0023D5D7 File Offset: 0x0023B7D7
		public bool method_1(KeyValuePair<string, Player> pair)
		{
			return pair.Value.HealthController != null && pair.Value.HealthController.IsAlive;
		}

		// Token: 0x0601225F RID: 74335 RVA: 0x0067DB10 File Offset: 0x0067BD10
		public LocalGameLoggerClass.GClass1887 method_2(KeyValuePair<string, Player> pair)
		{
			return new LocalGameLoggerClass.GClass1887
			{
				ProfileId = pair.Key,
				Category = (pair.Value.Profile.Info.Settings.IsBoss() ? ESpawnCategory.Boss : ESpawnCategory.Bot),
				Side = pair.Value.Side,
				GroupId = pair.Value.Profile.Info.GroupId,
				Position = pair.Value.Position
			};
		}

		// Token: 0x06012260 RID: 74336 RVA: 0x0067DB98 File Offset: 0x0067BD98
		public LocalGameLoggerClass.GClass1887 method_3(KeyValuePair<string, Player> pair)
		{
			return new LocalGameLoggerClass.GClass1887
			{
				ProfileId = pair.Key,
				Category = ESpawnCategory.Player,
				Side = pair.Value.Side,
				GroupId = pair.Value.Profile.Info.GroupId,
				Position = pair.Value.Position
			};
		}

		// Token: 0x06012261 RID: 74337 RVA: 0x0023D5FA File Offset: 0x0023B7FA
		public bool method_4(KeyValuePair<string, Player> pair)
		{
			return pair.Value.HealthController != null && pair.Value.HealthController.IsAlive;
		}

		// Token: 0x06012262 RID: 74338 RVA: 0x0067DC00 File Offset: 0x0067BE00
		public LocalGameLoggerClass.GClass1887 method_5(KeyValuePair<string, Player> pair)
		{
			return new LocalGameLoggerClass.GClass1887
			{
				ProfileId = pair.Key,
				Category = (pair.Value.Profile.Info.Settings.IsBoss() ? ESpawnCategory.Boss : ESpawnCategory.Bot),
				Side = pair.Value.Side,
				GroupId = pair.Value.Profile.Info.GroupId,
				Position = pair.Value.Position
			};
		}

		// Token: 0x0400EC82 RID: 60546
		public static readonly LocalGameLoggerClass.Class1162 class1162_0 = new LocalGameLoggerClass.Class1162();

		// Token: 0x0400EC83 RID: 60547
		public static Func<KeyValuePair<string, Player>, LocalGameLoggerClass.GClass1887> func_0;

		// Token: 0x0400EC84 RID: 60548
		public static Func<KeyValuePair<string, Player>, bool> func_1;

		// Token: 0x0400EC85 RID: 60549
		public static Func<KeyValuePair<string, Player>, LocalGameLoggerClass.GClass1887> func_2;

		// Token: 0x0400EC86 RID: 60550
		public static Func<KeyValuePair<string, Player>, LocalGameLoggerClass.GClass1887> func_3;

		// Token: 0x0400EC87 RID: 60551
		public static Func<KeyValuePair<string, Player>, bool> func_4;

		// Token: 0x0400EC88 RID: 60552
		public static Func<KeyValuePair<string, Player>, LocalGameLoggerClass.GClass1887> func_5;
	}
}
