using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Visual;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001394 RID: 5012
	public class FlickerAmbiance : AmbianceObject<AnimationCurve>
	{
		// Token: 0x0600A023 RID: 40995 RVA: 0x004E111C File Offset: 0x004DF31C
		public override Task<bool> PerformInteraction(ELightStatus status)
		{
			FlickerAmbiance.Struct605 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.flickerAmbiance_0 = this;
			@struct.status = status;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<FlickerAmbiance.Struct605>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A025 RID: 40997 RVA: 0x001E27C8 File Offset: 0x001E09C8
		[CompilerGenerated]
		[DebuggerHidden]
		public Task<bool> method_0(ELightStatus status)
		{
			return base.PerformInteraction(status);
		}

		// Token: 0x040082D9 RID: 33497
		[SerializeField]
		private List<Flicker> _flickers;
	}
}
