using System;
using EFT.Interactive;
using UnityEngine;

namespace Cutscene
{
	// Token: 0x020009FF RID: 2559
	public class InteractiveObjectCutsceneTrigger : BaseCutsceneTrigger
	{
		// Token: 0x0600535D RID: 21341 RVA: 0x001AFAE1 File Offset: 0x001ADCE1
		public override void Awake()
		{
			base.Awake();
			this.interactiveObject.OnDoorStateChanged += this.method_0;
		}

		// Token: 0x0600535E RID: 21342 RVA: 0x001AFB00 File Offset: 0x001ADD00
		public void method_0(WorldInteractiveObject obj, EDoorState prevState, EDoorState nextState)
		{
			if (this.condition.IsPassingCondition(prevState, nextState))
			{
				this.method_1();
			}
		}

		// Token: 0x0600535F RID: 21343 RVA: 0x001AFB17 File Offset: 0x001ADD17
		public void method_1()
		{
			if (this.interactiveObject.InteractingPlayer != null && this.interactiveObject.InteractingPlayer.IsYourPlayer)
			{
				base.CallStartCutscene(this.interactiveObject.InteractingPlayer);
				return;
			}
		}

		// Token: 0x040049E0 RID: 18912
		[SerializeField]
		private WorldInteractiveObject interactiveObject;

		// Token: 0x040049E1 RID: 18913
		[SerializeField]
		private InteractiveObjectCutsceneTrigger.StartCutsceneCondition condition;

		// Token: 0x02002651 RID: 9809
		[Serializable]
		public class StartCutsceneCondition
		{
			// Token: 0x0601192E RID: 71982 RVA: 0x00236E46 File Offset: 0x00235046
			public bool IsPassingCondition(EDoorState prevState, EDoorState nextState)
			{
				return prevState == this.prevObjectState && nextState == this.nextObjectState;
			}

			// Token: 0x0400E03B RID: 57403
			public EDoorState prevObjectState;

			// Token: 0x0400E03C RID: 57404
			public EDoorState nextObjectState;
		}
	}
}
