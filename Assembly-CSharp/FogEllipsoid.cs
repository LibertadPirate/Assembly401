using System;
using UnityEngine;

// Token: 0x0200085F RID: 2143
[ExecuteInEditMode]
public class FogEllipsoid : MonoBehaviour
{
	// Token: 0x0600453B RID: 17723 RVA: 0x001A5B20 File Offset: 0x001A3D20
	public void method_0()
	{
		if (!this.bool_0)
		{
			this.bool_0 = LightManager<FogEllipsoid>.Add(this);
		}
	}

	// Token: 0x0600453C RID: 17724 RVA: 0x001A5B36 File Offset: 0x001A3D36
	public void OnEnable()
	{
		this.method_0();
	}

	// Token: 0x0600453D RID: 17725 RVA: 0x001A5B3E File Offset: 0x001A3D3E
	public void Update()
	{
		this.method_0();
	}

	// Token: 0x0600453E RID: 17726 RVA: 0x001A5B46 File Offset: 0x001A3D46
	public void OnDisable()
	{
		LightManager<FogEllipsoid>.Remove(this);
		this.bool_0 = false;
	}

	// Token: 0x0600453F RID: 17727 RVA: 0x00381F28 File Offset: 0x00380128
	public void OnDrawGizmosSelected()
	{
		Matrix4x4 identity = Matrix4x4.identity;
		Transform transform = base.transform;
		identity.SetTRS(transform.position, transform.rotation, new Vector3(1f, this.m_Stretch, 1f));
		Gizmos.matrix = identity;
		Gizmos.DrawWireSphere(Vector3.zero, this.m_Radius);
	}

	// Token: 0x04003925 RID: 14629
	public FogEllipsoid.Blend m_Blend;

	// Token: 0x04003926 RID: 14630
	public float m_Density = 1f;

	// Token: 0x04003927 RID: 14631
	[GAttribute13(0f)]
	public float m_Radius = 1f;

	// Token: 0x04003928 RID: 14632
	[GAttribute13(0f)]
	public float m_Stretch = 2f;

	// Token: 0x04003929 RID: 14633
	[Range(0f, 1f)]
	public float m_Feather = 0.7f;

	// Token: 0x0400392A RID: 14634
	[Range(0f, 1f)]
	public float m_NoiseAmount;

	// Token: 0x0400392B RID: 14635
	public float m_NoiseSpeed = 1f;

	// Token: 0x0400392C RID: 14636
	[GAttribute13(0f)]
	public float m_NoiseScale = 1f;

	// Token: 0x0400392D RID: 14637
	private bool bool_0;

	// Token: 0x02002535 RID: 9525
	public enum Blend
	{
		// Token: 0x0400DB79 RID: 56185
		Additive,
		// Token: 0x0400DB7A RID: 56186
		Multiplicative
	}
}
