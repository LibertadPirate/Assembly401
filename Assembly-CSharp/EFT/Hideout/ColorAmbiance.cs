using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001393 RID: 5011
	public class ColorAmbiance : AmbianceObject<Color>
	{
		// Token: 0x0600A020 RID: 40992 RVA: 0x004E10D0 File Offset: 0x004DF2D0
		public override Task<bool> PerformInteraction(ELightStatus status)
		{
			ColorAmbiance.Struct604 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.colorAmbiance_0 = this;
			@struct.status = status;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ColorAmbiance.Struct604>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A022 RID: 40994 RVA: 0x001E27B7 File Offset: 0x001E09B7
		[CompilerGenerated]
		[DebuggerHidden]
		public Task<bool> method_0(ELightStatus status)
		{
			return base.PerformInteraction(status);
		}

		// Token: 0x040082D8 RID: 33496
		[SerializeField]
		private Light[] _lights;
	}
}
