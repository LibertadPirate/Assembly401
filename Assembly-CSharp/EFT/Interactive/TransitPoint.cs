using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CBF RID: 7359
	[DisallowMultipleComponent]
	public class TransitPoint : MonoBehaviour, IPhysicsTrigger, GInterface177
	{
		// Token: 0x170026BE RID: 9918
		// (get) Token: 0x0600E0D8 RID: 57560 RVA: 0x0020D940 File Offset: 0x0020BB40
		// (set) Token: 0x0600E0D9 RID: 57561 RVA: 0x0020D948 File Offset: 0x0020BB48
		public TransitControllerAbstractClass Controller { get; set; }

		// Token: 0x170026BF RID: 9919
		// (get) Token: 0x0600E0DA RID: 57562 RVA: 0x0020D951 File Offset: 0x0020BB51
		// (set) Token: 0x0600E0DB RID: 57563 RVA: 0x0020D959 File Offset: 0x0020BB59
		public bool Enabled { get; set; }

		// Token: 0x170026C0 RID: 9920
		// (get) Token: 0x0600E0DC RID: 57564 RVA: 0x0020D962 File Offset: 0x0020BB62
		// (set) Token: 0x0600E0DD RID: 57565 RVA: 0x0020D96A File Offset: 0x0020BB6A
		public bool IsActive { get; set; }

		// Token: 0x0600E0DE RID: 57566 RVA: 0x005983C8 File Offset: 0x005965C8
		public void OnTriggerEnter(Collider col)
		{
			if (!this.Enabled || this.Controller == null)
			{
				return;
			}
			if (this.parameters.events && !this.parameters.eventsEnable)
			{
				return;
			}
			Player player;
			if (!TransitPoint.smethod_0(col, out player))
			{
				return;
			}
			TransitDataClass transitDataClass;
			if (!this.Controller.summonedTransits.TryGetValue(player.ProfileId, out transitDataClass))
			{
				return;
			}
			if (this.parameters.events && !transitDataClass.events)
			{
				return;
			}
			if (!this.IsActive)
			{
				this.Controller.InactivePointNotification(player.Id, this.parameters.id);
				this.hashSet_0.Add(player);
				return;
			}
			TransitControllerAbstractClass controller = this.Controller;
			if (controller == null)
			{
				return;
			}
			Action<TransitPoint, Player> onPlayerEnter = controller.OnPlayerEnter;
			if (onPlayerEnter == null)
			{
				return;
			}
			onPlayerEnter(this, player);
		}

		// Token: 0x0600E0DF RID: 57567 RVA: 0x00598494 File Offset: 0x00596694
		public void OnTriggerExit(Collider col)
		{
			if (!this.Enabled || this.Controller == null)
			{
				return;
			}
			if (this.parameters.events && !this.parameters.eventsEnable)
			{
				return;
			}
			Player player;
			if (!TransitPoint.smethod_0(col, out player))
			{
				return;
			}
			if (!this.Controller.summonedTransits.ContainsKey(player.ProfileId))
			{
				return;
			}
			this.hashSet_0.Remove(player);
			TransitControllerAbstractClass controller = this.Controller;
			if (controller == null)
			{
				return;
			}
			Action<TransitPoint, Player> onPlayerExit = controller.OnPlayerExit;
			if (onPlayerExit == null)
			{
				return;
			}
			onPlayerExit(this, player);
		}

		// Token: 0x170026C1 RID: 9921
		// (get) Token: 0x0600E0E0 RID: 57568 RVA: 0x0020D973 File Offset: 0x0020BB73
		public string Description
		{
			get
			{
				return this.parameters.name;
			}
		}

		// Token: 0x0600E0E1 RID: 57569 RVA: 0x0059851C File Offset: 0x0059671C
		public void Update()
		{
			if (!this.Enabled || this.Controller == null)
			{
				return;
			}
			if (this.parameters.events && !this.parameters.eventsEnable)
			{
				return;
			}
			double utcNowUnix = EFTDateTimeClass.UtcNowUnix;
			if (utcNowUnix - this.double_0 < 1.0)
			{
				return;
			}
			this.double_0 = utcNowUnix;
			this.method_8();
			this.method_9();
		}

		// Token: 0x0600E0E2 RID: 57570 RVA: 0x00598584 File Offset: 0x00596784
		public bool method_0(string groupId)
		{
			bool flag;
			return this.dictionary_3.TryGetValue(groupId, out flag) && flag;
		}

		// Token: 0x0600E0E3 RID: 57571 RVA: 0x005985A4 File Offset: 0x005967A4
		public void GroupEnter(Player player)
		{
			bool flag = player.Side == EPlayerSide.Savage;
			string groupId = player.GroupId;
			if (groupId != null)
			{
				if (this.dictionary_2.ContainsKey(groupId))
				{
					this.method_3(player, groupId);
					return;
				}
				if (TransitPoint.smethod_1(groupId).Count(new Func<IPlayer, bool>(TransitPoint.Class2663.class2663_0.method_0)) > 1)
				{
					this.method_2(groupId, flag);
					this.method_3(player, groupId);
					return;
				}
			}
			foreach (string text in this.dictionary_2.Keys.ToList<string>())
			{
				if (this.method_0(text) == flag)
				{
					int num = this.dictionary_2[text];
					if (num < 5)
					{
						int num2 = TransitPoint.smethod_1(text).Count(new Func<IPlayer, bool>(this.method_10));
						if (num + num2 < 5)
						{
							this.method_3(player, text);
							return;
						}
					}
				}
			}
			this.method_2(player.ProfileId, flag);
			this.method_3(player, player.ProfileId);
		}

		// Token: 0x0600E0E4 RID: 57572 RVA: 0x0020D980 File Offset: 0x0020BB80
		public void method_1(Player player, IPlayer lastAggressor, DamageInfoStruct damageInfo, EBodyPart part)
		{
			this.GroupExit(player);
		}

		// Token: 0x0600E0E5 RID: 57573 RVA: 0x0020D989 File Offset: 0x0020BB89
		public void method_2(string groupId, bool isSavage)
		{
			this.dictionary_1.Add(groupId, (int)this.parameters.time);
			this.dictionary_2.Add(groupId, 0);
			this.dictionary_3.Add(groupId, isSavage);
		}

		// Token: 0x0600E0E6 RID: 57574 RVA: 0x005986C8 File Offset: 0x005968C8
		public void method_3(Player player, string groupId)
		{
			string profileId = player.ProfileId;
			this.dictionary_0.Add(profileId, groupId);
			this.method_4(groupId, 1, profileId);
			player.OnPlayerDead += this.method_1;
			this.method_5(profileId, groupId);
		}

		// Token: 0x0600E0E7 RID: 57575 RVA: 0x0059870C File Offset: 0x0059690C
		public void GroupExit(Player player)
		{
			string profileId = player.ProfileId;
			string text;
			if (!this.dictionary_0.TryGetValue(profileId, out text))
			{
				return;
			}
			this.method_4(text, -1, profileId);
			this.dictionary_0.Remove(profileId);
			if (this.dictionary_2[text] == 0)
			{
				this.dictionary_2.Remove(text);
				this.dictionary_1.Remove(text);
				this.dictionary_3.Remove(text);
			}
			player.OnPlayerDead -= this.method_1;
		}

		// Token: 0x0600E0E8 RID: 57576 RVA: 0x00598790 File Offset: 0x00596990
		public void method_4(string groupId, int value, string profile)
		{
			Dictionary<string, int> dictionary = this.dictionary_2;
			string text = groupId;
			dictionary[text] += value;
			Dictionary<int, byte> dictionary2 = new Dictionary<int, byte>();
			foreach (KeyValuePair<string, string> keyValuePair in this.dictionary_0)
			{
				string text2;
				keyValuePair.Deconstruct(out text, out text2);
				string text3 = text;
				string text4 = text2;
				if ((value != -1 || !text3.Equals(profile)) && text4.Equals(groupId))
				{
					dictionary2.Add(this.Controller.transitPlayers[text3], (byte)this.dictionary_2[groupId]);
				}
			}
			if (dictionary2.Count > 0)
			{
				this.Controller.Sizes(dictionary2);
			}
		}

		// Token: 0x0600E0E9 RID: 57577 RVA: 0x00598864 File Offset: 0x00596A64
		public void method_5(string profileId, string groupId)
		{
			Dictionary<int, ushort> timers = new Dictionary<int, ushort>
			{
				{
					this.Controller.transitPlayers[profileId],
					(ushort)this.dictionary_1[groupId]
				}
			};
			this.Controller.Timers(this.parameters.id, timers);
		}

		// Token: 0x0600E0EA RID: 57578 RVA: 0x005988B4 File Offset: 0x00596AB4
		public HashSet<string> method_6(string groupId, out HashSet<string> singlePlayers, out HashSet<string> partyPlayers, out bool partyIsFull)
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (KeyValuePair<string, string> keyValuePair in this.dictionary_0)
			{
				string text;
				string text2;
				keyValuePair.Deconstruct(out text, out text2);
				string item = text;
				if (text2.Equals(groupId))
				{
					hashSet.Add(item);
				}
			}
			singlePlayers = new HashSet<string>(hashSet);
			partyPlayers = new HashSet<string>();
			partyIsFull = true;
			foreach (IPlayer player in Singleton<GameWorld>.Instance.GroupPlayers(groupId, null))
			{
				if (player.HealthController.IsAlive)
				{
					string profileId = player.ProfileId;
					if (!hashSet.Contains(profileId))
					{
						partyIsFull = false;
					}
					else
					{
						singlePlayers.Remove(profileId);
						partyPlayers.Add(profileId);
					}
				}
			}
			return hashSet;
		}

		// Token: 0x0600E0EB RID: 57579 RVA: 0x005989B8 File Offset: 0x00596BB8
		public void method_7(HashSet<string> players)
		{
			int count = players.Count;
			if (players.Count == 0)
			{
				return;
			}
			string hash = Guid.NewGuid().ToString();
			Dictionary<string, ProfileKey> dictionary = new Dictionary<string, ProfileKey>();
			foreach (string text in players)
			{
				string keyId;
				if (this.Controller.profileKeys.TryGetValue(text, out keyId))
				{
					Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(text);
					if (!(alivePlayerByProfileID == null))
					{
						dictionary.Add(text, new ProfileKey
						{
							_id = text,
							keyId = keyId,
							isSolo = string.IsNullOrEmpty(alivePlayerByProfileID.GroupId)
						});
					}
				}
			}
			foreach (string text2 in players)
			{
				if (!this.Controller.alreadyTransits.ContainsKey(text2))
				{
					Player everExistedPlayerByID = Singleton<GameWorld>.Instance.GetEverExistedPlayerByID(text2);
					this.Controller.Transit(this, count, hash, dictionary, everExistedPlayerByID);
					this.GroupExit(everExistedPlayerByID);
				}
			}
		}

		// Token: 0x0600E0EC RID: 57580 RVA: 0x00598B00 File Offset: 0x00596D00
		public void method_8()
		{
			foreach (string text in this.dictionary_1.Keys.ToList<string>())
			{
				Dictionary<string, int> dictionary = this.dictionary_1;
				string key = text;
				dictionary[key]--;
				if (this.dictionary_1[text] <= 0)
				{
					HashSet<string> hashSet2;
					HashSet<string> hashSet3;
					bool flag;
					HashSet<string> hashSet = this.method_6(text, out hashSet2, out hashSet3, out flag);
					this.method_7(flag ? hashSet : hashSet2);
				}
			}
		}

		// Token: 0x0600E0ED RID: 57581 RVA: 0x00598BA4 File Offset: 0x00596DA4
		public void method_9()
		{
			if (this.IsActive)
			{
				return;
			}
			LocationSettingsClass.Location.TransitParameters transitParameters = this.parameters;
			int num = transitParameters.activateAfterSec - 1;
			transitParameters.activateAfterSec = num;
			if (num > 0)
			{
				return;
			}
			this.IsActive = true;
			foreach (Player player in this.hashSet_0)
			{
				if (!(player == null))
				{
					TransitControllerAbstractClass controller = this.Controller;
					if (controller != null)
					{
						Action<TransitPoint, Player> onPlayerEnter = controller.OnPlayerEnter;
						if (onPlayerEnter != null)
						{
							onPlayerEnter(this, player);
						}
					}
				}
			}
		}

		// Token: 0x0600E0EE RID: 57582 RVA: 0x0020D9BC File Offset: 0x0020BBBC
		public static bool smethod_0(Collider col, out Player player)
		{
			player = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			return player != null;
		}

		// Token: 0x0600E0EF RID: 57583 RVA: 0x0020D9D3 File Offset: 0x0020BBD3
		public static IEnumerable<IPlayer> smethod_1(string groupId)
		{
			return Singleton<GameWorld>.Instance.GroupPlayers(groupId, null);
		}

		// Token: 0x170026C2 RID: 9922
		// (get) Token: 0x0600E0F1 RID: 57585 RVA: 0x0020DA20 File Offset: 0x0020BC20
		// (set) Token: 0x0600E0F2 RID: 57586 RVA: 0x0020DA28 File Offset: 0x0020BC28
		public bool enabled
		{
			get
			{
				return base.enabled;
			}
			set
			{
				base.enabled = value;
			}
		}

		// Token: 0x0600E0F3 RID: 57587 RVA: 0x0020DA31 File Offset: 0x0020BC31
		[CompilerGenerated]
		public bool method_10(IPlayer p)
		{
			return !this.dictionary_0.ContainsKey(p.ProfileId) && p.HealthController.IsAlive;
		}

		// Token: 0x0400A9D5 RID: 43477
		public const int MAX_GROUP_SIZE = 5;

		// Token: 0x0400A9D6 RID: 43478
		public LocationSettingsClass.Location.TransitParameters parameters;

		// Token: 0x0400A9D7 RID: 43479
		[CompilerGenerated]
		private TransitControllerAbstractClass transitControllerAbstractClass;

		// Token: 0x0400A9D8 RID: 43480
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400A9D9 RID: 43481
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x0400A9DA RID: 43482
		private readonly Dictionary<string, string> dictionary_0 = new Dictionary<string, string>();

		// Token: 0x0400A9DB RID: 43483
		private readonly Dictionary<string, int> dictionary_1 = new Dictionary<string, int>();

		// Token: 0x0400A9DC RID: 43484
		private readonly Dictionary<string, int> dictionary_2 = new Dictionary<string, int>();

		// Token: 0x0400A9DD RID: 43485
		private readonly Dictionary<string, bool> dictionary_3 = new Dictionary<string, bool>();

		// Token: 0x0400A9DE RID: 43486
		private double double_0;

		// Token: 0x0400A9DF RID: 43487
		private readonly HashSet<Player> hashSet_0 = new HashSet<Player>();

		// Token: 0x0200333F RID: 13119
		[CompilerGenerated]
		[Serializable]
		public class Class2663
		{
			// Token: 0x06014773 RID: 83827 RVA: 0x00256561 File Offset: 0x00254761
			public bool method_0(IPlayer p)
			{
				return p.HealthController.IsAlive;
			}

			// Token: 0x040111FB RID: 70139
			public static readonly TransitPoint.Class2663 class2663_0 = new TransitPoint.Class2663();

			// Token: 0x040111FC RID: 70140
			public static Func<IPlayer, bool> func_0;
		}
	}
}
