using System;
using System.Collections.Generic;

// Token: 0x02000595 RID: 1429
public class GClass690
{
	// Token: 0x06002E97 RID: 11927 RVA: 0x0032DBC8 File Offset: 0x0032BDC8
	public float LengthFromAngle(double widthHalf, double heightHalf, float angle)
	{
		if (angle < 0f)
		{
			angle += 360f;
		}
		else if (angle > 360f)
		{
			angle -= 360f;
		}
		GClass690.GStruct28 gstruct = this.method_0(widthHalf, heightHalf);
		int num = (int)Math.Floor((double)angle);
		float cashLength = (float)gstruct.GetCashLength(num);
		double angle2 = 0.01745329 * (double)angle;
		double startAngle = 0.01745329 * (double)num;
		double curveLength = gstruct.GetCurveLength(startAngle, angle2);
		return (float)((double)cashLength + curveLength);
	}

	// Token: 0x06002E98 RID: 11928 RVA: 0x0032DC40 File Offset: 0x0032BE40
	public float AngleFromLength(float widthHalf, float heightHalf, float length)
	{
		GClass690.GStruct28 gstruct = this.method_0((double)widthHalf, (double)heightHalf);
		if (length < 0f)
		{
			length += (float)gstruct.Length;
		}
		else if ((double)length > gstruct.Length)
		{
			length -= (float)gstruct.Length;
		}
		return gstruct.GetAngle(length);
	}

	// Token: 0x06002E99 RID: 11929 RVA: 0x001959D8 File Offset: 0x00193BD8
	public float GetLength(double widthHalf, double heightHalf)
	{
		return (float)this.method_0(widthHalf, heightHalf).Length;
	}

	// Token: 0x06002E9A RID: 11930 RVA: 0x0032DC90 File Offset: 0x0032BE90
	public GClass690.GStruct28 method_0(double widthHalf, double heightHalf)
	{
		GClass690.GStruct28 gstruct = default(GClass690.GStruct28);
		bool flag = false;
		for (int i = 0; i < this.List_0.Count; i++)
		{
			if ((int)this.List_0[i].Width == (int)widthHalf && (int)this.List_0[i].Height == (int)heightHalf)
			{
				gstruct = this.List_0[i];
				flag = true;
				IL_5F:
				if (!flag)
				{
					gstruct = new GClass690.GStruct28(widthHalf, heightHalf, 40);
					gstruct.CalculateLengthCash();
					this.List_0.Add(gstruct);
				}
				return gstruct;
			}
		}
		goto IL_5F;
	}

	// Token: 0x040024D0 RID: 9424
	[NonSerialized]
	public List<GClass690.GStruct28> List_0 = new List<GClass690.GStruct28>(20);

	// Token: 0x02002370 RID: 9072
	public struct GStruct28
	{
		// Token: 0x060110C3 RID: 69827 RVA: 0x0064EEC0 File Offset: 0x0064D0C0
		public GStruct28(double width, double height, int calcAccuracy)
		{
			this.Width = width;
			this.Height = height;
			this.PowTwoHeight = height * height;
			this.PowTwoWidth = width * width;
			this.PowTwoEccentricity = 1.0 - this.PowTwoHeight / this.PowTwoWidth;
			this.CachedLengths = new double[90];
			this.CalcAccuracy = calcAccuracy;
			this.Length = 0.0;
		}

		// Token: 0x060110C4 RID: 69828 RVA: 0x0064EF30 File Offset: 0x0064D130
		public void CalculateLengthCash()
		{
			for (int i = 0; i < 90; i++)
			{
				double angle = 0.01745329 * (double)(i + 1);
				double startAngle = 0.01745329 * (double)i;
				double curveLength = this.GetCurveLength(startAngle, angle);
				double num = (i > 0) ? this.CachedLengths[i - 1] : 0.0;
				this.CachedLengths[i] = num + curveLength;
			}
			this.Length = this.CachedLengths[89] * 4.0;
		}

		// Token: 0x060110C5 RID: 69829 RVA: 0x0064EFB0 File Offset: 0x0064D1B0
		public double GetCurveLength(double startAngle, double angle)
		{
			if (Math.Abs(startAngle - angle) < 1E-10)
			{
				return 0.0;
			}
			double num = Math.Cos(angle);
			double num2 = Math.Cos(startAngle);
			double num3 = this.Height / Math.Sqrt(1.0 - this.PowTwoEccentricity * (num * num));
			double num4 = this.Height / Math.Sqrt(1.0 - this.PowTwoEccentricity * (num2 * num2));
			double num5 = num3 * num;
			double num6 = num4 * num2;
			double num7 = Math.Abs(num5 - num6) / (double)this.CalcAccuracy;
			double num8 = num6;
			double num9 = Math.Sqrt(this.PowTwoHeight * (1.0 - num8 * num8 / this.PowTwoWidth));
			double num10 = 0.0;
			if (double.IsNaN(num9))
			{
				num9 = 0.0;
			}
			for (int i = 0; i < this.CalcAccuracy; i++)
			{
				int num11 = (angle > 3.141592653589793) ? -1 : 1;
				double num12 = num8 - num7 * (double)num11;
				double num13 = Math.Sqrt(this.PowTwoHeight * (1.0 - num12 * num12 / this.PowTwoWidth));
				double num14 = num8 - num12;
				double num15 = num9 - num13;
				num10 += Math.Sqrt(num14 * num14 + num15 * num15);
				num8 = num12;
				num9 = num13;
			}
			return num10;
		}

		// Token: 0x060110C6 RID: 69830 RVA: 0x0064F110 File Offset: 0x0064D310
		public float GetAngle(float length)
		{
			if (Math.Abs(length) < 0.001f)
			{
				return 0f;
			}
			if (length < 0f)
			{
				throw new Exception("Length must be positive or zero");
			}
			float num = length / (float)this.CachedLengths[89];
			if (num < 1f)
			{
				return this.method_0(length);
			}
			if (num > 1f && num < 2f)
			{
				return 90f + (90f - this.method_0(2f * (float)this.CachedLengths[89] - length));
			}
			if (num > 2f && num < 3f)
			{
				return 180f + this.method_0(length - 2f * (float)this.CachedLengths[89]);
			}
			if (num > 3f && num < 4f)
			{
				return 270f + (90f - this.method_0(4f * (float)this.CachedLengths[89] - length));
			}
			return num * 90f;
		}

		// Token: 0x060110C7 RID: 69831 RVA: 0x0064F200 File Offset: 0x0064D400
		public double GetCashLength(int angle)
		{
			if (angle == 0)
			{
				return 0.0;
			}
			if (angle < 0)
			{
				throw new Exception("Angle must be positive or zero");
			}
			float num = (float)angle / 90f;
			if (num < 1f)
			{
				return this.CachedLengths[angle - 1];
			}
			if (num > 1f && num < 2f)
			{
				return this.CachedLengths[89] + (this.CachedLengths[89] - this.CachedLengths[179 - angle]);
			}
			if (num > 2f && num < 3f)
			{
				return this.CachedLengths[89] * 2.0 + this.CachedLengths[angle - 180];
			}
			if (num > 3f && num < 4f)
			{
				return this.CachedLengths[89] * 3.0 + (this.CachedLengths[89] - this.CachedLengths[359 - angle]);
			}
			return (double)num * this.CachedLengths[89];
		}

		// Token: 0x060110C8 RID: 69832 RVA: 0x0064F2F4 File Offset: 0x0064D4F4
		public float method_0(float length)
		{
			int num = 0;
			for (int i = 0; i < this.CachedLengths.Length; i++)
			{
				if (length - (float)this.CachedLengths[i] < 0f)
				{
					num = i;
					IL_31:
					int num2 = num - 1;
					double num3 = (num2 < 0) ? 0.0 : this.CachedLengths[num2];
					double num4 = this.CachedLengths[num] - num3;
					double num5 = ((double)length - num3) / num4;
					return (float)((double)num + num5);
				}
			}
			goto IL_31;
		}

		// Token: 0x0400D45A RID: 54362
		public double Width;

		// Token: 0x0400D45B RID: 54363
		public double Height;

		// Token: 0x0400D45C RID: 54364
		public double PowTwoWidth;

		// Token: 0x0400D45D RID: 54365
		public double PowTwoHeight;

		// Token: 0x0400D45E RID: 54366
		public double PowTwoEccentricity;

		// Token: 0x0400D45F RID: 54367
		public int CalcAccuracy;

		// Token: 0x0400D460 RID: 54368
		public double Length;

		// Token: 0x0400D461 RID: 54369
		public double[] CachedLengths;
	}
}
