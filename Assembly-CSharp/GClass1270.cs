using System;
using System.Collections.Generic;
using System.Linq;
using GPUInstancer;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000C4F RID: 3151
public class GClass1270
{
	// Token: 0x0600618A RID: 24970 RVA: 0x001B9265 File Offset: 0x001B7465
	public GClass1270(GPUInstancerPrototype prototype)
	{
		this.prototype = prototype;
	}

	// Token: 0x0600618B RID: 24971 RVA: 0x001B9297 File Offset: 0x001B7497
	public virtual void InitializeData()
	{
	}

	// Token: 0x0600618C RID: 24972 RVA: 0x001B9299 File Offset: 0x001B7499
	public virtual void ReleaseBuffers()
	{
	}

	// Token: 0x0600618D RID: 24973 RVA: 0x00407258 File Offset: 0x00405458
	public virtual void AddLodAndRenderer(Mesh mesh, List<Material> materials, MaterialPropertyBlock mpb, bool castShadows, float lodSize = -1f, MaterialPropertyBlock shadowMPB = null, bool excludeBounds = false, int layer = 0)
	{
		this.AddLod(lodSize, excludeBounds);
		this.AddRenderer(this.instanceLODs.Count - 1, mesh, materials, Matrix4x4.identity, mpb, castShadows, layer, shadowMPB, null);
	}

	// Token: 0x0600618E RID: 24974 RVA: 0x00407294 File Offset: 0x00405494
	public virtual void AddLod(float screenRelativeTransitionHeight = -1f, bool excludeBounds = false)
	{
		if (this.instanceLODs == null)
		{
			this.instanceLODs = new List<GClass1271>();
		}
		GClass1271 gclass = new GClass1271();
		gclass.excludeBounds = excludeBounds;
		this.instanceLODs.Add(gclass);
		if (this.instanceLODs.Count == 1 && screenRelativeTransitionHeight < 0f)
		{
			this.lodSizes[0] = 0f;
		}
		if (screenRelativeTransitionHeight < 0f)
		{
			return;
		}
		if (this.lodBiasApplied == -1f)
		{
			this.lodBiasApplied = QualitySettings.lodBias;
		}
		int num = (this.instanceLODs.Count - 1) * 4;
		if (this.instanceLODs.Count > 4)
		{
			num = (this.instanceLODs.Count - 5) * 4 + 1;
		}
		float num2 = screenRelativeTransitionHeight / ((!(this.prototype != null) || this.prototype.lodBiasAdjustment <= 0f) ? 1f : this.prototype.lodBiasAdjustment) / this.lodBiasApplied;
		this.lodSizes[num] = num2;
		if (GClass1274.matrixHandlingType != GPUIMatrixHandlingType.Default)
		{
			this.prototype.isLODCrossFade = false;
		}
		if (this.prototype.isLODCrossFade && !this.prototype.isLODCrossFadeAnimate)
		{
			float num3 = 1f;
			if (this.instanceLODs.Count > 1)
			{
				if (this.instanceLODs.Count < 5)
				{
					num3 = this.lodSizes[(this.instanceLODs.Count - 2) * 4];
				}
				else if (this.instanceLODs.Count == 5)
				{
					num3 = this.lodSizes[12];
				}
				else
				{
					num3 = this.lodSizes[(this.instanceLODs.Count - 6) * 4];
				}
			}
			float num4 = num3 - num2;
			float num5 = num2 + num4 * this.prototype.lodFadeTransitionWidth;
			this.lodSizes[num + 2] = num5;
		}
	}

	// Token: 0x0600618F RID: 24975 RVA: 0x00407448 File Offset: 0x00405648
	public virtual void AddRenderer(int lod, Mesh mesh, List<Material> materials, Matrix4x4 transformOffset, MaterialPropertyBlock mpb, bool castShadows, int layer = 0, MaterialPropertyBlock shadowMPB = null, Renderer rendererRef = null)
	{
		if (this.instanceLODs == null || this.instanceLODs.Count <= lod || this.instanceLODs[lod] == null)
		{
			Debug.LogError("Can't add renderer: Invalid LOD");
			return;
		}
		if (mesh == null)
		{
			Debug.LogError("Can't add renderer: mesh is null. Make sure that all the MeshFilters on the objects has a mesh assigned.");
			return;
		}
		if (materials != null && materials.Count != 0)
		{
			foreach (Material material in materials)
			{
				material.SetFloat("_ZWrite", 0f);
				material.SetFloat("_ZTest", 3f);
				material.SetFloat("AditionClip_ON", 0f);
				material.DisableKeyword("AditionClip_ON");
			}
			if (this.instanceLODs[lod].renderers == null)
			{
				this.instanceLODs[lod].renderers = new List<GClass1272>();
			}
			GClass1272 item = new GClass1272
			{
				mesh = mesh,
				materials = materials,
				transformOffset = transformOffset,
				mpb = mpb,
				shadowMPB = shadowMPB,
				layer = layer,
				castShadows = castShadows,
				rendererRef = rendererRef
			};
			this.instanceLODs[lod].renderers.Add(item);
			this.CalculateBounds();
			return;
		}
		Debug.LogError("Can't add renderer: no materials. Make sure that all the MeshRenderers have their materials assigned.");
	}

	// Token: 0x06006190 RID: 24976 RVA: 0x004075BC File Offset: 0x004057BC
	public virtual void CalculateBounds()
	{
		if (this.instanceLODs != null && this.instanceLODs.Count != 0 && this.instanceLODs[0].renderers != null && this.instanceLODs[0].renderers.Count != 0)
		{
			for (int i = 0; i < this.instanceLODs.Count; i++)
			{
				if (!this.instanceLODs[i].excludeBounds)
				{
					for (int j = 0; j < this.instanceLODs[i].renderers.Count; j++)
					{
						Bounds bounds = new Bounds(this.instanceLODs[i].renderers[j].mesh.bounds.center + this.instanceLODs[i].renderers[j].transformOffset.GetColumn(3), new Vector3(this.instanceLODs[i].renderers[j].mesh.bounds.size.x * this.instanceLODs[i].renderers[j].transformOffset.GetRow(0).magnitude, this.instanceLODs[i].renderers[j].mesh.bounds.size.y * this.instanceLODs[i].renderers[j].transformOffset.GetRow(1).magnitude, this.instanceLODs[i].renderers[j].mesh.bounds.size.z * this.instanceLODs[i].renderers[j].transformOffset.GetRow(2).magnitude));
						if (i == 0 && j == 0)
						{
							this.instanceBounds = bounds;
						}
						else
						{
							this.instanceBounds.Encapsulate(bounds);
						}
					}
				}
			}
			this.instanceBounds.size = this.instanceBounds.size + this.prototype.boundsOffset;
			return;
		}
	}

	// Token: 0x06006191 RID: 24977 RVA: 0x0040781C File Offset: 0x00405A1C
	public virtual bool CreateRenderersFromGameObject(GPUInstancerPrototype prototype)
	{
		if (prototype.prefabObject == null)
		{
			return false;
		}
		if (prototype.isShadowCasting && (prototype.shadowLODMap == null || prototype.shadowLODMap.Length != 16))
		{
			prototype.shadowLODMap = new float[]
			{
				0f,
				4f,
				0f,
				0f,
				1f,
				5f,
				0f,
				0f,
				2f,
				6f,
				0f,
				0f,
				3f,
				7f,
				0f,
				0f
			};
		}
		if (prototype.prefabObject.GetComponent<LODGroup>() != null)
		{
			return this.GenerateLODsFromLODGroup(prototype);
		}
		if (this.instanceLODs == null || this.instanceLODs.Count == 0)
		{
			this.AddLod(-1f, false);
		}
		return this.CreateRenderersFromMeshRenderers(0, prototype);
	}

	// Token: 0x06006192 RID: 24978 RVA: 0x004078B4 File Offset: 0x00405AB4
	public virtual bool GenerateLODsFromLODGroup(GPUInstancerPrototype prototype)
	{
		LODGroup component = prototype.prefabObject.GetComponent<LODGroup>();
		if (this.instanceLODs == null)
		{
			this.instanceLODs = new List<GClass1271>();
		}
		else
		{
			this.instanceLODs.Clear();
		}
		for (int i = 0; i < component.GetLODs().Length; i++)
		{
			bool flag = false;
			List<Renderer> list = new List<Renderer>();
			if (component.GetLODs()[i].renderers != null)
			{
				foreach (Renderer renderer in component.GetLODs()[i].renderers)
				{
					if (renderer != null && renderer is MeshRenderer && renderer.GetComponent<MeshFilter>() != null)
					{
						if (prototype.useGeneratedBillboard && prototype.treeType == GPUInstancerTreeType.SpeedTree8 && renderer.sharedMaterials[0].IsKeywordEnabled("EFFECT_BILLBOARD"))
						{
							flag = true;
						}
						else
						{
							list.Add(renderer);
						}
					}
					else if (renderer != null && renderer is BillboardRenderer)
					{
						flag = true;
					}
				}
			}
			if (!list.Any<Renderer>())
			{
				if (!flag)
				{
					Debug.LogWarning("LODGroup has no mesh renderers. Prefab: " + component.gameObject.name + " LODIndex: " + i.ToString());
				}
			}
			else
			{
				this.AddLod(component.GetLODs()[i].screenRelativeTransitionHeight, false);
				for (int k = 0; k < list.Count; k++)
				{
					List<Material> list2 = new List<Material>();
					for (int l = 0; l < list[k].sharedMaterials.Length; l++)
					{
						list2.Add(GClass1262.gpuiSettings.shaderBindings.GetInstancedMaterial(list[k].sharedMaterials[l], null));
						if (prototype.isLODCrossFade)
						{
							list2[l].EnableKeyword("LOD_FADE_CROSSFADE");
						}
					}
					Matrix4x4 matrix4x = Matrix4x4.identity;
					Transform transform = list[k].gameObject.transform;
					while (transform != component.gameObject.transform)
					{
						matrix4x = Matrix4x4.TRS(transform.localPosition, transform.localRotation, transform.localScale) * matrix4x;
						transform = transform.parent;
					}
					MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
					list[k].GetPropertyBlock(materialPropertyBlock);
					MaterialPropertyBlock materialPropertyBlock2 = null;
					if (prototype.isShadowCasting)
					{
						materialPropertyBlock2 = new MaterialPropertyBlock();
						list[k].GetPropertyBlock(materialPropertyBlock2);
					}
					this.AddRenderer(i, list[k].GetComponent<MeshFilter>().sharedMesh, list2, matrix4x, materialPropertyBlock, list[k].shadowCastingMode > ShadowCastingMode.Off, list[k].gameObject.layer, materialPropertyBlock2, null);
				}
			}
		}
		return true;
	}

	// Token: 0x06006193 RID: 24979 RVA: 0x00407B68 File Offset: 0x00405D68
	public virtual bool CreateRenderersFromMeshRenderers(int lod, GPUInstancerPrototype prototype)
	{
		if (this.instanceLODs == null || this.instanceLODs.Count <= lod || this.instanceLODs[lod] == null)
		{
			Debug.LogError("Can't create renderer(s): Invalid LOD");
			return false;
		}
		if (!prototype.prefabObject)
		{
			Debug.LogError("Can't create renderer(s): reference GameObject is null");
			return false;
		}
		List<MeshRenderer> list = new List<MeshRenderer>();
		this.GetMeshRenderersOfTransform(prototype.prefabObject.transform, list);
		if (list != null && list.Count != 0)
		{
			foreach (MeshRenderer meshRenderer in list)
			{
				if (meshRenderer.GetComponent<MeshFilter>() == null)
				{
					string[] array = new string[5];
					array[0] = "MeshRenderer with no MeshFilter found on GameObject <";
					array[1] = prototype.prefabObject.name;
					array[2] = "> (Child: <";
					int num = 3;
					GameObject gameObject = meshRenderer.gameObject;
					array[num] = ((gameObject != null) ? gameObject.ToString() : null);
					array[4] = ">). Are you missing a component?";
					Debug.LogWarning(string.Concat(array));
				}
				else
				{
					List<Material> list2 = new List<Material>();
					for (int i = 0; i < meshRenderer.sharedMaterials.Length; i++)
					{
						list2.Add(GClass1262.gpuiSettings.shaderBindings.GetInstancedMaterial(meshRenderer.sharedMaterials[i], null));
					}
					Matrix4x4 matrix4x = Matrix4x4.identity;
					Transform transform = meshRenderer.gameObject.transform;
					while (transform != prototype.prefabObject.transform)
					{
						matrix4x = Matrix4x4.TRS(transform.localPosition, transform.localRotation, transform.localScale) * matrix4x;
						transform = transform.parent;
					}
					MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
					meshRenderer.GetPropertyBlock(materialPropertyBlock);
					MaterialPropertyBlock materialPropertyBlock2 = null;
					if (prototype.isShadowCasting)
					{
						materialPropertyBlock2 = new MaterialPropertyBlock();
						meshRenderer.GetPropertyBlock(materialPropertyBlock2);
					}
					this.AddRenderer(lod, meshRenderer.GetComponent<MeshFilter>().sharedMesh, list2, matrix4x, materialPropertyBlock, meshRenderer.shadowCastingMode > ShadowCastingMode.Off, meshRenderer.gameObject.layer, materialPropertyBlock2, meshRenderer);
				}
			}
			return true;
		}
		Debug.LogError("Can't create renderer(s): no MeshRenderers found in the reference GameObject <" + prototype.prefabObject.name + "> or any of its children");
		return false;
	}

	// Token: 0x06006194 RID: 24980 RVA: 0x00407DA8 File Offset: 0x00405FA8
	public virtual void GetMeshRenderersOfTransform(Transform objectTransform, List<MeshRenderer> meshRenderers)
	{
		MeshRenderer component = objectTransform.GetComponent<MeshRenderer>();
		if (component != null)
		{
			meshRenderers.Add(component);
		}
		for (int i = 0; i < objectTransform.childCount; i++)
		{
			Transform child = objectTransform.GetChild(i);
			if (!(child.GetComponent<GPUInstancerPrefab>() != null))
			{
				this.GetMeshRenderersOfTransform(child, meshRenderers);
			}
		}
	}

	// Token: 0x040056E6 RID: 22246
	public GPUInstancerPrototype prototype;

	// Token: 0x040056E7 RID: 22247
	public List<GClass1271> instanceLODs;

	// Token: 0x040056E8 RID: 22248
	public Bounds instanceBounds;

	// Token: 0x040056E9 RID: 22249
	public float[] lodSizes = new float[]
	{
		1000f,
		1000f,
		1000f,
		1000f,
		1000f,
		1000f,
		1000f,
		1000f,
		1000f,
		1000f,
		1000f,
		1000f,
		1000f,
		1000f,
		1000f,
		1000f
	};

	// Token: 0x040056EA RID: 22250
	public float lodBiasApplied = -1f;

	// Token: 0x040056EB RID: 22251
	[HideInInspector]
	public Matrix4x4[] instanceDataArray;

	// Token: 0x040056EC RID: 22252
	public int instanceCount;

	// Token: 0x040056ED RID: 22253
	public int bufferSize;

	// Token: 0x040056EE RID: 22254
	public ComputeBuffer transformationMatrixVisibilityBuffer;

	// Token: 0x040056EF RID: 22255
	public ComputeBuffer argsBuffer;

	// Token: 0x040056F0 RID: 22256
	public ComputeBuffer instanceLODDataBuffer;

	// Token: 0x040056F1 RID: 22257
	public uint[] args;

	// Token: 0x040056F2 RID: 22258
	public bool hasShadowCasterBuffer;

	// Token: 0x040056F3 RID: 22259
	public Material shadowCasterMaterial;

	// Token: 0x040056F4 RID: 22260
	public ComputeBuffer shadowArgsBuffer;

	// Token: 0x040056F5 RID: 22261
	public uint[] shadowArgs;

	// Token: 0x040056F6 RID: 22262
	public bool transformDataModified;
}
