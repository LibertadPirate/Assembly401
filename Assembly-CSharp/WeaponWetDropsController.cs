using System;
using UnityEngine;

// Token: 0x0200092B RID: 2347
[Obsolete]
public class WeaponWetDropsController : WeaponCubeMapper
{
	// Token: 0x06004C08 RID: 19464 RVA: 0x001AA6D3 File Offset: 0x001A88D3
	public void Init(Texture2D rainDistort, Texture2D rainMask)
	{
		this._refractionMap = rainDistort;
		this._mask = rainMask;
		base.Invoke("InternalInit", 1f);
	}

	// Token: 0x06004C09 RID: 19465 RVA: 0x003AFE78 File Offset: 0x003AE078
	public void InternalInit()
	{
		if (this._shaderToReplace == null)
		{
			this._shaderToReplace = GClass872.Find("Rain/Bumped Specular SMap Wet");
		}
		foreach (Renderer renderer in base.transform.parent.GetComponentsInChildren<Renderer>(true))
		{
			if (renderer.name != "MuzzleJetCombinedMesh")
			{
				foreach (Material material in renderer.materials)
				{
					if (material.shader.name == this._weaponShaderNameToReplace)
					{
						material.shader = this._shaderToReplace;
						material.SetFloat(WeaponWetDropsController._refr, this._refraction);
						material.SetFloat(WeaponWetDropsController._lerp, 1f);
						material.SetTexture(WeaponWetDropsController._dropsMap, this._refractionMap);
						material.SetTexture(WeaponWetDropsController._noise, this._mask);
					}
				}
			}
		}
	}

	// Token: 0x04004334 RID: 17204
	[SerializeField]
	private Shader _shaderToReplace;

	// Token: 0x04004335 RID: 17205
	[SerializeField]
	private float _refraction = 0.2f;

	// Token: 0x04004336 RID: 17206
	[SerializeField]
	private Texture2D _refractionMap;

	// Token: 0x04004337 RID: 17207
	[SerializeField]
	private Texture2D _mask;

	// Token: 0x04004338 RID: 17208
	private static readonly int _refr = Shader.PropertyToID("_Refr");

	// Token: 0x04004339 RID: 17209
	private static readonly int _lerp = Shader.PropertyToID("_Lerp");

	// Token: 0x0400433A RID: 17210
	private static readonly int _dropsMap = Shader.PropertyToID("_DropsMap");

	// Token: 0x0400433B RID: 17211
	private static readonly int _noise = Shader.PropertyToID("_Noise");
}
