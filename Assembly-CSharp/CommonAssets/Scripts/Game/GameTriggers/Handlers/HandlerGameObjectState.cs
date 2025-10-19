using System;
using EFT.GameTriggers;
using UnityEngine;

namespace CommonAssets.Scripts.Game.GameTriggers.Handlers
{
	// Token: 0x02000E46 RID: 3654
	public class HandlerGameObjectState : BaseTriggerHandler
	{
		// Token: 0x0600719A RID: 29082 RVA: 0x0044D4F0 File Offset: 0x0044B6F0
		public void Awake()
		{
			if (!this._resetStateOnAwake)
			{
				return;
			}
			if (this._controlledGameObjects != null && this._controlledGameObjects.Length != 0)
			{
				GameObject[] controlledGameObjects = this._controlledGameObjects;
				for (int i = 0; i < controlledGameObjects.Length; i++)
				{
					controlledGameObjects[i].SetActive(!this._targetState);
				}
				return;
			}
		}

		// Token: 0x0600719B RID: 29083 RVA: 0x001C4408 File Offset: 0x001C2608
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._triggerId, new Action<TriggerEvent>(this.method_0));
		}

		// Token: 0x0600719C RID: 29084 RVA: 0x0044D540 File Offset: 0x0044B740
		public void method_0(TriggerEvent triggerEvent)
		{
			if (this._controlledGameObjects != null && this._controlledGameObjects.Length != 0)
			{
				GameObject[] controlledGameObjects = this._controlledGameObjects;
				for (int i = 0; i < controlledGameObjects.Length; i++)
				{
					controlledGameObjects[i].SetActive(this._targetState);
				}
				return;
			}
		}

		// Token: 0x04006256 RID: 25174
		[SerializeField]
		private GameObject[] _controlledGameObjects;

		// Token: 0x04006257 RID: 25175
		[SerializeField]
		private bool _targetState;

		// Token: 0x04006258 RID: 25176
		[SerializeField]
		private bool _resetStateOnAwake;
	}
}
