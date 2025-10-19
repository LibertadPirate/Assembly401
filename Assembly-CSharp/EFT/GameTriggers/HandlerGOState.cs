using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BEF RID: 7151
	public class HandlerGOState : MonoBehaviour, GInterface457
	{
		// Token: 0x0600D8D3 RID: 55507 RVA: 0x0057C1CC File Offset: 0x0057A3CC
		public bool method_0(GameObject target)
		{
			GameObjectStateSync gameObjectStateSync;
			return target.TryGetComponent<GameObjectStateSync>(out gameObjectStateSync);
		}

		// Token: 0x0600D8D4 RID: 55508 RVA: 0x0057C1E4 File Offset: 0x0057A3E4
		public void OnValidate()
		{
			if (this._target == null)
			{
				return;
			}
			GameObjectStateSync gameObjectStateSync;
			if (this._target.TryGetComponent<GameObjectStateSync>(out gameObjectStateSync))
			{
				return;
			}
			Debug.LogError("[" + this._target.transform.GetFullPath(false) + "] should have one GameObjectStateSync component!");
		}

		// Token: 0x0600D8D5 RID: 55509 RVA: 0x0057C238 File Offset: 0x0057A438
		public void Start()
		{
			if (this._target == null)
			{
				return;
			}
			GClass3592.Instance.Subscribe(this._triggerIdEnable, new Action(this.method_4));
			GClass3592.Instance.Subscribe(this._triggerIdDisable, new Action(this.method_5));
		}

		// Token: 0x0600D8D6 RID: 55510 RVA: 0x00207A04 File Offset: 0x00205C04
		public void method_1(bool state)
		{
			if (this.method_3())
			{
				this.method_2();
				return;
			}
			if (state)
			{
				this._target.SetActive(true);
				return;
			}
			this._target.SetActive(false);
		}

		// Token: 0x0600D8D7 RID: 55511 RVA: 0x00207A31 File Offset: 0x00205C31
		public void method_2()
		{
			this._target.SetActive(!this._target.activeSelf);
		}

		// Token: 0x0600D8D8 RID: 55512 RVA: 0x00207A4C File Offset: 0x00205C4C
		public bool method_3()
		{
			return !string.IsNullOrEmpty(this._triggerIdEnable) && !string.IsNullOrEmpty(this._triggerIdDisable) && this._triggerIdEnable.Equals(this._triggerIdDisable, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x1700252E RID: 9518
		// (get) Token: 0x0600D8D9 RID: 55513 RVA: 0x00207A7E File Offset: 0x00205C7E
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield return this._triggerIdEnable;
				yield return this._triggerIdDisable;
				yield break;
			}
		}

		// Token: 0x0600D8DA RID: 55514 RVA: 0x0057C28C File Offset: 0x0057A48C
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
			if (this._triggerIdEnable.Equals(oldId))
			{
				this._triggerIdEnable = newId;
			}
			if (this._triggerIdDisable.Equals(oldId))
			{
				this._triggerIdDisable = newId;
			}
			return true;
		}

		// Token: 0x1700252F RID: 9519
		// (get) Token: 0x0600D8DB RID: 55515 RVA: 0x00207A8E File Offset: 0x00205C8E
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x17002530 RID: 9520
		// (get) Token: 0x0600D8DC RID: 55516 RVA: 0x00207A97 File Offset: 0x00205C97
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17002531 RID: 9521
		// (get) Token: 0x0600D8DD RID: 55517 RVA: 0x00207A9F File Offset: 0x00205C9F
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600D8DF RID: 55519 RVA: 0x00207AAA File Offset: 0x00205CAA
		[CompilerGenerated]
		public void method_4()
		{
			this.method_1(true);
		}

		// Token: 0x0600D8E0 RID: 55520 RVA: 0x00207AB3 File Offset: 0x00205CB3
		[CompilerGenerated]
		public void method_5()
		{
			this.method_1(false);
		}

		// Token: 0x0400A628 RID: 42536
		[SerializeField]
		private string _triggerIdEnable;

		// Token: 0x0400A629 RID: 42537
		[SerializeField]
		private string _triggerIdDisable;

		// Token: 0x0400A62A RID: 42538
		[SerializeField]
		private GameObject _target;
	}
}
