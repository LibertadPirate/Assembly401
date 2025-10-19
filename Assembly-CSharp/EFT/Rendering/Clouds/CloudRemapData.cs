using System;
using UnityEngine;

namespace EFT.Rendering.Clouds
{
	// Token: 0x0200130A RID: 4874
	[CreateAssetMenu(menuName = "Settings/Clouds/Create Cloud Remap Data", fileName = "CloudRemapData", order = 99)]
	public class CloudRemapData : ScriptableObject
	{
		// Token: 0x06009CAD RID: 40109 RVA: 0x004D77C4 File Offset: 0x004D59C4
		public GStruct290 RemapCloudValue(float normalizedCloudiness)
		{
			return new GStruct290(this.Layer1.R.Evaluate(normalizedCloudiness), this.Layer1.G.Evaluate(normalizedCloudiness), this.Layer1.B.Evaluate(normalizedCloudiness), this.Layer1.A.Evaluate(normalizedCloudiness));
		}

		// Token: 0x06009CAE RID: 40110 RVA: 0x004D781C File Offset: 0x004D5A1C
		public void SetRemapCloudValue(float time, GStruct290 record)
		{
			if (!record.IsValid)
			{
				return;
			}
			this.Layer1.R.AddKey(time, record.L1R);
			this.Layer1.G.AddKey(time, record.L1G);
			this.Layer1.B.AddKey(time, record.L1B);
			this.Layer1.A.AddKey(time, record.L1A);
		}

		// Token: 0x06009CAF RID: 40111 RVA: 0x004D7894 File Offset: 0x004D5A94
		public void Reset()
		{
			this.Layer1 = new CloudRemapData.Opacity
			{
				R = AnimationCurve.Constant(0f, 1f, 1f),
				G = AnimationCurve.Constant(0f, 1f, 0f),
				B = AnimationCurve.Constant(0f, 1f, 0f),
				A = AnimationCurve.Constant(0f, 1f, 0f)
			};
		}

		// Token: 0x06009CB0 RID: 40112 RVA: 0x001DFECE File Offset: 0x001DE0CE
		[ContextMenu("Make Reset")]
		public void method_0()
		{
			this.Reset();
		}

		// Token: 0x04007F3B RID: 32571
		[SerializeField]
		private CloudRemapData.Opacity Layer1;

		// Token: 0x02002CBC RID: 11452
		[Serializable]
		public struct Opacity
		{
			// Token: 0x0400FB74 RID: 64372
			public AnimationCurve R;

			// Token: 0x0400FB75 RID: 64373
			public AnimationCurve G;

			// Token: 0x0400FB76 RID: 64374
			public AnimationCurve B;

			// Token: 0x0400FB77 RID: 64375
			public AnimationCurve A;
		}
	}
}
