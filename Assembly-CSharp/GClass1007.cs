using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x02000976 RID: 2422
public class GClass1007
{
	// Token: 0x06004EDE RID: 20190 RVA: 0x003C0C70 File Offset: 0x003BEE70
	public GClass1007(ParticleSystem system)
	{
		this.ParticleSystem_0 = UnityEngine.Object.Instantiate<ParticleSystem>(system);
		this.Int_2 = this.ParticleSystem_0.main.maxParticles;
		this.GraphicsBuffer_0 = new GraphicsBuffer(GraphicsBuffer.Target.Structured, this.Int_2, Marshal.SizeOf<Vector3>());
		this.GraphicsBuffer_0.name = "_ControlPoints";
		this.ParticleSystemRenderer_0 = this.ParticleSystem_0.GetComponent<ParticleSystemRenderer>();
		this.ParticleSystemRenderer_0.bounds = new Bounds(Vector3.zero, Vector3.one * 999999f);
	}

	// Token: 0x06004EDF RID: 20191 RVA: 0x001AC7D5 File Offset: 0x001AA9D5
	public void Dispose()
	{
		this.GraphicsBuffer_0.Dispose();
		UnityEngine.Object.Destroy(this.ParticleSystem_0.gameObject);
	}

	// Token: 0x06004EE0 RID: 20192 RVA: 0x003C0D08 File Offset: 0x003BEF08
	public void Play(List<Vector3> points)
	{
		int num = Mathf.Min(points.Count, this.Int_2);
		Material sharedMaterial = this.ParticleSystemRenderer_0.sharedMaterial;
		this.GraphicsBuffer_0.SetData<Vector3>(points);
		sharedMaterial.SetBuffer(GClass1007.Int_0, this.GraphicsBuffer_0);
		sharedMaterial.SetInt(GClass1007.Int_1, num);
		this.ParticleSystem_0.Emit(num);
	}

	// Token: 0x0400461A RID: 17946
	[NonSerialized]
	public static int Int_0 = Shader.PropertyToID("_ControlPoints");

	// Token: 0x0400461B RID: 17947
	[NonSerialized]
	public static int Int_1 = Shader.PropertyToID("_ControlPointsCount");

	// Token: 0x0400461C RID: 17948
	[NonSerialized]
	public GraphicsBuffer GraphicsBuffer_0;

	// Token: 0x0400461D RID: 17949
	[NonSerialized]
	public ParticleSystem ParticleSystem_0;

	// Token: 0x0400461E RID: 17950
	[NonSerialized]
	public ParticleSystemRenderer ParticleSystemRenderer_0;

	// Token: 0x0400461F RID: 17951
	[NonSerialized]
	public int Int_2;
}
