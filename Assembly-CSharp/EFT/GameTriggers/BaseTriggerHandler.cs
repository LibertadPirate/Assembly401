using System;
using System.Collections.Generic;
using Comfort.Common;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BE4 RID: 7140
	public abstract class BaseTriggerHandler : MonoBehaviour, GInterface457
	{
		// Token: 0x17002510 RID: 9488
		// (get) Token: 0x0600D885 RID: 55429 RVA: 0x00207698 File Offset: 0x00205898
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				BaseTriggerHandler.Class2561 @class = new BaseTriggerHandler.Class2561(-2);
				@class.baseTriggerHandler_0 = this;
				return @class;
			}
		}

		// Token: 0x0600D886 RID: 55430 RVA: 0x002076A8 File Offset: 0x002058A8
		public virtual void OnRename()
		{
		}

		// Token: 0x0600D887 RID: 55431 RVA: 0x0057BAC0 File Offset: 0x00579CC0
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
			if (string.IsNullOrEmpty(this._triggerId))
			{
				return false;
			}
			if (!this._triggerId.Equals(oldId))
			{
				return false;
			}
			this._triggerId = newId;
			this.OnRename();
			return true;
		}

		// Token: 0x17002511 RID: 9489
		// (get) Token: 0x0600D888 RID: 55432 RVA: 0x002076AA File Offset: 0x002058AA
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x0600D889 RID: 55433 RVA: 0x002076B3 File Offset: 0x002058B3
		public bool HasAuthority()
		{
			return Singleton<GameWorld>.Instance is ClientLocalGameWorld;
		}

		// Token: 0x17002512 RID: 9490
		// (get) Token: 0x0600D88A RID: 55434 RVA: 0x002076C2 File Offset: 0x002058C2
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002513 RID: 9491
		// (get) Token: 0x0600D88B RID: 55435 RVA: 0x002076C5 File Offset: 0x002058C5
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x0600D88C RID: 55436 RVA: 0x002076CD File Offset: 0x002058CD
		public BaseTriggerHandler()
		{
		}

		// Token: 0x0400A607 RID: 42503
		[SerializeField]
		protected string _triggerId;
	}
}
