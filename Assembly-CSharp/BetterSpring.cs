using System;
using UnityEngine;

// Token: 0x0200075E RID: 1886
[Serializable]
public class BetterSpring
{
	// Token: 0x06003EBE RID: 16062 RVA: 0x00366DB4 File Offset: 0x00364FB4
	[ContextMenu("Runtime update")]
	public void Cache()
	{
		this.OmegaZeta = this._angularFrequency * this._dampingRatio;
		this.Alpha = this._angularFrequency * Mathf.Sqrt(1f - this._dampingRatio * this._dampingRatio);
		this.Za = -this._angularFrequency * this._dampingRatio;
		this.Zb = this._angularFrequency * Mathf.Sqrt(this._dampingRatio * this._dampingRatio - 1f);
		this.Z1 = this.Za - this.Zb;
		this.Z2 = this.Za + this.Zb;
	}

	// Token: 0x06003EBF RID: 16063 RVA: 0x00366E58 File Offset: 0x00365058
	public void Process(float deltaTime)
	{
		Vector3 vector = this.PPos - this.EquilibriumPos;
		Vector3 pvel = this.PVel;
		if (this._dampingRatio > 1.0001f)
		{
			float num = Mathf.Exp(this.Z1 * deltaTime);
			float num2 = Mathf.Exp(this.Z2 * deltaTime);
			Vector3 vector2 = (pvel - vector * this.Z2) / (-2f * this.Zb);
			Vector3 a = vector - vector2;
			this.PPos = this.EquilibriumPos + vector2 * num + a * num2;
			this.PVel = vector2 * (this.Z1 * num) + a * (this.Z2 * num2);
			return;
		}
		if (this._dampingRatio > 0.9999f)
		{
			float d = Mathf.Exp(-this._angularFrequency * deltaTime);
			Vector3 a2 = pvel + this._angularFrequency * vector;
			Vector3 b = vector;
			Vector3 vector3 = (a2 * deltaTime + b) * d;
			this.PPos = this.EquilibriumPos + vector3;
			this.PVel = a2 * d - vector3 * this._angularFrequency;
			return;
		}
		float num3 = Mathf.Exp(-this.OmegaZeta * deltaTime);
		float d2 = Mathf.Cos(this.Alpha * deltaTime);
		float d3 = Mathf.Sin(this.Alpha * deltaTime);
		Vector3 a3 = vector;
		Vector3 a4 = (pvel + this.OmegaZeta * vector) / this.Alpha;
		this.PPos = this.EquilibriumPos + num3 * (a3 * d2 + a4 * d3);
		this.PVel = -num3 * ((a3 * this.OmegaZeta - a4 * this.Alpha) * d2 + (a3 * this.Alpha + a4 * this.OmegaZeta) * d3);
	}

	// Token: 0x06003EC0 RID: 16064 RVA: 0x001A14AF File Offset: 0x0019F6AF
	public void ApplyVelocity(Vector3 val)
	{
		this.PVel += val;
	}

	// Token: 0x06003EC1 RID: 16065 RVA: 0x00367088 File Offset: 0x00365288
	public void ApplyVelocity(int comp, float val)
	{
		ref Vector3 ptr = ref this.PVel;
		ptr[comp] += val;
	}

	// Token: 0x06003EC2 RID: 16066 RVA: 0x001A14C3 File Offset: 0x0019F6C3
	public void ApplyPosition(Vector3 position)
	{
		this.PPos = position;
	}

	// Token: 0x170009CF RID: 2511
	// (get) Token: 0x06003EC3 RID: 16067 RVA: 0x001A14CC File Offset: 0x0019F6CC
	public Vector3 Value
	{
		get
		{
			return this.PPos;
		}
	}

	// Token: 0x170009D0 RID: 2512
	// (get) Token: 0x06003EC4 RID: 16068 RVA: 0x001A14D4 File Offset: 0x0019F6D4
	// (set) Token: 0x06003EC5 RID: 16069 RVA: 0x001A14DC File Offset: 0x0019F6DC
	public Vector3 EquilibriumPos
	{
		get
		{
			return this._equilibriumPos;
		}
		set
		{
			this._equilibriumPos = value;
		}
	}

	// Token: 0x040032E8 RID: 13032
	[NonSerialized]
	public Vector3 PPos;

	// Token: 0x040032E9 RID: 13033
	[NonSerialized]
	public Vector3 PVel;

	// Token: 0x040032EA RID: 13034
	[SerializeField]
	public Vector3 _equilibriumPos = Vector3.zero;

	// Token: 0x040032EB RID: 13035
	[SerializeField]
	public float _angularFrequency;

	// Token: 0x040032EC RID: 13036
	[SerializeField]
	public float _dampingRatio = 0.5f;

	// Token: 0x040032ED RID: 13037
	[NonSerialized]
	public const float Epsilon = 0.0001f;

	// Token: 0x040032EE RID: 13038
	[NonSerialized]
	public float Za;

	// Token: 0x040032EF RID: 13039
	[NonSerialized]
	public float Zb;

	// Token: 0x040032F0 RID: 13040
	[NonSerialized]
	public float Z1;

	// Token: 0x040032F1 RID: 13041
	[NonSerialized]
	public float Z2;

	// Token: 0x040032F2 RID: 13042
	[NonSerialized]
	public float OmegaZeta;

	// Token: 0x040032F3 RID: 13043
	[NonSerialized]
	public float Alpha;
}
