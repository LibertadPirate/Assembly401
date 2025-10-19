using System;
using UnityEngine;

// Token: 0x020008C5 RID: 2245
public class MuzzleSparks : MonoBehaviour
{
	// Token: 0x060048D6 RID: 18646 RVA: 0x0039C3C8 File Offset: 0x0039A5C8
	public void OnValidate()
	{
		this.LifetimeCurve.RecalcVals();
		this.SpeedCurve.RecalcVals();
		this.GravityCurve.RecalcVals();
		this.DragCurve.RecalcVals(new Func<float, float>(MuzzleSparks.smethod_0));
		this.EmissionCurve.RecalcVals();
		this.SizeCurve.RecalcVals();
		this.TurbulenceAmplitudeCurve.RecalcVals();
		this.TurbulenceFrequencyCurve.RecalcVals();
	}

	// Token: 0x060048D7 RID: 18647 RVA: 0x001A8446 File Offset: 0x001A6646
	public void Awake()
	{
		this.transform_0 = base.transform;
	}

	// Token: 0x060048D8 RID: 18648 RVA: 0x001A8454 File Offset: 0x001A6654
	public void method_0()
	{
		this.Awake();
	}

	// Token: 0x060048D9 RID: 18649 RVA: 0x0039C43C File Offset: 0x0039A63C
	public void Emit(GInterface54 emitter)
	{
		Vector3 a = -this.transform_0.up;
		Vector3 vector = this.transform_0.position + a * this.StartPos;
		int num = (this.CountRange < 1) ? this.CountMin : GClass2608.Int(this.CountMin, this.CountRange);
		float time = Time.time + this.EmissionTimeShift;
		for (int i = 0; i < num; i++)
		{
			Vector3 vector2 = vector;
			if (this.EmitterRadius >= 1E-45f)
			{
				vector2 += GClass2608.VectorNormalized() * this.EmitterRadius;
			}
			Vector3 normalized = (a + GClass2608.VectorNormalized() * this.ConusSize).normalized;
			int num2 = UnityEngine.Random.Range(0, 128);
			float lifeTime = this.LifetimeCurve.Values[num2];
			float d = this.SpeedCurve.Values[num2];
			float gravity = this.GravityCurve.Values[num2];
			float drag = this.DragCurve.Values[num2];
			byte emission = this.EmissionCurve.Values[num2];
			byte size = this.SizeCurve.Values[num2];
			byte turbulence = this.TurbulenceAmplitudeCurve.Values[num2];
			byte frequency = this.TurbulenceFrequencyCurve.Values[num2];
			emitter.Emit(vector2, normalized * d, time, gravity, drag, lifeTime, emission, size, turbulence, frequency);
		}
	}

	// Token: 0x060048DA RID: 18650 RVA: 0x001A845C File Offset: 0x001A665C
	public static float smethod_0(float val)
	{
		val = 1f - val;
		val *= val;
		val *= val;
		return Math.Max(Math.Min(val, 0.999f), 0f);
	}

	// Token: 0x04003E6E RID: 15982
	public float StartPos;

	// Token: 0x04003E6F RID: 15983
	public float EmitterRadius;

	// Token: 0x04003E70 RID: 15984
	public float ConusSize = 1f;

	// Token: 0x04003E71 RID: 15985
	public int CountMin = 1;

	// Token: 0x04003E72 RID: 15986
	public int CountRange = 3;

	// Token: 0x04003E73 RID: 15987
	[GAttribute7("Curve 240;Value 60", true)]
	public MuzzleSparks.CurveValue LifetimeCurve;

	// Token: 0x04003E74 RID: 15988
	[GAttribute7("Curve 240;Value 60", true)]
	public MuzzleSparks.CurveValue SpeedCurve;

	// Token: 0x04003E75 RID: 15989
	[GAttribute7("Curve 240;Value 60", true)]
	public MuzzleSparks.CurveValue GravityCurve;

	// Token: 0x04003E76 RID: 15990
	[GAttribute7("Curve 240;Value 60", true)]
	public MuzzleSparks.CurveValue DragCurve;

	// Token: 0x04003E77 RID: 15991
	[GAttribute7("Curve 240;Value 120 S 0 255", true)]
	public MuzzleSparks.ByteCurveValue EmissionCurve;

	// Token: 0x04003E78 RID: 15992
	[GAttribute7("Curve 240;Value 120 S 0 255", true)]
	public MuzzleSparks.ByteCurveValue SizeCurve;

	// Token: 0x04003E79 RID: 15993
	[GAttribute7("Curve 240;Value 120 S 0 255", true)]
	public MuzzleSparks.ByteCurveValue TurbulenceAmplitudeCurve;

	// Token: 0x04003E7A RID: 15994
	[GAttribute7("Curve 240;Value 120 S 0 255", true)]
	public MuzzleSparks.ByteCurveValue TurbulenceFrequencyCurve;

	// Token: 0x04003E7B RID: 15995
	public float EmissionTimeShift;

	// Token: 0x04003E7C RID: 15996
	private Transform transform_0;

	// Token: 0x04003E7D RID: 15997
	private const int int_0 = 128;

	// Token: 0x04003E7E RID: 15998
	private const float float_0 = 0.0078125f;

	// Token: 0x02002579 RID: 9593
	[Serializable]
	public class CurveValue
	{
		// Token: 0x060116D4 RID: 71380 RVA: 0x00660D30 File Offset: 0x0065EF30
		public void RecalcVals()
		{
			for (int i = 0; i < 128; i++)
			{
				this.Values[i] = this.Curve.Evaluate((float)i * 0.0078125f) * this.Value;
			}
		}

		// Token: 0x060116D5 RID: 71381 RVA: 0x00660D70 File Offset: 0x0065EF70
		public void RecalcVals(Func<float, float> func)
		{
			for (int i = 0; i < 128; i++)
			{
				this.Values[i] = func(this.Curve.Evaluate((float)i * 0.0078125f) * this.Value);
			}
		}

		// Token: 0x0400DCE9 RID: 56553
		public AnimationCurve Curve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		// Token: 0x0400DCEA RID: 56554
		public float Value = 1f;

		// Token: 0x0400DCEB RID: 56555
		public float[] Values = new float[128];
	}

	// Token: 0x0200257A RID: 9594
	[Serializable]
	public class ByteCurveValue
	{
		// Token: 0x060116D7 RID: 71383 RVA: 0x00660E08 File Offset: 0x0065F008
		public void RecalcVals()
		{
			for (int i = 0; i < 128; i++)
			{
				this.Values[i] = (byte)(this.Curve.Evaluate((float)i * 0.0078125f) * (float)this.Value);
			}
		}

		// Token: 0x060116D8 RID: 71384 RVA: 0x00660E4C File Offset: 0x0065F04C
		public void RecalcVals(Func<float, float> func)
		{
			for (int i = 0; i < 128; i++)
			{
				this.Values[i] = (byte)func(this.Curve.Evaluate((float)i * 0.0078125f) * (float)this.Value);
			}
		}

		// Token: 0x0400DCEC RID: 56556
		public AnimationCurve Curve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		// Token: 0x0400DCED RID: 56557
		public byte Value = byte.MaxValue;

		// Token: 0x0400DCEE RID: 56558
		public byte[] Values = new byte[128];
	}
}
