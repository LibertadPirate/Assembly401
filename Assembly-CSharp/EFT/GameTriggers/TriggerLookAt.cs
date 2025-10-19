using System;
using System.Collections.Generic;
using Comfort.Common;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001C02 RID: 7170
	[RequireComponent(typeof(LookAtProxy))]
	public class TriggerLookAt : MonoBehaviour, GInterface457
	{
		// Token: 0x0600D976 RID: 55670 RVA: 0x0057D2D0 File Offset: 0x0057B4D0
		public void Start()
		{
			LookAtProxy lookAtProxy;
			if (!base.TryGetComponent<LookAtProxy>(out lookAtProxy))
			{
				return;
			}
			lookAtProxy.OnLookAt += this.OnLookAt;
		}

		// Token: 0x0600D977 RID: 55671 RVA: 0x0057D2FC File Offset: 0x0057B4FC
		public void OnLookAt()
		{
			if (this.bool_0)
			{
				return;
			}
			if (string.IsNullOrEmpty(this._triggerId))
			{
				return;
			}
			this.bool_0 = true;
			ClientGameWorld clientGameWorld = Singleton<GameWorld>.Instance as ClientGameWorld;
			if (clientGameWorld == null)
			{
				return;
			}
			clientGameWorld.TriggersEmitter.Emit(this._triggerId, clientGameWorld.MainPlayer.ProfileId);
		}

		// Token: 0x1700255B RID: 9563
		// (get) Token: 0x0600D978 RID: 55672 RVA: 0x00208096 File Offset: 0x00206296
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x1700255C RID: 9564
		// (get) Token: 0x0600D979 RID: 55673 RVA: 0x0020809F File Offset: 0x0020629F
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				TriggerLookAt.Class2597 @class = new TriggerLookAt.Class2597(-2);
				@class.triggerLookAt_0 = this;
				return @class;
			}
		}

		// Token: 0x0600D97A RID: 55674 RVA: 0x002080AF File Offset: 0x002062AF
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

		// Token: 0x1700255D RID: 9565
		// (get) Token: 0x0600D97B RID: 55675 RVA: 0x002080DD File Offset: 0x002062DD
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x1700255E RID: 9566
		// (get) Token: 0x0600D97C RID: 55676 RVA: 0x002080E5 File Offset: 0x002062E5
		public bool IsClientAuthority
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400A679 RID: 42617
		[SerializeField]
		private string _triggerId;

		// Token: 0x0400A67A RID: 42618
		private bool bool_0;
	}
}
