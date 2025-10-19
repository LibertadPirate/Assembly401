using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Interactive;
using EFT.Utilities;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001397 RID: 5015
	public class LampControllerAmbiance : InteractiveAmbianceObject<LampControllerAmbiance.LampControllerPattern>
	{
		// Token: 0x0600A038 RID: 41016 RVA: 0x004E123C File Offset: 0x004DF43C
		public override Task<bool> PerformInteraction(ELightStatus status)
		{
			LampControllerAmbiance.Struct608 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.lampControllerAmbiance_0 = this;
			@struct.status = status;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<LampControllerAmbiance.Struct608>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A03A RID: 41018 RVA: 0x001E2881 File Offset: 0x001E0A81
		[CompilerGenerated]
		[DebuggerHidden]
		public Task<bool> method_1(ELightStatus status)
		{
			return base.PerformInteraction(status);
		}

		// Token: 0x040082E0 RID: 33504
		public LampController AffectedObject;

		// Token: 0x02002D34 RID: 11572
		[Serializable]
		public class LampControllerPattern
		{
			// Token: 0x0400FCD1 RID: 64721
			public bool Active = true;

			// Token: 0x0400FCD2 RID: 64722
			public RandomBetweenFloats Flickering;

			// Token: 0x0400FCD3 RID: 64723
			[Range(0f, 100f)]
			public float FlickeringChance;
		}
	}
}
