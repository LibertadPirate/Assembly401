using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace EFT.Hideout
{
	// Token: 0x0200139A RID: 5018
	public class SetActiveAmbiance : AmbianceObject<bool>
	{
		// Token: 0x0600A048 RID: 41032 RVA: 0x004E13A4 File Offset: 0x004DF5A4
		public override Task<bool> PerformInteraction(ELightStatus status)
		{
			SetActiveAmbiance.Struct610 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.setActiveAmbiance_0 = this;
			@struct.status = status;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SetActiveAmbiance.Struct610>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A04A RID: 41034 RVA: 0x001E28CD File Offset: 0x001E0ACD
		[CompilerGenerated]
		[DebuggerHidden]
		public Task<bool> method_0(ELightStatus status)
		{
			return base.PerformInteraction(status);
		}
	}
}
