using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace EFT.Interactive
{
	// Token: 0x02001CCD RID: 7373
	public class DoorSwitch : Door
	{
		// Token: 0x0600E195 RID: 57749 RVA: 0x0020E10D File Offset: 0x0020C30D
		public override IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
		{
			DoorSwitch.Class2673 @class = new DoorSwitch.Class2673(0);
			@class.doorSwitch_0 = this;
			@class.state = state;
			@class.isLocalInteraction = isLocalInteraction;
			@class.speed = speed;
			return @class;
		}

		// Token: 0x170026DE RID: 9950
		// (get) Token: 0x0600E196 RID: 57750 RVA: 0x0020E131 File Offset: 0x0020C331
		public bool HasAuthority
		{
			get
			{
				return !WorldInteractiveObject.InteractionShouldBeConfirmed;
			}
		}

		// Token: 0x0600E198 RID: 57752 RVA: 0x0020E143 File Offset: 0x0020C343
		[CompilerGenerated]
		[DebuggerHidden]
		public IEnumerator method_8(EDoorState state, bool isLocalInteraction, float speed)
		{
			return base.SmoothDoorOpenCoroutine(state, isLocalInteraction, speed);
		}

		// Token: 0x0400AA4D RID: 43597
		public Switch SwitchToTrigger;
	}
}
