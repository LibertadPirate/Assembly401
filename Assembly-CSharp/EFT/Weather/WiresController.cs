using System;
using UnityEngine;

namespace EFT.Weather
{
	// Token: 0x0200157B RID: 5499
	[Serializable]
	public class WiresController
	{
		// Token: 0x0600AE60 RID: 44640 RVA: 0x0050CED4 File Offset: 0x0050B0D4
		public void Update(Vector2 wind)
		{
			Vector3 vector = new Vector3(wind.x, 0f, wind.y).normalized;
			float num = Mathf.Min(wind.magnitude * this.StrengthMultiplyer, this.MaxValue);
			vector *= num;
			float freqMult = 1f + num * this.FreqDelta;
			float num2 = num / this.MaxValue;
			this.WindFuncOffsetAndScale.x = this.WiresMaxWindOffsetMultiplier * num2;
			this.WindFuncOffsetAndScale.y = Mathf.Lerp(1f, this.WiresMaxWindAmplitudeMultiplier, num2);
			this.method_0(vector, num2, freqMult);
		}

		// Token: 0x0600AE61 RID: 44641 RVA: 0x0050CF74 File Offset: 0x0050B174
		public void method_0(Vector3 wind, float magnitudeNormalized, float freqMult)
		{
			Shader.SetGlobalVector(WiresController.WireWind, wind);
			Shader.SetGlobalFloat(WiresController.WireWindFreq, Mathf.Lerp(this.WindFreq, this.MaxWinFreq, magnitudeNormalized) * freqMult);
			Shader.SetGlobalFloat(WiresController.WireWindScale, this.WindScale);
			Shader.SetGlobalFloat(WiresController.WireDetailWindScale, this.DetailWindScale);
			Shader.SetGlobalFloat(WiresController.WireDetailWindFreq, this.DetailWindFreq * freqMult);
			Shader.SetGlobalFloat(WiresController.WireDetailWindAmp, this.DetailWindAmp);
			Shader.SetGlobalVector(WiresController.FuncOffsetAndScale, this.WindFuncOffsetAndScale);
		}

		// Token: 0x04008D45 RID: 36165
		public float StrengthMultiplyer = 120f;

		// Token: 0x04008D46 RID: 36166
		public float MaxValue = 0.4f;

		// Token: 0x04008D47 RID: 36167
		public float FreqDelta = 1f;

		// Token: 0x04008D48 RID: 36168
		public float WindScale = 0.08f;

		// Token: 0x04008D49 RID: 36169
		public float WindFreq = 0.8f;

		// Token: 0x04008D4A RID: 36170
		public float MaxWinFreq = 1f;

		// Token: 0x04008D4B RID: 36171
		public float DetailWindAmp = 0.05f;

		// Token: 0x04008D4C RID: 36172
		public float DetailWindScale = 0.3f;

		// Token: 0x04008D4D RID: 36173
		public float DetailWindFreq = 2f;

		// Token: 0x04008D4E RID: 36174
		public float WiresMaxWindOffsetMultiplier = 2.1f;

		// Token: 0x04008D4F RID: 36175
		public float WiresMaxWindAmplitudeMultiplier = 0.3f;

		// Token: 0x04008D50 RID: 36176
		[NonSerialized]
		public Vector2 WindFuncOffsetAndScale = new Vector2(0f, 1f);

		// Token: 0x04008D51 RID: 36177
		[NonSerialized]
		public static int WireWind = Shader.PropertyToID("_WireWind");

		// Token: 0x04008D52 RID: 36178
		[NonSerialized]
		public static int WireWindFreq = Shader.PropertyToID("_WireWindFreq");

		// Token: 0x04008D53 RID: 36179
		[NonSerialized]
		public static int WireWindScale = Shader.PropertyToID("_WireWindScale");

		// Token: 0x04008D54 RID: 36180
		[NonSerialized]
		public static int WireDetailWindScale = Shader.PropertyToID("_WireDetailWindScale");

		// Token: 0x04008D55 RID: 36181
		[NonSerialized]
		public static int WireDetailWindFreq = Shader.PropertyToID("_WireDetailWindFreq");

		// Token: 0x04008D56 RID: 36182
		[NonSerialized]
		public static int WireDetailWindAmp = Shader.PropertyToID("_WireDetailWindAmp");

		// Token: 0x04008D57 RID: 36183
		[NonSerialized]
		public static int FuncOffsetAndScale = Shader.PropertyToID("_WindFuncOffsetAndScale");
	}
}
