using System;
using System.Collections.Generic;
using Comfort.Common;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BEE RID: 7150
	public class HandlerFilterOnce : MonoBehaviour, GInterface457
	{
		// Token: 0x0600D8CB RID: 55499 RVA: 0x0057C094 File Offset: 0x0057A294
		public void Start()
		{
			this.hashSet_0.Clear();
			foreach (string text in this._inputTriggerIds)
			{
				this.hashSet_0.Add(text.GetStableHashCode());
			}
			this.int_0 = this._resetTriggerId.GetStableHashCode();
			Singleton<GameWorld>.Instance.TriggersEmitter.Subscribe(this._inputTriggerIds, new Action<TriggerEvent>(this.method_0));
		}

		// Token: 0x0600D8CC RID: 55500 RVA: 0x0057C10C File Offset: 0x0057A30C
		public void method_0(TriggerEvent triggerEvent)
		{
			if (this.bool_0)
			{
				if (triggerEvent.TriggerId.Equals(this.int_0))
				{
					this.bool_0 = false;
				}
				return;
			}
			if (!this.hashSet_0.Contains(triggerEvent.TriggerId))
			{
				return;
			}
			this.bool_0 = true;
			Singleton<GameWorld>.Instance.TriggersEmitter.Emit(this._outputTriggerId, triggerEvent.OriginProfileId);
		}

		// Token: 0x1700252A RID: 9514
		// (get) Token: 0x0600D8CD RID: 55501 RVA: 0x002079C6 File Offset: 0x00205BC6
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				foreach (string text in this._inputTriggerIds)
				{
					yield return text;
				}
				string[] array = null;
				yield return this._resetTriggerId;
				yield break;
			}
		}

		// Token: 0x1700252B RID: 9515
		// (get) Token: 0x0600D8CE RID: 55502 RVA: 0x002079D6 File Offset: 0x00205BD6
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				HandlerFilterOnce.Class2581 @class = new HandlerFilterOnce.Class2581(-2);
				@class.handlerFilterOnce_0 = this;
				return @class;
			}
		}

		// Token: 0x0600D8CF RID: 55503 RVA: 0x0057C178 File Offset: 0x0057A378
		public bool TryRenameId(string oldId, string newId)
		{
			for (int i = 0; i < this._inputTriggerIds.Length; i++)
			{
				if (this._inputTriggerIds[i].Equals(oldId))
				{
					this._inputTriggerIds[i] = newId;
					return true;
				}
			}
			if (this._resetTriggerId.Equals(oldId))
			{
				this._resetTriggerId = newId;
				return true;
			}
			return false;
		}

		// Token: 0x1700252C RID: 9516
		// (get) Token: 0x0600D8D0 RID: 55504 RVA: 0x002079E6 File Offset: 0x00205BE6
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700252D RID: 9517
		// (get) Token: 0x0600D8D1 RID: 55505 RVA: 0x002079E9 File Offset: 0x00205BE9
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x0400A622 RID: 42530
		[SerializeField]
		private string[] _inputTriggerIds;

		// Token: 0x0400A623 RID: 42531
		[SerializeField]
		private string _outputTriggerId;

		// Token: 0x0400A624 RID: 42532
		[SerializeField]
		private string _resetTriggerId;

		// Token: 0x0400A625 RID: 42533
		private readonly HashSet<int> hashSet_0 = new HashSet<int>();

		// Token: 0x0400A626 RID: 42534
		private bool bool_0;

		// Token: 0x0400A627 RID: 42535
		private int int_0;
	}
}
