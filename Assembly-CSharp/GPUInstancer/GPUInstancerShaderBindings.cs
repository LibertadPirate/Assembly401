using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C58 RID: 3160
	public class GPUInstancerShaderBindings : ScriptableObject
	{
		// Token: 0x060061AD RID: 25005 RVA: 0x00408100 File Offset: 0x00406300
		public virtual bool HasExtension(string extensionCode)
		{
			GPUInstancerShaderBindings.Class877 @class = new GPUInstancerShaderBindings.Class877();
			@class.extensionCode = extensionCode;
			return this.shaderBindingsExtensions != null && this.shaderBindingsExtensions.Exists(new Predicate<GInterface117>(@class.method_0));
		}

		// Token: 0x060061AE RID: 25006 RVA: 0x0040813C File Offset: 0x0040633C
		public virtual void AddExtension(GInterface117 extension)
		{
			GPUInstancerShaderBindings.Class878 @class = new GPUInstancerShaderBindings.Class878();
			@class.extension = extension;
			if (this.shaderBindingsExtensions == null)
			{
				this.shaderBindingsExtensions = new List<GInterface117>();
			}
			if (!this.shaderBindingsExtensions.Exists(new Predicate<GInterface117>(@class.method_0)))
			{
				this.shaderBindingsExtensions.Add(@class.extension);
			}
		}

		// Token: 0x060061AF RID: 25007 RVA: 0x00408194 File Offset: 0x00406394
		public virtual GInterface117 GetExtension(string extensionCode)
		{
			if (this.shaderBindingsExtensions != null && this.shaderBindingsExtensions.Count > 0)
			{
				using (List<GInterface117>.Enumerator enumerator = this.shaderBindingsExtensions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GInterface117 ginterface = enumerator.Current;
						if (ginterface.GetExtensionCode().Equals(extensionCode))
						{
							return ginterface;
						}
					}
					goto IL_5A;
				}
				GInterface117 result;
				return result;
			}
			IL_5A:
			Debug.LogError("GPU Instancer Shader Bindings Extension can not be found. ExtensionCode: " + extensionCode);
			return null;
		}

		// Token: 0x060061B0 RID: 25008 RVA: 0x0040821C File Offset: 0x0040641C
		public virtual Shader GetInstancedShader(string shaderName, string extensionCode = null)
		{
			if (!string.IsNullOrEmpty(extensionCode))
			{
				GInterface117 extension = this.GetExtension(extensionCode);
				if (extension != null)
				{
					return extension.GetInstancedShader(this.shaderInstances, shaderName);
				}
				return null;
			}
			else
			{
				if (string.IsNullOrEmpty(shaderName))
				{
					return null;
				}
				if (this.shaderInstances == null)
				{
					this.shaderInstances = new List<ShaderInstance>();
				}
				foreach (ShaderInstance shaderInstance in this.shaderInstances)
				{
					if (shaderInstance.name.Equals(shaderName) && string.IsNullOrEmpty(shaderInstance.extensionCode))
					{
						return shaderInstance.instancedShader;
					}
				}
				if (GPUInstancerShaderBindings.list_0.Contains(shaderName))
				{
					return Shader.Find(GPUInstancerShaderBindings.list_1[GPUInstancerShaderBindings.list_0.IndexOf(shaderName)]);
				}
				if (GPUInstancerShaderBindings.list_1.Contains(shaderName))
				{
					return Shader.Find(shaderName);
				}
				if (GPUInstancerShaderBindings.list_2.Contains(shaderName))
				{
					return Shader.Find(shaderName);
				}
				if (!shaderName.Equals(GClass1262.SHADER_UNITY_STANDARD))
				{
					if (Application.isPlaying)
					{
						Debug.LogWarning("Can not find instanced shader for : " + shaderName + ". Using Standard shader instead.");
					}
					return this.GetInstancedShader(GClass1262.SHADER_UNITY_STANDARD, null);
				}
				Debug.LogWarning("Can not find instanced shader for : " + shaderName);
				return null;
			}
		}

		// Token: 0x060061B1 RID: 25009 RVA: 0x0040836C File Offset: 0x0040656C
		public virtual Material GetInstancedMaterial(Material originalMaterial, string extensionCode = null)
		{
			if (!string.IsNullOrEmpty(extensionCode))
			{
				GInterface117 extension = this.GetExtension(extensionCode);
				if (extension != null)
				{
					return extension.GetInstancedMaterial(this.shaderInstances, originalMaterial);
				}
				return null;
			}
			else
			{
				if (!(originalMaterial == null) && !(originalMaterial.shader == null))
				{
					Material material = new Material(this.GetInstancedShader(originalMaterial.shader.name, null));
					material.CopyPropertiesFromMaterial(originalMaterial);
					material.name = originalMaterial.name + "_GPUI";
					return material;
				}
				Debug.LogWarning("One of the GPU Instancer prototypes is missing material reference! Check the Material references in MeshRenderer.");
				return new Material(this.GetInstancedShader(GClass1262.SHADER_UNITY_STANDARD, null));
			}
		}

		// Token: 0x060061B2 RID: 25010 RVA: 0x001B9444 File Offset: 0x001B7644
		public virtual void ResetShaderInstances()
		{
			if (this.shaderInstances == null)
			{
				this.shaderInstances = new List<ShaderInstance>();
				return;
			}
			this.shaderInstances.Clear();
		}

		// Token: 0x060061B3 RID: 25011 RVA: 0x001B9465 File Offset: 0x001B7665
		public virtual void ClearEmptyShaderInstances()
		{
		}

		// Token: 0x060061B4 RID: 25012 RVA: 0x001B9467 File Offset: 0x001B7667
		public virtual void AddShaderInstance(string name, Shader instancedShader, bool isOriginalInstanced = false, string extensionCode = null)
		{
			this.shaderInstances.Add(new ShaderInstance(name, instancedShader, isOriginalInstanced, extensionCode));
		}

		// Token: 0x060061B5 RID: 25013 RVA: 0x00408404 File Offset: 0x00406604
		public virtual bool IsShadersInstancedVersionExists(string shaderName, string extensionCode = null)
		{
			if (!string.IsNullOrEmpty(extensionCode))
			{
				GInterface117 extension = this.GetExtension(extensionCode);
				return extension != null && extension.IsShadersInstancedVersionExists(this.shaderInstances, shaderName);
			}
			if (!GPUInstancerShaderBindings.list_0.Contains(shaderName) && !GPUInstancerShaderBindings.list_1.Contains(shaderName) && !GPUInstancerShaderBindings.list_2.Contains(shaderName))
			{
				foreach (ShaderInstance shaderInstance in this.shaderInstances)
				{
					if (shaderInstance.name.Equals(shaderName) && string.IsNullOrEmpty(shaderInstance.extensionCode))
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}

		// Token: 0x0400573D RID: 22333
		public List<ShaderInstance> shaderInstances;

		// Token: 0x0400573E RID: 22334
		private static readonly List<string> list_0 = new List<string>
		{
			GClass1262.SHADER_UNITY_STANDARD,
			GClass1262.SHADER_UNITY_STANDARD_SPECULAR,
			GClass1262.SHADER_UNITY_STANDARD_ROUGHNESS,
			GClass1262.SHADER_UNITY_VERTEXLIT,
			GClass1262.SHADER_UNITY_SPEED_TREE,
			GClass1262.SHADER_UNITY_SPEED_TREE_8,
			GClass1262.SHADER_UNITY_TREE_CREATOR_BARK,
			GClass1262.SHADER_UNITY_TREE_CREATOR_BARK_OPTIMIZED,
			GClass1262.SHADER_UNITY_TREE_CREATOR_LEAVES,
			GClass1262.SHADER_UNITY_TREE_CREATOR_LEAVES_OPTIMIZED,
			GClass1262.SHADER_UNITY_TREE_CREATOR_LEAVES_FAST,
			GClass1262.SHADER_UNITY_TREE_CREATOR_LEAVES_FAST_OPTIMIZED,
			GClass1262.SHADER_UNITY_TREE_SOFT_OCCLUSION_BARK,
			GClass1262.SHADER_UNITY_TREE_SOFT_OCCLUSION_LEAVES
		};

		// Token: 0x0400573F RID: 22335
		private static readonly List<string> list_1 = new List<string>
		{
			GClass1262.SHADER_GPUI_STANDARD,
			GClass1262.SHADER_GPUI_STANDARD_SPECULAR,
			GClass1262.SHADER_GPUI_STANDARD_ROUGHNESS,
			GClass1262.SHADER_GPUI_VERTEXLIT,
			GClass1262.SHADER_GPUI_SPEED_TREE,
			GClass1262.SHADER_GPUI_SPEED_TREE_8,
			GClass1262.SHADER_GPUI_TREE_CREATOR_BARK,
			GClass1262.SHADER_GPUI_TREE_CREATOR_BARK_OPTIMIZED,
			GClass1262.SHADER_GPUI_TREE_CREATOR_LEAVES,
			GClass1262.SHADER_GPUI_TREE_CREATOR_LEAVES_OPTIMIZED,
			GClass1262.SHADER_GPUI_TREE_CREATOR_LEAVES_FAST,
			GClass1262.SHADER_GPUI_TREE_CREATOR_LEAVES_FAST_OPTIMIZED,
			GClass1262.SHADER_GPUI_TREE_SOFT_OCCLUSION_BARK,
			GClass1262.SHADER_GPUI_TREE_SOFT_OCCLUSION_LEAVES
		};

		// Token: 0x04005740 RID: 22336
		private static readonly List<string> list_2 = new List<string>
		{
			GClass1262.SHADER_GPUI_FOLIAGE,
			GClass1262.SHADER_GPUI_FOLIAGE_LWRP,
			GClass1262.SHADER_GPUI_SHADOWS_ONLY,
			GClass1262.SHADER_GPUI_BILLBOARD_2D_RENDERER_TREE,
			GClass1262.SHADER_GPUI_BILLBOARD_2D_RENDERER_TREECREATOR,
			GClass1262.SHADER_GPUI_BILLBOARD_2D_RENDERER_SOFTOCCLUSION,
			GClass1262.SHADER_GPUI_BILLBOARD_2D_RENDERER_STANDARD,
			GClass1262.SHADER_GPUI_HIZ_OCCLUSION_GENERATOR,
			GClass1262.SHADER_GPUI_TREE_PROXY
		};

		// Token: 0x04005741 RID: 22337
		public List<GInterface117> shaderBindingsExtensions;

		// Token: 0x02002738 RID: 10040
		[CompilerGenerated]
		public class Class877
		{
			// Token: 0x06011BBB RID: 72635 RVA: 0x0023886E File Offset: 0x00236A6E
			public bool method_0(GInterface117 ex)
			{
				return ex.GetExtensionCode().Equals(this.extensionCode);
			}

			// Token: 0x0400E3D7 RID: 58327
			public string extensionCode;
		}

		// Token: 0x02002739 RID: 10041
		[CompilerGenerated]
		public class Class878
		{
			// Token: 0x06011BBD RID: 72637 RVA: 0x00238889 File Offset: 0x00236A89
			public bool method_0(GInterface117 ex)
			{
				return ex.GetExtensionCode().Equals(this.extension.GetExtensionCode());
			}

			// Token: 0x0400E3D8 RID: 58328
			public GInterface117 extension;
		}
	}
}
