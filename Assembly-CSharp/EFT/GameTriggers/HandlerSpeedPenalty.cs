using System;
using System.Collections.Generic;
using Comfort.Common;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BF7 RID: 7159
	public class HandlerSpeedPenalty : MonoBehaviour, GInterface457
	{
		// Token: 0x0600D92C RID: 55596 RVA: 0x0057CD24 File Offset: 0x0057AF24
		public void Start()
		{
			Singleton<GameWorld>.Instance.TriggersEmitter.Subscribe(this._triggerIdApply, new Action<TriggerEvent>(this.method_0));
			Singleton<GameWorld>.Instance.TriggersEmitter.Subscribe(this._triggerIdRemove, new Action<TriggerEvent>(this.method_1));
		}

		// Token: 0x0600D92D RID: 55597 RVA: 0x0057CD74 File Offset: 0x0057AF74
		public void method_0(TriggerEvent triggerEvent)
		{
			string originProfileId = triggerEvent.OriginProfileId;
			if (string.IsNullOrEmpty(originProfileId))
			{
				return;
			}
			this.method_2(originProfileId);
		}

		// Token: 0x0600D92E RID: 55598 RVA: 0x0057CD98 File Offset: 0x0057AF98
		public void method_1(TriggerEvent triggerEvent)
		{
			string originProfileId = triggerEvent.OriginProfileId;
			if (string.IsNullOrEmpty(originProfileId))
			{
				return;
			}
			this.method_3(originProfileId);
		}

		// Token: 0x0600D92F RID: 55599 RVA: 0x0057CDBC File Offset: 0x0057AFBC
		public void method_2(string profileId)
		{
			if (!this.hashSet_0.Add(profileId))
			{
				return;
			}
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(profileId);
			if (alivePlayerByProfileID.IsSprintEnabled)
			{
				alivePlayerByProfileID.EnableSprint(false);
			}
			if (alivePlayerByProfileID != null)
			{
				alivePlayerByProfileID.AddStateSpeedLimit(this._speedLimitPenalty, this._cause);
			}
		}

		// Token: 0x0600D930 RID: 55600 RVA: 0x0057CE10 File Offset: 0x0057B010
		public void method_3(string profileId)
		{
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(profileId);
			if (alivePlayerByProfileID != null)
			{
				alivePlayerByProfileID.RemoveStateSpeedLimit(this._cause);
			}
			this.hashSet_0.Remove(profileId);
		}

		// Token: 0x17002545 RID: 9541
		// (get) Token: 0x0600D931 RID: 55601 RVA: 0x00207E5F File Offset: 0x0020605F
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield return this._triggerIdApply;
				yield return this._triggerIdRemove;
				yield break;
			}
		}

		// Token: 0x17002546 RID: 9542
		// (get) Token: 0x0600D932 RID: 55602 RVA: 0x00207E6F File Offset: 0x0020606F
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x0600D933 RID: 55603 RVA: 0x0057CE4C File Offset: 0x0057B04C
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
			if (this._triggerIdApply.Equals(oldId))
			{
				this._triggerIdApply = newId;
				return true;
			}
			if (this._triggerIdRemove.Equals(oldId))
			{
				this._triggerIdRemove = newId;
				return true;
			}
			return false;
		}

		// Token: 0x17002547 RID: 9543
		// (get) Token: 0x0600D934 RID: 55604 RVA: 0x00207E78 File Offset: 0x00206078
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002548 RID: 9544
		// (get) Token: 0x0600D935 RID: 55605 RVA: 0x00207E7B File Offset: 0x0020607B
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x0400A65F RID: 42591
		[SerializeField]
		protected string _triggerIdApply;

		// Token: 0x0400A660 RID: 42592
		[SerializeField]
		protected string _triggerIdRemove;

		// Token: 0x0400A661 RID: 42593
		[SerializeField]
		private float _speedLimitPenalty = 0.15f;

		// Token: 0x0400A662 RID: 42594
		[SerializeField]
		private Player.ESpeedLimit _cause;

		// Token: 0x0400A663 RID: 42595
		private HashSet<string> hashSet_0 = new HashSet<string>();
	}
}
