using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.SynchronizableObjects
{
	// Token: 0x020015AA RID: 5546
	public class AirplaneSynchronizableObject : SynchronizableObject
	{
		// Token: 0x0600AF4D RID: 44877 RVA: 0x0050F6D0 File Offset: 0x0050D8D0
		public void SetActive(bool flag)
		{
			if (this.view != null)
			{
				this.view.gameObject.SetActive(false);
			}
			if (flag)
			{
				int key = 0;
				RunddansControllerAbstractClass runddansControllerAbstractClass;
				if (RunddansControllerAbstractClass.Exist<RunddansControllerAbstractClass>(out runddansControllerAbstractClass))
				{
					runddansControllerAbstractClass.TryGetAirplaneId(out key);
				}
				if (!this._views.TryGetValue(key, out this.view))
				{
					return;
				}
				if (this.view == null)
				{
					return;
				}
				this.view.gameObject.SetActive(true);
			}
			base.gameObject.SetActive(flag);
		}

		// Token: 0x04008E12 RID: 36370
		[SerializeField]
		private Dictionary<int, AirplaneView> _views = new Dictionary<int, AirplaneView>();

		// Token: 0x04008E13 RID: 36371
		[NonSerialized]
		public AirplaneView view;
	}
}
