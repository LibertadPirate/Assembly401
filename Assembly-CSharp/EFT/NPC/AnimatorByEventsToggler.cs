using System;
using EFT.GlobalEvents;
using UnityEngine;

namespace EFT.NPC
{
	// Token: 0x02001360 RID: 4960
	public class AnimatorByEventsToggler : MonoBehaviour
	{
		// Token: 0x06009EC3 RID: 40643 RVA: 0x001E18DF File Offset: 0x001DFADF
		public void Awake()
		{
			this.toggleOnEvent.OnFilterPassed += this.method_0;
			this.toggleOffEvent.OnFilterPassed += this.method_1;
		}

		// Token: 0x06009EC4 RID: 40644 RVA: 0x001E190F File Offset: 0x001DFB0F
		public void OnDestroy()
		{
			this.toggleOnEvent.OnFilterPassed -= this.method_0;
			this.toggleOffEvent.OnFilterPassed -= this.method_1;
		}

		// Token: 0x06009EC5 RID: 40645 RVA: 0x001E193F File Offset: 0x001DFB3F
		public void method_0(BaseEventFilter filter, GClass3542 invokedEvent)
		{
			this.method_2(true);
		}

		// Token: 0x06009EC6 RID: 40646 RVA: 0x001E1948 File Offset: 0x001DFB48
		public void method_1(BaseEventFilter filter, GClass3542 invokedEvent)
		{
			this.method_2(false);
		}

		// Token: 0x06009EC7 RID: 40647 RVA: 0x001E1951 File Offset: 0x001DFB51
		public void method_2(bool toggle)
		{
			this._targetAnimator.enabled = toggle;
			if (toggle && !string.IsNullOrEmpty(this._triggerOnToggleOn))
			{
				this._targetAnimator.SetTrigger(this._triggerOnToggleOn);
			}
		}

		// Token: 0x040080F0 RID: 33008
		[SerializeField]
		private Animator _targetAnimator;

		// Token: 0x040080F1 RID: 33009
		[SerializeField]
		private string _triggerOnToggleOn;

		// Token: 0x040080F2 RID: 33010
		[SerializeField]
		private BaseEventFilter toggleOnEvent;

		// Token: 0x040080F3 RID: 33011
		[SerializeField]
		private BaseEventFilter toggleOffEvent;
	}
}
