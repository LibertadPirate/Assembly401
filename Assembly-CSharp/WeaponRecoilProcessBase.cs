using System;
using UnityEngine;

// Token: 0x0200050F RID: 1295
[Serializable]
public class WeaponRecoilProcessBase
{
	// Token: 0x06002ACB RID: 10955 RVA: 0x001931E6 File Offset: 0x001913E6
	public WeaponRecoilProcessBase()
	{
	}

	// Token: 0x06002ACC RID: 10956 RVA: 0x00321A34 File Offset: 0x0031FC34
	public WeaponRecoilProcessBase(ComponentType ComponentType, float CurveTimeMultiply, float CurveValueMultiply, float CurveAimingValueMultiply, AnimationCurve TransformationCurve)
	{
		this.ComponentType = ComponentType;
		this.CurveTimeMultiply = CurveTimeMultiply;
		this.CurveValueMultiply = CurveValueMultiply;
		this.CurveAimingValueMultiply = CurveAimingValueMultiply;
		this.TransformationCurve = TransformationCurve;
	}

	// Token: 0x06002ACD RID: 10957 RVA: 0x00321A90 File Offset: 0x0031FC90
	public void CalculateRecoil(float deltaTime, bool isAiming)
	{
		float num = isAiming ? this.CurveAimingValueMultiply : this.CurveValueMultiply;
		this.Current = num * this.TransformationCurve.Evaluate(this.CurveTime) * this.method_0();
		this.CurveTime += deltaTime * this.CurveTimeMultiply;
	}

	// Token: 0x06002ACE RID: 10958 RVA: 0x0019320F File Offset: 0x0019140F
	public void OnShoot()
	{
		this.CurveTime = 0f;
		this.Current = Vector3.zero;
	}

	// Token: 0x06002ACF RID: 10959 RVA: 0x00193227 File Offset: 0x00191427
	public Vector3 GetRecoil()
	{
		return this.Current;
	}

	// Token: 0x06002AD0 RID: 10960 RVA: 0x00321AE8 File Offset: 0x0031FCE8
	public Vector3 method_0()
	{
		ComponentType componentType = this.ComponentType;
		if (componentType == ComponentType.X)
		{
			return Vector3.right;
		}
		if (componentType != ComponentType.Y)
		{
			return Vector3.forward;
		}
		return Vector3.up;
	}

	// Token: 0x0400220F RID: 8719
	public ComponentType ComponentType;

	// Token: 0x04002210 RID: 8720
	public float CurveTimeMultiply = 1f;

	// Token: 0x04002211 RID: 8721
	public float CurveValueMultiply = 1f;

	// Token: 0x04002212 RID: 8722
	public float CurveAimingValueMultiply = 1f;

	// Token: 0x04002213 RID: 8723
	public AnimationCurve TransformationCurve;

	// Token: 0x04002214 RID: 8724
	[NonSerialized]
	public Vector3 Current;

	// Token: 0x04002215 RID: 8725
	[NonSerialized]
	public float CurveTime;
}
