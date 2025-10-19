using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200091C RID: 2332
[RequireComponent(typeof(Renderer))]
public class RainCondensator : MonoBehaviour
{
	// Token: 0x06004B87 RID: 19335 RVA: 0x003ADF5C File Offset: 0x003AC15C
	public void OnEnable()
	{
		if (!base.gameObject.name.Contains("Flare") && !base.gameObject.name.Contains("MuzzleJet"))
		{
			this.renderer_0 = base.GetComponent<Renderer>();
			this.bool_0 = (this.renderer_0 is SkinnedMeshRenderer);
			this.materialPropertyBlock_0 = new MaterialPropertyBlock();
			foreach (Material material in this.renderer_0.materials)
			{
				if (material.shader.name.Contains("SMap"))
				{
					material.SetFloat(RainCondensator.int_0, this.bool_0 ? 0.25f : 8f);
					material.SetFloat(RainCondensator.int_1, (float)Convert.ToInt32(this.bool_0));
					this.list_0.Add(material);
					material.EnableKeyword("USERAIN");
				}
			}
			RainController.smethod_0(this);
			return;
		}
		base.enabled = false;
	}

	// Token: 0x06004B88 RID: 19336 RVA: 0x003AE058 File Offset: 0x003AC258
	public void UpdateValues()
	{
		Vector3 vector = RainController.IsCameraUnderRain ? RainController.FallingVectorV3 : (0.9f * this.vector3_0);
		this.vector3_0 = Vector3.Slerp(this.vector3_0, vector, 0.3f);
		Vector3 v = -base.transform.InverseTransformDirection(vector);
		Vector3 v2 = -base.transform.InverseTransformDirection(this.vector3_0);
		this.materialPropertyBlock_0.SetVector(RainCondensator.int_2, v);
		this.materialPropertyBlock_0.SetVector(RainCondensator.int_3, v2);
		for (int i = 0; i < this.list_0.Count; i++)
		{
			this.renderer_0.SetPropertyBlock(this.materialPropertyBlock_0, i);
		}
	}

	// Token: 0x06004B89 RID: 19337 RVA: 0x003AE118 File Offset: 0x003AC318
	public void OnDisable()
	{
		foreach (Material material in this.renderer_0.materials)
		{
			if (material.shader.name.Contains("SMap"))
			{
				material.DisableKeyword("USERAIN");
			}
		}
		this.list_0.Clear();
		RainController.smethod_1(this);
	}

	// Token: 0x0400425A RID: 16986
	private const float float_0 = 8f;

	// Token: 0x0400425B RID: 16987
	private const float float_1 = 0.25f;

	// Token: 0x0400425C RID: 16988
	private const string string_0 = "USERAIN";

	// Token: 0x0400425D RID: 16989
	private const string string_1 = "SMap";

	// Token: 0x0400425E RID: 16990
	private static readonly int int_0 = Shader.PropertyToID("_RippleTexScale");

	// Token: 0x0400425F RID: 16991
	private static readonly int int_1 = Shader.PropertyToID("_SkinnedMeshMaterial");

	// Token: 0x04004260 RID: 16992
	private static readonly int int_2 = Shader.PropertyToID("_LocalRain");

	// Token: 0x04004261 RID: 16993
	private static readonly int int_3 = Shader.PropertyToID("_LocalRainAverage");

	// Token: 0x04004262 RID: 16994
	private bool bool_0;

	// Token: 0x04004263 RID: 16995
	private MaterialPropertyBlock materialPropertyBlock_0;

	// Token: 0x04004264 RID: 16996
	private List<Material> list_0 = new List<Material>();

	// Token: 0x04004265 RID: 16997
	private Renderer renderer_0;

	// Token: 0x04004266 RID: 16998
	private Vector3 vector3_0;
}
