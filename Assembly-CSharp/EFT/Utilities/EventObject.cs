using System;
using System.Linq;
using Comfort.Common;
using UnityEngine;

namespace EFT.Utilities
{
	// Token: 0x020015A7 RID: 5543
	public class EventObject : MonoBehaviour
	{
		// Token: 0x17001AD8 RID: 6872
		// (get) Token: 0x0600AF3B RID: 44859 RVA: 0x001EC8EF File Offset: 0x001EAAEF
		public bool Boolean_0
		{
			get
			{
				return !Singleton<BackendConfigSettingsClass>.Instantiated || Singleton<BackendConfigSettingsClass>.Instance.EventType.Contains(this._eventType);
			}
		}

		// Token: 0x0600AF3C RID: 44860 RVA: 0x0050F028 File Offset: 0x0050D228
		public void OnEnable()
		{
			switch (this._eventAction)
			{
			case EMissingEventActionType.HideIfNotFound:
				if (!this.Boolean_0)
				{
					base.gameObject.SetActive(false);
					return;
				}
				break;
			case EMissingEventActionType.DestroyIfNotFound:
				if (!this.Boolean_0)
				{
					UnityEngine.Object.Destroy(base.gameObject);
					return;
				}
				break;
			case EMissingEventActionType.HideIfFound:
				if (this.Boolean_0)
				{
					base.gameObject.SetActive(false);
					return;
				}
				break;
			case EMissingEventActionType.DestroyIfFound:
				if (this.Boolean_0)
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x04008DF0 RID: 36336
		[SerializeField]
		private EEventType _eventType;

		// Token: 0x04008DF1 RID: 36337
		[SerializeField]
		private EMissingEventActionType _eventAction = EMissingEventActionType.HideIfNotFound;
	}
}
