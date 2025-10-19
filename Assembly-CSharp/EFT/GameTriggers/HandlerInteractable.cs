using System;
using Comfort.Common;
using EFT.Interactive;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BF0 RID: 7152
	public class HandlerInteractable : BaseTriggerHandler
	{
		// Token: 0x0600D8E1 RID: 55521 RVA: 0x00207ABC File Offset: 0x00205CBC
		public void OnValidate()
		{
			if (this._interactable == null)
			{
				return;
			}
			this._interactableId = this._interactable.Id;
		}

		// Token: 0x0600D8E2 RID: 55522 RVA: 0x00207ADE File Offset: 0x00205CDE
		public override void OnRename()
		{
			base.OnRename();
			this.OnValidate();
		}

		// Token: 0x0600D8E3 RID: 55523 RVA: 0x00207AEC File Offset: 0x00205CEC
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._triggerId, new Action<TriggerEvent>(this.method_0));
		}

		// Token: 0x0600D8E4 RID: 55524 RVA: 0x0057C2D8 File Offset: 0x0057A4D8
		public void method_0(TriggerEvent triggerEvent)
		{
			TriggersModule triggersModule = Singleton<GameWorld>.Instance.TriggersModule;
			if (triggersModule == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(this._interactableId))
			{
				return;
			}
			triggersModule.Interact(this._interactableId, this._interactionType, triggerEvent.OriginProfileId);
		}

		// Token: 0x0400A62B RID: 42539
		[SerializeField]
		private WorldInteractiveObject _interactable;

		// Token: 0x0400A62C RID: 42540
		[SerializeField]
		private string _interactableId;

		// Token: 0x0400A62D RID: 42541
		[SerializeField]
		private EInteractionType _interactionType;
	}
}
