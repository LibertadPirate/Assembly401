using System;
using UnityEngine;

// Token: 0x02000EEC RID: 3820
public struct GStruct159
{
	// Token: 0x1700109E RID: 4254
	public double this[int index]
	{
		get
		{
			double result;
			switch (index)
			{
			case 0:
				result = this.x;
				break;
			case 1:
				result = this.y;
				break;
			case 2:
				result = this.z;
				break;
			default:
				throw new IndexOutOfRangeException("Invalid DoubleVector3 index!");
			}
			return result;
		}
		set
		{
			switch (index)
			{
			case 0:
				this.x = value;
				return;
			case 1:
				this.y = value;
				return;
			case 2:
				this.z = value;
				return;
			default:
				throw new IndexOutOfRangeException("Invalid DoubleVector3 index!");
			}
		}
	}

	// Token: 0x06007611 RID: 30225 RVA: 0x001C733B File Offset: 0x001C553B
	public Vector2 ToVector2()
	{
		return new Vector2((float)this.x, (float)this.y);
	}

	// Token: 0x06007612 RID: 30226 RVA: 0x001C7350 File Offset: 0x001C5550
	public Vector3 ToVector3()
	{
		return new Vector3((float)this.x, (float)this.y, (float)this.z);
	}

	// Token: 0x06007613 RID: 30227 RVA: 0x001C736C File Offset: 0x001C556C
	public GClass1665 ToDoubleVector4()
	{
		return new GClass1665(this.x, this.y, this.z, 0.0);
	}

	// Token: 0x06007614 RID: 30228 RVA: 0x001C738E File Offset: 0x001C558E
	public GStruct158 ToDoubleVector2()
	{
		return new GStruct158(this.x, this.y);
	}

	// Token: 0x1700109F RID: 4255
	// (get) Token: 0x06007615 RID: 30229 RVA: 0x001C73A1 File Offset: 0x001C55A1
	public GStruct159 normalized
	{
		get
		{
			return GStruct159.Normalize(this);
		}
	}

	// Token: 0x170010A0 RID: 4256
	// (get) Token: 0x06007616 RID: 30230 RVA: 0x001C73AE File Offset: 0x001C55AE
	public double magnitude
	{
		get
		{
			return Math.Sqrt(this.x * this.x + this.y * this.y + this.z * this.z);
		}
	}

	// Token: 0x170010A1 RID: 4257
	// (get) Token: 0x06007617 RID: 30231 RVA: 0x001C73DE File Offset: 0x001C55DE
	public double sqrMagnitude
	{
		get
		{
			return this.x * this.x + this.y * this.y + this.z * this.z;
		}
	}

	// Token: 0x170010A2 RID: 4258
	// (get) Token: 0x06007618 RID: 30232 RVA: 0x001C7409 File Offset: 0x001C5609
	public static GStruct159 zero
	{
		get
		{
			return new GStruct159(0.0, 0.0, 0.0);
		}
	}

	// Token: 0x170010A3 RID: 4259
	// (get) Token: 0x06007619 RID: 30233 RVA: 0x001C742B File Offset: 0x001C562B
	public static GStruct159 one
	{
		get
		{
			return new GStruct159(1.0, 1.0, 1.0);
		}
	}

	// Token: 0x170010A4 RID: 4260
	// (get) Token: 0x0600761A RID: 30234 RVA: 0x001C744D File Offset: 0x001C564D
	public static GStruct159 forward
	{
		get
		{
			return new GStruct159(0.0, 0.0, 1.0);
		}
	}

	// Token: 0x170010A5 RID: 4261
	// (get) Token: 0x0600761B RID: 30235 RVA: 0x001C746F File Offset: 0x001C566F
	public static GStruct159 back
	{
		get
		{
			return new GStruct159(0.0, 0.0, -1.0);
		}
	}

	// Token: 0x170010A6 RID: 4262
	// (get) Token: 0x0600761C RID: 30236 RVA: 0x001C7491 File Offset: 0x001C5691
	public static GStruct159 up
	{
		get
		{
			return new GStruct159(0.0, 1.0, 0.0);
		}
	}

	// Token: 0x170010A7 RID: 4263
	// (get) Token: 0x0600761D RID: 30237 RVA: 0x001C74B3 File Offset: 0x001C56B3
	public static GStruct159 down
	{
		get
		{
			return new GStruct159(0.0, -1.0, 0.0);
		}
	}

	// Token: 0x170010A8 RID: 4264
	// (get) Token: 0x0600761E RID: 30238 RVA: 0x001C74D5 File Offset: 0x001C56D5
	public static GStruct159 left
	{
		get
		{
			return new GStruct159(-1.0, 0.0, 0.0);
		}
	}

	// Token: 0x170010A9 RID: 4265
	// (get) Token: 0x0600761F RID: 30239 RVA: 0x001C74F7 File Offset: 0x001C56F7
	public static GStruct159 right
	{
		get
		{
			return new GStruct159(1.0, 0.0, 0.0);
		}
	}

	// Token: 0x170010AA RID: 4266
	// (get) Token: 0x06007620 RID: 30240 RVA: 0x001C7519 File Offset: 0x001C5719
	[Obsolete("Use DoubleVector3.forward instead.")]
	public static GStruct159 fwd
	{
		get
		{
			return new GStruct159(0.0, 0.0, 1.0);
		}
	}

	// Token: 0x06007621 RID: 30241 RVA: 0x001C753B File Offset: 0x001C573B
	public GStruct159(double x, double y, double z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	// Token: 0x06007622 RID: 30242 RVA: 0x001C7552 File Offset: 0x001C5752
	public GStruct159(double x, double y)
	{
		this.x = x;
		this.y = y;
		this.z = 0.0;
	}

	// Token: 0x06007623 RID: 30243 RVA: 0x00457E64 File Offset: 0x00456064
	public static GStruct159 Lerp(GStruct159 a, GStruct159 b, double t)
	{
		t = Math.Max(0.0, Math.Min(1.0, t));
		return new GStruct159(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
	}

	// Token: 0x06007624 RID: 30244 RVA: 0x00457EDC File Offset: 0x004560DC
	public static GStruct159 LerpUnclamped(GStruct159 a, GStruct159 b, double t)
	{
		return new GStruct159(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
	}

	// Token: 0x06007625 RID: 30245 RVA: 0x00457F30 File Offset: 0x00456130
	public static GStruct159 MoveTowards(GStruct159 current, GStruct159 target, double maxDistanceDelta)
	{
		GStruct159 a = target - current;
		double magnitude = a.magnitude;
		if (magnitude > maxDistanceDelta)
		{
			if (magnitude != 0.0)
			{
				return current + a / magnitude * maxDistanceDelta;
			}
		}
		return target;
	}

	// Token: 0x06007626 RID: 30246 RVA: 0x001C7571 File Offset: 0x001C5771
	public void Set(double new_x, double new_y, double new_z)
	{
		this.x = new_x;
		this.y = new_y;
		this.z = new_z;
	}

	// Token: 0x06007627 RID: 30247 RVA: 0x001C7588 File Offset: 0x001C5788
	public static GStruct159 Scale(GStruct159 a, GStruct159 b)
	{
		return new GStruct159(a.x * b.x, a.y * b.y, a.z * b.z);
	}

	// Token: 0x06007628 RID: 30248 RVA: 0x001C75B6 File Offset: 0x001C57B6
	public void Scale(GStruct159 scale)
	{
		this.x *= scale.x;
		this.y *= scale.y;
		this.z *= scale.z;
	}

	// Token: 0x06007629 RID: 30249 RVA: 0x00457F78 File Offset: 0x00456178
	public static GStruct159 Cross(GStruct159 lhs, GStruct159 rhs)
	{
		return new GStruct159(lhs.y * rhs.z - lhs.z * rhs.y, lhs.z * rhs.x - lhs.x * rhs.z, lhs.x * rhs.y - lhs.y * rhs.x);
	}

	// Token: 0x0600762A RID: 30250 RVA: 0x001C75F1 File Offset: 0x001C57F1
	public override int GetHashCode()
	{
		return this.x.GetHashCode() ^ this.y.GetHashCode() << 2 ^ this.z.GetHashCode() >> 2;
	}

	// Token: 0x0600762B RID: 30251 RVA: 0x00457FDC File Offset: 0x004561DC
	public override bool Equals(object other)
	{
		bool result;
		if (!(other is GStruct159))
		{
			result = false;
		}
		else
		{
			GStruct159 gstruct = (GStruct159)other;
			result = (this.x.Equals(gstruct.x) && this.y.Equals(gstruct.y) && this.z.Equals(gstruct.z));
		}
		return result;
	}

	// Token: 0x0600762C RID: 30252 RVA: 0x001C761A File Offset: 0x001C581A
	public static GStruct159 Reflect(GStruct159 inDirection, GStruct159 inNormal)
	{
		return -2.0 * GStruct159.Dot(inNormal, inDirection) * inNormal + inDirection;
	}

	// Token: 0x0600762D RID: 30253 RVA: 0x00458038 File Offset: 0x00456238
	public static GStruct159 Normalize(GStruct159 value)
	{
		double num = GStruct159.Magnitude(value);
		GStruct159 result;
		if (num > 9.999999747378752E-06)
		{
			result = value / num;
		}
		else
		{
			result = GStruct159.zero;
		}
		return result;
	}

	// Token: 0x0600762E RID: 30254 RVA: 0x0045806C File Offset: 0x0045626C
	public void Normalize()
	{
		double num = GStruct159.Magnitude(this);
		if (num > 9.999999747378752E-06)
		{
			this /= num;
			return;
		}
		this = GStruct159.zero;
	}

	// Token: 0x0600762F RID: 30255 RVA: 0x001C7639 File Offset: 0x001C5839
	public static double Dot(GStruct159 lhs, GStruct159 rhs)
	{
		return lhs.x * rhs.x + lhs.y * rhs.y + lhs.z * rhs.z;
	}

	// Token: 0x06007630 RID: 30256 RVA: 0x004580B0 File Offset: 0x004562B0
	public static double Distance(GStruct159 a, GStruct159 b)
	{
		GStruct159 gstruct = new GStruct159(a.x - b.x, a.y - b.y, a.z - b.z);
		return Math.Sqrt(gstruct.x * gstruct.x + gstruct.y * gstruct.y + gstruct.z * gstruct.z);
	}

	// Token: 0x06007631 RID: 30257 RVA: 0x0045811C File Offset: 0x0045631C
	public static GStruct159 ClampMagnitude(GStruct159 vector, double maxLength)
	{
		GStruct159 result;
		if (vector.sqrMagnitude > maxLength * maxLength)
		{
			result = vector.normalized * maxLength;
		}
		else
		{
			result = vector;
		}
		return result;
	}

	// Token: 0x06007632 RID: 30258 RVA: 0x001C7664 File Offset: 0x001C5864
	public static double Magnitude(GStruct159 a)
	{
		return Math.Sqrt(a.x * a.x + a.y * a.y + a.z * a.z);
	}

	// Token: 0x06007633 RID: 30259 RVA: 0x001C7694 File Offset: 0x001C5894
	public static double SqrMagnitude(GStruct159 a)
	{
		return a.x * a.x + a.y * a.y + a.z * a.z;
	}

	// Token: 0x06007634 RID: 30260 RVA: 0x001C76BF File Offset: 0x001C58BF
	public static GStruct159 Min(GStruct159 lhs, GStruct159 rhs)
	{
		return new GStruct159(Math.Min(lhs.x, rhs.x), Math.Min(lhs.y, rhs.y), Math.Min(lhs.z, rhs.z));
	}

	// Token: 0x06007635 RID: 30261 RVA: 0x001C76F9 File Offset: 0x001C58F9
	public static GStruct159 Max(GStruct159 lhs, GStruct159 rhs)
	{
		return new GStruct159(Math.Max(lhs.x, rhs.x), Math.Max(lhs.y, rhs.y), Math.Max(lhs.z, rhs.z));
	}

	// Token: 0x06007636 RID: 30262 RVA: 0x001C7733 File Offset: 0x001C5933
	public static GStruct159 operator +(GStruct159 a, GStruct159 b)
	{
		return new GStruct159(a.x + b.x, a.y + b.y, a.z + b.z);
	}

	// Token: 0x06007637 RID: 30263 RVA: 0x001C7761 File Offset: 0x001C5961
	public static GStruct159 operator -(GStruct159 a, GStruct159 b)
	{
		return new GStruct159(a.x - b.x, a.y - b.y, a.z - b.z);
	}

	// Token: 0x06007638 RID: 30264 RVA: 0x001C778F File Offset: 0x001C598F
	public static GStruct159 operator -(GStruct159 a)
	{
		return new GStruct159(-a.x, -a.y, -a.z);
	}

	// Token: 0x06007639 RID: 30265 RVA: 0x001C77AB File Offset: 0x001C59AB
	public static GStruct159 operator *(GStruct159 a, double d)
	{
		return new GStruct159(a.x * d, a.y * d, a.z * d);
	}

	// Token: 0x0600763A RID: 30266 RVA: 0x001C77CA File Offset: 0x001C59CA
	public static GStruct159 operator *(double d, GStruct159 a)
	{
		return new GStruct159(a.x * d, a.y * d, a.z * d);
	}

	// Token: 0x0600763B RID: 30267 RVA: 0x001C77E9 File Offset: 0x001C59E9
	public static GStruct159 operator /(GStruct159 a, double d)
	{
		return new GStruct159(a.x / d, a.y / d, a.z / d);
	}

	// Token: 0x0600763C RID: 30268 RVA: 0x001C7808 File Offset: 0x001C5A08
	public static bool operator ==(GStruct159 lhs, GStruct159 rhs)
	{
		return GStruct159.SqrMagnitude(lhs - rhs) < 9.999999439624929E-11;
	}

	// Token: 0x0600763D RID: 30269 RVA: 0x001C7821 File Offset: 0x001C5A21
	public static bool operator !=(GStruct159 lhs, GStruct159 rhs)
	{
		return !(lhs == rhs);
	}

	// Token: 0x0600763E RID: 30270 RVA: 0x001C782D File Offset: 0x001C5A2D
	public override string ToString()
	{
		return string.Format("({0}, {1}, {2})", new object[]
		{
			this.x,
			this.y,
			this.z
		});
	}

	// Token: 0x0600763F RID: 30271 RVA: 0x001C7869 File Offset: 0x001C5A69
	public string ToString(string format)
	{
		return string.Format("({0}, {1}, {2})", new object[]
		{
			this.x.ToString(format),
			this.y.ToString(format),
			this.z.ToString(format)
		});
	}

	// Token: 0x0400650F RID: 25871
	public double x;

	// Token: 0x04006510 RID: 25872
	public double y;

	// Token: 0x04006511 RID: 25873
	public double z;
}
