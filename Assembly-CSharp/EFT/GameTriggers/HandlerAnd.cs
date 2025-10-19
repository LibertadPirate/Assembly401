using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BE5 RID: 7141
	public class HandlerAnd : MonoBehaviour, GInterface457
	{
		// Token: 0x17002514 RID: 9492
		// (get) Token: 0x0600D88D RID: 55437 RVA: 0x002076D5 File Offset: 0x002058D5
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17002515 RID: 9493
		// (get) Token: 0x0600D88E RID: 55438 RVA: 0x002076DD File Offset: 0x002058DD
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				return this._inputTriggerIds;
			}
		}

		// Token: 0x17002516 RID: 9494
		// (get) Token: 0x0600D88F RID: 55439 RVA: 0x002076E5 File Offset: 0x002058E5
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				HandlerAnd.Class2564 @class = new HandlerAnd.Class2564(-2);
				@class.handlerAnd_0 = this;
				return @class;
			}
		}

		// Token: 0x0600D890 RID: 55440 RVA: 0x0057BB10 File Offset: 0x00579D10
		public bool TryRenameId(string oldId, string newId)
		{
			if (this._outputTriggerId.Equals(oldId))
			{
				this._outputTriggerId = newId;
				return true;
			}
			for (int i = 0; i < this._inputTriggerIds.Length; i++)
			{
				if (this._inputTriggerIds[i].Equals(oldId))
				{
					this._inputTriggerIds[i] = newId;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600D891 RID: 55441 RVA: 0x0057BB64 File Offset: 0x00579D64
		public void Start()
		{
			foreach (string triggerId in this._inputTriggerIds)
			{
				HandlerAnd.Class2563 @class = new HandlerAnd.Class2563();
				@class.handlerAnd_0 = this;
				@class.triggerId = triggerId;
				GClass3592.Instance.Subscribe(@class.triggerId, new Action<TriggerEvent>(@class.method_0));
			}
		}

		// Token: 0x0600D892 RID: 55442 RVA: 0x0057BBBC File Offset: 0x00579DBC
		public void method_0(string triggerId, string originProfileId)
		{
			this.hashSet_0.Add(triggerId);
			foreach (string item in this.InputTriggerIds)
			{
				if (!this.hashSet_0.Contains(item))
				{
					return;
				}
			}
			GClass3592.Instance.Emit(this._outputTriggerId, originProfileId);
		}

		// Token: 0x17002517 RID: 9495
		// (get) Token: 0x0600D893 RID: 55443 RVA: 0x002076F5 File Offset: 0x002058F5
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400A608 RID: 42504
		[SerializeField]
		private string[] _inputTriggerIds;

		// Token: 0x0400A609 RID: 42505
		[SerializeField]
		private string _outputTriggerId;

		// Token: 0x0400A60A RID: 42506
		private HashSet<string> hashSet_0 = new HashSet<string>();

		// Token: 0x02003292 RID: 12946
		[CompilerGenerated]
		public class Class2563
		{
			// Token: 0x060144F5 RID: 83189 RVA: 0x00254E63 File Offset: 0x00253063
			public void method_0(TriggerEvent triggerEvent)
			{
				this.handlerAnd_0.method_0(this.triggerId, triggerEvent.OriginProfileId);
			}

			// Token: 0x04010F8C RID: 69516
			public string triggerId;

			// Token: 0x04010F8D RID: 69517
			public HandlerAnd handlerAnd_0;
		}
	}
}
