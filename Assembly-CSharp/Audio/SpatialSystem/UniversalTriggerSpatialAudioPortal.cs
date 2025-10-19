using System;
using System.Collections.Generic;
using EFT.GameTriggers;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000AB5 RID: 2741
	public class UniversalTriggerSpatialAudioPortal : BaseSpatialAudioPortal, GInterface457
	{
		// Token: 0x06005897 RID: 22679 RVA: 0x001B344F File Offset: 0x001B164F
		public override void OnAwake()
		{
			this.int_0 = this._openTriggerID.GetStableHashCode();
			this.int_1 = this._closeTriggerID.GetStableHashCode();
			base.OnAwake();
		}

		// Token: 0x06005898 RID: 22680 RVA: 0x001B3479 File Offset: 0x001B1679
		public override void Subscribe()
		{
			this.action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<TriggerEvent>(new Action<TriggerEvent>(this.method_7));
			base.Subscribe();
		}

		// Token: 0x06005899 RID: 22681 RVA: 0x001B349D File Offset: 0x001B169D
		public override void Unsubscribe()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
			base.Unsubscribe();
		}

		// Token: 0x0600589A RID: 22682 RVA: 0x001B34BD File Offset: 0x001B16BD
		public void method_7(TriggerEvent triggerEvent)
		{
			if (triggerEvent.TriggerId == this.int_0)
			{
				base.SetPortalStatus(BaseSpatialAudioPortal.PortalState.Open, false);
				return;
			}
			if (triggerEvent.TriggerId == this.int_1)
			{
				base.SetPortalStatus(BaseSpatialAudioPortal.PortalState.Closed, false);
			}
		}

		// Token: 0x0600589B RID: 22683 RVA: 0x001B34EC File Offset: 0x001B16EC
		public override void SyncState()
		{
			base.State = BaseSpatialAudioPortal.PortalState.Closed;
			base.SyncState();
		}

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x0600589C RID: 22684 RVA: 0x001B34FB File Offset: 0x001B16FB
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield return this._openTriggerID;
				yield return this._closeTriggerID;
				yield break;
			}
		}

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x0600589D RID: 22685 RVA: 0x001B350B File Offset: 0x001B170B
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x0600589E RID: 22686 RVA: 0x003E70F0 File Offset: 0x003E52F0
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
			if (this._openTriggerID.Equals(oldId))
			{
				this._openTriggerID = newId;
				return true;
			}
			if (this._closeTriggerID.Equals(oldId))
			{
				this._closeTriggerID = newId;
				return true;
			}
			return false;
		}

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x0600589F RID: 22687 RVA: 0x001B3514 File Offset: 0x001B1714
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x060058A0 RID: 22688 RVA: 0x001B3517 File Offset: 0x001B1717
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x04004D75 RID: 19829
		[SerializeField]
		private string _openTriggerID;

		// Token: 0x04004D76 RID: 19830
		[SerializeField]
		private string _closeTriggerID;

		// Token: 0x04004D77 RID: 19831
		private Action action_0;

		// Token: 0x04004D78 RID: 19832
		private int int_0;

		// Token: 0x04004D79 RID: 19833
		private int int_1;
	}
}
