using System;
using System.Collections;
using System.Collections.Generic;
using Comfort.Common;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001C03 RID: 7171
	public class TriggerZone : MonoBehaviour, GInterface457, IPhysicsTrigger
	{
		// Token: 0x1700255F RID: 9567
		// (get) Token: 0x0600D97E RID: 55678 RVA: 0x002080F0 File Offset: 0x002062F0
		public TriggerZone.ETriggerTag TriggerTag
		{
			get
			{
				return this._triggerTag;
			}
		}

		// Token: 0x0600D97F RID: 55679 RVA: 0x002080F8 File Offset: 0x002062F8
		public void Awake()
		{
			this.float_0 = this._moveDistanceToTrigger * this._moveDistanceToTrigger;
		}

		// Token: 0x0600D980 RID: 55680 RVA: 0x0057D354 File Offset: 0x0057B554
		public void OnTriggerEnter(Collider other)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(other);
			if (playerByCollider == null)
			{
				return;
			}
			this.hashSet_0.Add(playerByCollider.Id);
			if (Singleton<GameWorld>.Instance is ClientLocalGameWorld)
			{
				this.method_1(playerByCollider);
			}
		}

		// Token: 0x0600D981 RID: 55681 RVA: 0x0057D39C File Offset: 0x0057B59C
		public void OnTriggerExit(Collider other)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(other);
			if (playerByCollider == null)
			{
				return;
			}
			this.hashSet_0.Remove(playerByCollider.Id);
			if (Singleton<GameWorld>.Instance is ClientLocalGameWorld)
			{
				this.method_2(playerByCollider);
			}
		}

		// Token: 0x0600D982 RID: 55682 RVA: 0x0057D3E4 File Offset: 0x0057B5E4
		public bool method_0(Player player)
		{
			if (player == null)
			{
				return false;
			}
			if (!player.IsAI)
			{
				return false;
			}
			IAIData aidata = player.AIData;
			bool flag;
			if (aidata == null)
			{
				flag = (null != null);
			}
			else
			{
				BotOwner botOwner = aidata.BotOwner;
				if (botOwner == null)
				{
					flag = (null != null);
				}
				else
				{
					BotDifficultySettingsClass settings = botOwner.Settings;
					if (settings == null)
					{
						flag = (null != null);
					}
					else
					{
						BotSettingsComponents fileSettings = settings.FileSettings;
						flag = (((fileSettings != null) ? fileSettings.Mind : null) != null);
					}
				}
			}
			return flag && player.AIData.BotOwner.Settings.FileSettings.Mind.IGNORE_TRAP;
		}

		// Token: 0x0600D983 RID: 55683 RVA: 0x0057D460 File Offset: 0x0057B660
		public void method_1(Player player)
		{
			if (player.IsAI && this._botPolitic == TriggerZone.EBotPolitic.Ignore)
			{
				return;
			}
			this.dictionary_0.TryAdd(player.Id, 0);
			Dictionary<int, int> dictionary = this.dictionary_0;
			int id = player.Id;
			int num = dictionary[id];
			dictionary[id] = num + 1;
			if (this.dictionary_0[player.Id] != 1)
			{
				return;
			}
			if (this.method_0(player))
			{
				return;
			}
			if (this._mode == TriggerZone.ETriggerZoneMode.Enter)
			{
				this.method_4(player, this._triggerId);
				return;
			}
			if (this._mode == TriggerZone.ETriggerZoneMode.FirstEnter && this.hashSet_0.Count == 1)
			{
				this.method_4(player, this._triggerId);
				return;
			}
			if (this._mode != TriggerZone.ETriggerZoneMode.OnceEnter)
			{
				if (this._mode == TriggerZone.ETriggerZoneMode.MoveInside)
				{
					if (this.dictionary_1.ContainsKey(player.Id))
					{
						return;
					}
					this.dictionary_1.Add(player.Id, base.StartCoroutine(this.method_3(player)));
				}
				return;
			}
			if (this.bool_0)
			{
				return;
			}
			this.method_4(player, this._triggerId);
			this.bool_0 = true;
		}

		// Token: 0x0600D984 RID: 55684 RVA: 0x0057D56C File Offset: 0x0057B76C
		public void method_2(Player player)
		{
			this.dictionary_0.TryAdd(player.Id, 0);
			Dictionary<int, int> dictionary = this.dictionary_0;
			int id = player.Id;
			int num = dictionary[id];
			dictionary[id] = num - 1;
			if (this.dictionary_0[player.Id] != 0)
			{
				return;
			}
			if (this._mode == TriggerZone.ETriggerZoneMode.Exit)
			{
				this.method_4(player, this._triggerId);
				return;
			}
			if (this._mode == TriggerZone.ETriggerZoneMode.LastExit && this.hashSet_0.Count == 0)
			{
				this.method_4(player, this._triggerId);
				return;
			}
			if (this._mode == TriggerZone.ETriggerZoneMode.MoveInside)
			{
				Coroutine coroutine;
				if (!this.dictionary_1.Remove(player.Id, out coroutine))
				{
					return;
				}
				if (coroutine == null)
				{
					return;
				}
				base.StopCoroutine(coroutine);
			}
		}

		// Token: 0x0600D985 RID: 55685 RVA: 0x0020810D File Offset: 0x0020630D
		public IEnumerator method_3(Player player)
		{
			TriggerZone.Class2598 @class = new TriggerZone.Class2598(0);
			@class.triggerZone_0 = this;
			@class.player = player;
			return @class;
		}

		// Token: 0x0600D986 RID: 55686 RVA: 0x00208123 File Offset: 0x00206323
		public void method_4(Player player, string trigger)
		{
			if (string.IsNullOrEmpty(trigger))
			{
				return;
			}
			Singleton<GameWorld>.Instance.TriggersEmitter.Emit(trigger, player.ProfileId);
		}

		// Token: 0x17002560 RID: 9568
		// (get) Token: 0x0600D987 RID: 55687 RVA: 0x00208144 File Offset: 0x00206344
		public string Description
		{
			get
			{
				return base.gameObject.name;
			}
		}

		// Token: 0x17002561 RID: 9569
		// (get) Token: 0x0600D988 RID: 55688 RVA: 0x00208151 File Offset: 0x00206351
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x17002562 RID: 9570
		// (get) Token: 0x0600D989 RID: 55689 RVA: 0x0020815A File Offset: 0x0020635A
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				TriggerZone.Class2600 @class = new TriggerZone.Class2600(-2);
				@class.triggerZone_0 = this;
				return @class;
			}
		}

		// Token: 0x0600D98A RID: 55690 RVA: 0x0020816A File Offset: 0x0020636A
		public bool TryRenameId(string oldId, string newId)
		{
			if (string.IsNullOrEmpty(oldId))
			{
				return false;
			}
			if (string.IsNullOrEmpty(newId))
			{
				return false;
			}
			if (!oldId.Equals(this._triggerId))
			{
				return false;
			}
			this._triggerId = newId;
			return true;
		}

		// Token: 0x17002563 RID: 9571
		// (get) Token: 0x0600D98B RID: 55691 RVA: 0x00208198 File Offset: 0x00206398
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002564 RID: 9572
		// (get) Token: 0x0600D98C RID: 55692 RVA: 0x0020819B File Offset: 0x0020639B
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17002565 RID: 9573
		// (get) Token: 0x0600D98E RID: 55694 RVA: 0x002081CC File Offset: 0x002063CC
		// (set) Token: 0x0600D98F RID: 55695 RVA: 0x002081D4 File Offset: 0x002063D4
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

		// Token: 0x0400A67B RID: 42619
		[Tooltip("Режимы:\nEnter - любой вход в зону.\nEnter - любой выход из зоны.\nFirstEnter - первый игрок вошел в зону (сбрасывается после выхода последнего).\nLastExit - последний игрок вышел из зоны.")]
		[SerializeField]
		private TriggerZone.ETriggerZoneMode _mode;

		// Token: 0x0400A67C RID: 42620
		[SerializeField]
		private string _triggerId;

		// Token: 0x0400A67D RID: 42621
		[SerializeField]
		private TriggerZone.ETriggerTag _triggerTag;

		// Token: 0x0400A67E RID: 42622
		[SerializeField]
		private TriggerZone.EBotPolitic _botPolitic;

		// Token: 0x0400A67F RID: 42623
		[SerializeField]
		private float _moveDistanceToTrigger;

		// Token: 0x0400A680 RID: 42624
		private float float_0;

		// Token: 0x0400A681 RID: 42625
		private Dictionary<int, int> dictionary_0 = new Dictionary<int, int>();

		// Token: 0x0400A682 RID: 42626
		private Dictionary<int, Coroutine> dictionary_1 = new Dictionary<int, Coroutine>();

		// Token: 0x0400A683 RID: 42627
		private HashSet<int> hashSet_0 = new HashSet<int>();

		// Token: 0x0400A684 RID: 42628
		private bool bool_0;

		// Token: 0x020032D6 RID: 13014
		public enum ETriggerTag
		{
			// Token: 0x04011057 RID: 69719
			None,
			// Token: 0x04011058 RID: 69720
			Trap
		}

		// Token: 0x020032D7 RID: 13015
		public enum ETriggerZoneMode
		{
			// Token: 0x0401105A RID: 69722
			Enter,
			// Token: 0x0401105B RID: 69723
			Exit,
			// Token: 0x0401105C RID: 69724
			FirstEnter,
			// Token: 0x0401105D RID: 69725
			LastExit,
			// Token: 0x0401105E RID: 69726
			OnceEnter,
			// Token: 0x0401105F RID: 69727
			MoveInside
		}

		// Token: 0x020032D8 RID: 13016
		public enum EBotPolitic
		{
			// Token: 0x04011061 RID: 69729
			Default,
			// Token: 0x04011062 RID: 69730
			Ignore
		}
	}
}
