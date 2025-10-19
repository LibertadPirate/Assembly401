using System;
using UnityEngine;

// Token: 0x02000918 RID: 2328
public class CubeMapper : MonoBehaviour
{
	// Token: 0x06004B82 RID: 19330 RVA: 0x001A9FCC File Offset: 0x001A81CC
	public virtual void Update()
	{
		if (Input.GetKeyDown(KeyCode.Keypad4))
		{
			this.method_0();
		}
	}

	// Token: 0x06004B83 RID: 19331 RVA: 0x003ADE3C File Offset: 0x003AC03C
	public void method_0()
	{
		this._sdr = GClass870.FindUnityObjectOfType<ShaderDataReplacer>();
		if (this._sdr == null)
		{
			return;
		}
		foreach (Renderer renderer in base.transform.parent.GetComponentsInChildren<Renderer>(true))
		{
			if (renderer.name != "MuzzleJetCombinedMesh")
			{
				foreach (Material material in renderer.materials)
				{
					if (material.shader.name == this._sdr._shaderNameToReplaceData || material.shader.name == "Rain/Bumped Specular SMap Wet")
					{
						material.SetTexture(CubeMapper.int_0, this._sdr._cubemap);
						material.SetColor(CubeMapper.int_1, this._sdr._reflectColor);
						material.SetFloat(CubeMapper.int_2, this._sdr._specularness);
						material.SetFloat(CubeMapper.int_3, this._sdr._glossness);
					}
				}
			}
		}
	}

	// Token: 0x04004249 RID: 16969
	[SerializeField]
	protected string _weaponShaderNameToReplace = "p0/Reflective/Bumped Specular SMap";

	// Token: 0x0400424A RID: 16970
	protected ShaderDataReplacer _sdr;

	// Token: 0x0400424B RID: 16971
	private static readonly int int_0 = Shader.PropertyToID("_Cube");

	// Token: 0x0400424C RID: 16972
	private static readonly int int_1 = Shader.PropertyToID("_ReflectColor");

	// Token: 0x0400424D RID: 16973
	private static readonly int int_2 = Shader.PropertyToID("_Specularness");

	// Token: 0x0400424E RID: 16974
	private static readonly int int_3 = Shader.PropertyToID("_Glossness");
}
