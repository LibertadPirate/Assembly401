using System;
using System.Collections.Generic;
using Comfort.Common;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BF5 RID: 7157
	public class HandlerRequirements : SerializedMonoBehaviour, GInterface457
	{
		// Token: 0x1700253E RID: 9534
		// (get) Token: 0x0600D91A RID: 55578 RVA: 0x00207DAF File Offset: 0x00205FAF
		public TriggersModule TriggersModule_0
		{
			get
			{
				return Singleton<GameWorld>.Instance.TriggersModule;
			}
		}

		// Token: 0x0600D91B RID: 55579 RVA: 0x00207DBB File Offset: 0x00205FBB
		public void OnValidate()
		{
			if (this._triggerRequirement == null)
			{
				this._triggerRequirement = Array.Empty<ITriggerRequirement>();
			}
		}

		// Token: 0x0600D91C RID: 55580 RVA: 0x0057CAA0 File Offset: 0x0057ACA0
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._inputTriggerId, new Action<TriggerEvent>(this.method_0));
			ITriggerRequirement[] triggerRequirement = this._triggerRequirement;
			for (int i = 0; i < triggerRequirement.Length; i++)
			{
				triggerRequirement[i].Start();
			}
		}

		// Token: 0x0600D91D RID: 55581 RVA: 0x0057CAE8 File Offset: 0x0057ACE8
		public void method_0(TriggerEvent triggerEvent)
		{
			if (triggerEvent.OriginProfileId == null)
			{
				return;
			}
			if (this.TriggersModule_0 == null)
			{
				return;
			}
			foreach (ITriggerRequirement triggerRequirement2 in this._triggerRequirement)
			{
				if (!this.TriggersModule_0.Check(triggerRequirement2, triggerEvent.OriginProfileId))
				{
					return;
				}
			}
			foreach (ITriggerRequirement triggerRequirement3 in this._triggerRequirement)
			{
				if (!this.TriggersModule_0.TryRedeem(triggerRequirement3, triggerEvent.OriginProfileId))
				{
					return;
				}
			}
			GClass3592.Instance.Emit(this._outputTriggerId, triggerEvent.OriginProfileId);
		}

		// Token: 0x1700253F RID: 9535
		// (get) Token: 0x0600D91E RID: 55582 RVA: 0x00207DD0 File Offset: 0x00205FD0
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				HandlerRequirements.Class2586 @class = new HandlerRequirements.Class2586(-2);
				@class.handlerRequirements_0 = this;
				return @class;
			}
		}

		// Token: 0x17002540 RID: 9536
		// (get) Token: 0x0600D91F RID: 55583 RVA: 0x00207DE0 File Offset: 0x00205FE0
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				HandlerRequirements.Class2587 @class = new HandlerRequirements.Class2587(-2);
				@class.handlerRequirements_0 = this;
				return @class;
			}
		}

		// Token: 0x0600D920 RID: 55584 RVA: 0x0057CB80 File Offset: 0x0057AD80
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
			if (this._inputTriggerId.Equals(oldId))
			{
				this._inputTriggerId = newId;
				return true;
			}
			if (this._outputTriggerId.Equals(oldId))
			{
				this._outputTriggerId = newId;
				return true;
			}
			return false;
		}

		// Token: 0x17002541 RID: 9537
		// (get) Token: 0x0600D921 RID: 55585 RVA: 0x00207DF0 File Offset: 0x00205FF0
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17002542 RID: 9538
		// (get) Token: 0x0600D922 RID: 55586 RVA: 0x00207DF8 File Offset: 0x00205FF8
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400A652 RID: 42578
		[SerializeField]
		private string _inputTriggerId;

		// Token: 0x0400A653 RID: 42579
		[SerializeField]
		private string _outputTriggerId;

		// Token: 0x0400A654 RID: 42580
		[SerializeField]
		private ITriggerRequirement[] _triggerRequirement;
	}
}
