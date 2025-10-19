using System;
using UnityEngine;

// Token: 0x020008D5 RID: 2261
public class SimpleSparksAdapter : Emitter
{
	// Token: 0x06004943 RID: 18755 RVA: 0x001A896C File Offset: 0x001A6B6C
	public void Awake()
	{
		if (this.SimpleSparksObject == null)
		{
			this.SimpleSparksObject = base.GetComponent<SimpleSparksRenderer>();
		}
	}

	// Token: 0x06004944 RID: 18756 RVA: 0x0039E590 File Offset: 0x0039C790
	public void OnValidate()
	{
		this.LifetimeCurve.RecalcVals();
		this.SpeedCurve.RecalcVals();
		this.GravityCurve.RecalcVals();
		this.DragCurve.RecalcVals(new Func<float, float>(SimpleSparksAdapter.smethod_0));
		this.EmissionCurve.RecalcVals();
		this.SizeCurve.RecalcVals();
		this.TurbulenceAmplitudeCurve.RecalcVals();
		this.TurbulenceFrequencyCurve.RecalcVals();
	}

	// Token: 0x06004945 RID: 18757 RVA: 0x001A8988 File Offset: 0x001A6B88
	public static float smethod_0(float val)
	{
		val = 1f - val;
		val *= val;
		val *= val;
		return Math.Max(Math.Min(val, 0.999f), 0f);
	}

	// Token: 0x06004946 RID: 18758 RVA: 0x0039E604 File Offset: 0x0039C804
	public override void Emit(Vector3 pos, Vector3 vel)
	{
		int num = UnityEngine.Random.Range(0, 128);
		float lifeTime = this.LifetimeCurve.Values[num];
		float d = this.SpeedCurve.Values[num];
		float gravity = this.GravityCurve.Values[num];
		float drag = this.DragCurve.Values[num];
		byte emission = this.EmissionCurve.Values[num];
		byte size = this.SizeCurve.Values[num];
		byte turbulence = this.TurbulenceAmplitudeCurve.Values[num];
		byte frequency = this.TurbulenceFrequencyCurve.Values[num];
		this.SimpleSparksObject.EmitSeg(pos, vel * d, Time.time + this.EmissionTimeShift, gravity, drag, lifeTime, emission, size, turbulence, frequency);
	}

	// Token: 0x04003EE8 RID: 16104
	public SimpleSparksRenderer SimpleSparksObject;

	// Token: 0x04003EE9 RID: 16105
	[GAttribute7("Curve 240;Value 60", true)]
	public SimpleSparksAdapter.CurveValue LifetimeCurve;

	// Token: 0x04003EEA RID: 16106
	[GAttribute7("Curve 240;Value 60", true)]
	public SimpleSparksAdapter.CurveValue SpeedCurve;

	// Token: 0x04003EEB RID: 16107
	[GAttribute7("Curve 240;Value 60", true)]
	public SimpleSparksAdapter.CurveValue GravityCurve;

	// Token: 0x04003EEC RID: 16108
	[GAttribute7("Curve 240;Value 60", true)]
	public SimpleSparksAdapter.CurveValue DragCurve;

	// Token: 0x04003EED RID: 16109
	[GAttribute7("Curve 240;Value 120 S 0 255", true)]
	public SimpleSparksAdapter.ByteCurveValue EmissionCurve;

	// Token: 0x04003EEE RID: 16110
	[GAttribute7("Curve 240;Value 120 S 0 255", true)]
	public SimpleSparksAdapter.ByteCurveValue SizeCurve;

	// Token: 0x04003EEF RID: 16111
	[GAttribute7("Curve 240;Value 120 S 0 255", true)]
	public SimpleSparksAdapter.ByteCurveValue TurbulenceAmplitudeCurve;

	// Token: 0x04003EF0 RID: 16112
	[GAttribute7("Curve 240;Value 120 S 0 255", true)]
	public SimpleSparksAdapter.ByteCurveValue TurbulenceFrequencyCurve;

	// Token: 0x04003EF1 RID: 16113
	public float EmissionTimeShift;

	// Token: 0x04003EF2 RID: 16114
	private const int int_0 = 128;

	// Token: 0x04003EF3 RID: 16115
	private const float float_0 = 0.0078125f;

	// Token: 0x02002583 RID: 9603
	[Serializable]
	public class CurveValue
	{
		// Token: 0x06011701 RID: 71425 RVA: 0x006617AC File Offset: 0x0065F9AC
		public void RecalcVals()
		{
			for (int i = 0; i < 128; i++)
			{
				this.Values[i] = this.Curve.Evaluate((float)i * 0.0078125f) * this.Value;
			}
		}

		// Token: 0x06011702 RID: 71426 RVA: 0x006617EC File Offset: 0x0065F9EC
		public void RecalcVals(Func<float, float> func)
		{
			for (int i = 0; i < 128; i++)
			{
				this.Values[i] = func(this.Curve.Evaluate((float)i * 0.0078125f) * this.Value);
			}
		}

		// Token: 0x0400DD0F RID: 56591
		public AnimationCurve Curve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		// Token: 0x0400DD10 RID: 56592
		public float Value = 1f;

		// Token: 0x0400DD11 RID: 56593
		public float[] Values = new float[128];
	}

	// Token: 0x02002584 RID: 9604
	[Serializable]
	public class ByteCurveValue
	{
		// Token: 0x06011704 RID: 71428 RVA: 0x00661884 File Offset: 0x0065FA84
		public void RecalcVals()
		{
			for (int i = 0; i < 128; i++)
			{
				this.Values[i] = (byte)(this.Curve.Evaluate((float)i * 0.0078125f) * (float)this.Value);
			}
		}

		// Token: 0x06011705 RID: 71429 RVA: 0x006618C8 File Offset: 0x0065FAC8
		public void RecalcVals(Func<float, float> func)
		{
			for (int i = 0; i < 128; i++)
			{
				this.Values[i] = (byte)func(this.Curve.Evaluate((float)i * 0.0078125f) * (float)this.Value);
			}
		}

		// Token: 0x0400DD12 RID: 56594
		public AnimationCurve Curve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		// Token: 0x0400DD13 RID: 56595
		public byte Value = byte.MaxValue;

		// Token: 0x0400DD14 RID: 56596
		public byte[] Values = new byte[128];
	}
}
