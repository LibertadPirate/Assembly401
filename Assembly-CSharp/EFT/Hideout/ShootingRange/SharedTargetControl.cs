using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x02001496 RID: 5270
	public class SharedTargetControl : MonoBehaviour
	{
		// Token: 0x0600A8D8 RID: 43224 RVA: 0x004FA3A4 File Offset: 0x004F85A4
		public Task Run(GClass2460 targetScenario)
		{
			SharedTargetControl.Struct745 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.sharedTargetControl_0 = this;
			@struct.targetScenario = targetScenario;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SharedTargetControl.Struct745>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A8D9 RID: 43225 RVA: 0x004FA3F0 File Offset: 0x004F85F0
		public Task Complete()
		{
			SharedTargetControl.Struct744 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.sharedTargetControl_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SharedTargetControl.Struct744>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A8DA RID: 43226 RVA: 0x001E8670 File Offset: 0x001E6870
		public void Cancel()
		{
			this.gclass2472_0.Cancel();
		}

		// Token: 0x04008875 RID: 34933
		private GClass2472 gclass2472_0 = new GClass2472();
	}
}
