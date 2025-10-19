using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C52 RID: 3154
	[Serializable]
	public class GPUInstancerSettings : ScriptableObject
	{
		// Token: 0x06006198 RID: 24984 RVA: 0x001B92D5 File Offset: 0x001B74D5
		public int GetDefaultDetailDistance(bool isOptic)
		{
			if (!isOptic)
			{
				return this.DEFAULT_DETAIL_DISTANCE.x;
			}
			return this.DEFAULT_DETAIL_DISTANCE.y;
		}

		// Token: 0x06006199 RID: 24985 RVA: 0x001B92F1 File Offset: 0x001B74F1
		public float GetDefaultFrustumOffset(bool isOptic)
		{
			if (!isOptic)
			{
				return this.DEFAULT_FRUSTUM_OFFSET.x;
			}
			return this.DEFAULT_FRUSTUM_OFFSET.y;
		}

		// Token: 0x0600619A RID: 24986 RVA: 0x001B930D File Offset: 0x001B750D
		public int GetDefaultDetailCellSize(bool isOptic)
		{
			if (!isOptic)
			{
				return this.DEFAULT_DETAIL_CELL_SIZE.x;
			}
			return this.DEFAULT_DETAIL_CELL_SIZE.y;
		}

		// Token: 0x0600619B RID: 24987 RVA: 0x001B9329 File Offset: 0x001B7529
		public float GetDefaultDetailDensity(Terrain terrain, bool isOptic)
		{
			return terrain.detailObjectDensity * (isOptic ? this.DEFAULT_DETAIL_DENSITY_FACTOR.y : this.DEFAULT_DETAIL_DENSITY_FACTOR.x);
		}

		// Token: 0x0600619C RID: 24988 RVA: 0x00407DFC File Offset: 0x00405FFC
		public void AddExtension(GPUInstancerSettingsExtension extension)
		{
			if (extension == null)
			{
				return;
			}
			if (this.extensionSettings == null)
			{
				this.extensionSettings = new List<GPUInstancerSettingsExtension>();
			}
			this.extensionSettings.RemoveAll(new Predicate<GPUInstancerSettingsExtension>(GPUInstancerSettings.Class876.class876_0.method_0));
			if (!this.extensionSettings.Contains(extension))
			{
				this.extensionSettings.Add(extension);
			}
		}

		// Token: 0x0600619D RID: 24989 RVA: 0x001B934D File Offset: 0x001B754D
		public static GPUInstancerSettings GetDefaultGPUInstancerSettings()
		{
			GPUInstancerSettings gpuinstancerSettings = Resources.Load<GPUInstancerSettings>(GClass1262.SETTINGS_PATH + GClass1262.GPUI_SETTINGS_DEFAULT_NAME);
			gpuinstancerSettings.SetDefultBindings();
			return gpuinstancerSettings;
		}

		// Token: 0x0600619E RID: 24990 RVA: 0x00407E6C File Offset: 0x0040606C
		public virtual void SetDefultBindings()
		{
			this.SetDefaultGPUInstancerShaderBindings();
			this.SetDefaultGPUInstancerBillboardAtlasBindings();
			this.SetDefaultShaderVariantCollection();
			this.renderingSettingPresets = new List<GPUInstancerSettings.GPUIRenderingSettings>
			{
				new GPUInstancerSettings.GPUIRenderingSettings
				{
					platform = GPUIPlatform.Default,
					matrixHandlingType = GPUIMatrixHandlingType.Default,
					computeThreadCount = GPUIComputeThreadCount.x512
				},
				new GPUInstancerSettings.GPUIRenderingSettings
				{
					platform = GPUIPlatform.OpenGLCore,
					matrixHandlingType = GPUIMatrixHandlingType.Default,
					computeThreadCount = GPUIComputeThreadCount.x256
				},
				new GPUInstancerSettings.GPUIRenderingSettings
				{
					platform = GPUIPlatform.Metal,
					matrixHandlingType = GPUIMatrixHandlingType.Default,
					computeThreadCount = GPUIComputeThreadCount.x256
				},
				new GPUInstancerSettings.GPUIRenderingSettings
				{
					platform = GPUIPlatform.GLES31,
					matrixHandlingType = GPUIMatrixHandlingType.CopyToTexture,
					computeThreadCount = GPUIComputeThreadCount.x128
				},
				new GPUInstancerSettings.GPUIRenderingSettings
				{
					platform = GPUIPlatform.Vulkan,
					matrixHandlingType = GPUIMatrixHandlingType.MatrixAppend,
					computeThreadCount = GPUIComputeThreadCount.x128
				},
				new GPUInstancerSettings.GPUIRenderingSettings
				{
					platform = GPUIPlatform.PS4,
					matrixHandlingType = GPUIMatrixHandlingType.Default,
					computeThreadCount = GPUIComputeThreadCount.x512
				},
				new GPUInstancerSettings.GPUIRenderingSettings
				{
					platform = GPUIPlatform.XBoxOne,
					matrixHandlingType = GPUIMatrixHandlingType.Default,
					computeThreadCount = GPUIComputeThreadCount.x512
				}
			};
		}

		// Token: 0x0600619F RID: 24991 RVA: 0x001B9369 File Offset: 0x001B7569
		public virtual void SetDefaultGPUInstancerShaderBindings()
		{
			if (this.shaderBindings == null)
			{
				this.shaderBindings = GPUInstancerSettings.GetDefaultGPUInstancerShaderBindings();
			}
		}

		// Token: 0x060061A0 RID: 24992 RVA: 0x001B9384 File Offset: 0x001B7584
		public static GPUInstancerShaderBindings GetDefaultGPUInstancerShaderBindings()
		{
			return Resources.Load<GPUInstancerShaderBindings>(GClass1262.SETTINGS_PATH + GClass1262.SHADER_BINDINGS_DEFAULT_NAME);
		}

		// Token: 0x060061A1 RID: 24993 RVA: 0x001B939A File Offset: 0x001B759A
		public virtual void SetDefaultGPUInstancerBillboardAtlasBindings()
		{
			if (this.billboardAtlasBindings == null)
			{
				this.billboardAtlasBindings = GPUInstancerSettings.GetDefaultGPUInstancerBillboardAtlasBindings();
			}
		}

		// Token: 0x060061A2 RID: 24994 RVA: 0x001B93B5 File Offset: 0x001B75B5
		public static GPUInstancerBillboardAtlasBindings GetDefaultGPUInstancerBillboardAtlasBindings()
		{
			return Resources.Load<GPUInstancerBillboardAtlasBindings>(GClass1262.SETTINGS_PATH + GClass1262.BILLBOARD_ATLAS_BINDINGS_DEFAULT_NAME);
		}

		// Token: 0x060061A3 RID: 24995 RVA: 0x001B93CB File Offset: 0x001B75CB
		public virtual void SetDefaultShaderVariantCollection()
		{
			if (this.disableShaderVariantCollection)
			{
				return;
			}
			if (this.shaderVariantCollection == null)
			{
				this.shaderVariantCollection = GPUInstancerSettings.GetDefaultShaderVariantCollection();
			}
			this.SetDefaultShaderVariants();
		}

		// Token: 0x060061A4 RID: 24996 RVA: 0x001B93F5 File Offset: 0x001B75F5
		public static ShaderVariantCollection GetDefaultShaderVariantCollection()
		{
			return Resources.Load<ShaderVariantCollection>(GClass1262.SETTINGS_PATH + GClass1262.SHADER_VARIANT_COLLECTION_DEFAULT_NAME);
		}

		// Token: 0x060061A5 RID: 24997 RVA: 0x001B940B File Offset: 0x001B760B
		public virtual void SetDefaultShaderVariants()
		{
			this.AddShaderVariantToCollection(GClass1262.SHADER_GPUI_SHADOWS_ONLY, null);
			this.AddShaderVariantToCollection(GClass1262.SHADER_GPUI_HIZ_OCCLUSION_GENERATOR, null);
			this.AddShaderVariantToCollection(GClass1262.SHADER_GPUI_TREE_PROXY, null);
		}

		// Token: 0x060061A6 RID: 24998 RVA: 0x001B9431 File Offset: 0x001B7631
		public virtual void AddShaderVariantToCollection(string shaderName, string extensionCode = null)
		{
		}

		// Token: 0x060061A7 RID: 24999 RVA: 0x001B9433 File Offset: 0x001B7633
		public virtual void AddShaderVariantToCollection(Material material, string extensionCode = null)
		{
		}

		// Token: 0x060061A8 RID: 25000 RVA: 0x00407F78 File Offset: 0x00406178
		public GPUIMatrixHandlingType GetMatrixHandlingType(GPUIPlatform platform)
		{
			if (this.hasCustomRenderingSettings && this.customRenderingSettings != null)
			{
				return this.customRenderingSettings.matrixHandlingType;
			}
			for (int i = 0; i < this.renderingSettingPresets.Count; i++)
			{
				if (this.renderingSettingPresets[i].platform == platform)
				{
					return this.renderingSettingPresets[i].matrixHandlingType;
				}
			}
			return GPUIMatrixHandlingType.Default;
		}

		// Token: 0x060061A9 RID: 25001 RVA: 0x00407FE0 File Offset: 0x004061E0
		public GPUIComputeThreadCount GetComputeThreadCount(GPUIPlatform platform)
		{
			if (this.hasCustomRenderingSettings && this.customRenderingSettings != null)
			{
				return this.customRenderingSettings.computeThreadCount;
			}
			for (int i = 0; i < this.renderingSettingPresets.Count; i++)
			{
				if (this.renderingSettingPresets[i].platform == platform)
				{
					return this.renderingSettingPresets[i].computeThreadCount;
				}
			}
			return GPUIComputeThreadCount.x1024;
		}

		// Token: 0x04005706 RID: 22278
		public float versionNo;

		// Token: 0x04005707 RID: 22279
		public GPUInstancerShaderBindings shaderBindings;

		// Token: 0x04005708 RID: 22280
		public GPUInstancerBillboardAtlasBindings billboardAtlasBindings;

		// Token: 0x04005709 RID: 22281
		public ShaderVariantCollection shaderVariantCollection;

		// Token: 0x0400570A RID: 22282
		public bool packagesLoaded;

		// Token: 0x0400570B RID: 22283
		public bool isHDRP;

		// Token: 0x0400570C RID: 22284
		public bool isLWRP;

		// Token: 0x0400570D RID: 22285
		public bool isShaderGraphPresent;

		// Token: 0x0400570E RID: 22286
		public int instancingBoundsSize = 10000;

		// Token: 0x0400570F RID: 22287
		public float MAX_DETAIL_DISTANCE = 2500f;

		// Token: 0x04005710 RID: 22288
		public float MAX_TREE_DISTANCE = 2500f;

		// Token: 0x04005711 RID: 22289
		public float MAX_PREFAB_DISTANCE = 10000f;

		// Token: 0x04005712 RID: 22290
		public int MAX_PREFAB_EXTRA_BUFFER_SIZE = 16384;

		// Token: 0x04005713 RID: 22291
		public Vector2Int DEFAULT_DETAIL_DISTANCE = new Vector2Int(55, 450);

		// Token: 0x04005714 RID: 22292
		public Vector2Int DEFAULT_DETAIL_CELL_SIZE = new Vector2Int(50, 150);

		// Token: 0x04005715 RID: 22293
		public Vector2 DEFAULT_DETAIL_DENSITY_FACTOR = new Vector2(0.5f, 0.25f);

		// Token: 0x04005716 RID: 22294
		public Vector2 DEFAULT_FRUSTUM_OFFSET = new Vector2(0.62f, 0.1f);

		// Token: 0x04005717 RID: 22295
		public bool DEFAULT_USE_DENSITY_MASK;

		// Token: 0x04005718 RID: 22296
		public float DEFAULT_GRASS_SHADOW_DISTANCE = 25f;

		// Token: 0x04005719 RID: 22297
		public bool useCustomPreviewBackgroundColor;

		// Token: 0x0400571A RID: 22298
		public Color previewBackgroundColor = Color.white;

		// Token: 0x0400571B RID: 22299
		public bool disableAutoGenerateBillboards;

		// Token: 0x0400571C RID: 22300
		public bool disableShaderVariantCollection;

		// Token: 0x0400571D RID: 22301
		public bool disableInstanceCountWarning;

		// Token: 0x0400571E RID: 22302
		public bool disableAutoShaderConversion;

		// Token: 0x0400571F RID: 22303
		public bool disableAutoVariantHandling;

		// Token: 0x04005720 RID: 22304
		public bool testBothEyesForVROcclusion = true;

		// Token: 0x04005721 RID: 22305
		public int vrRenderingMode;

		// Token: 0x04005722 RID: 22306
		public List<GPUInstancerSettingsExtension> extensionSettings;

		// Token: 0x04005723 RID: 22307
		public List<GPUInstancerSettings.GPUIRenderingSettings> renderingSettingPresets;

		// Token: 0x04005724 RID: 22308
		public bool hasCustomRenderingSettings;

		// Token: 0x04005725 RID: 22309
		public GPUInstancerSettings.GPUIRenderingSettings customRenderingSettings;

		// Token: 0x04005726 RID: 22310
		public GPUIOcclusionCullingType occlusionCullingType;

		// Token: 0x02002736 RID: 10038
		[Serializable]
		public class GPUIRenderingSettings
		{
			// Token: 0x0400E3D2 RID: 58322
			public GPUIPlatform platform;

			// Token: 0x0400E3D3 RID: 58323
			public GPUIMatrixHandlingType matrixHandlingType;

			// Token: 0x0400E3D4 RID: 58324
			public GPUIComputeThreadCount computeThreadCount;
		}

		// Token: 0x02002737 RID: 10039
		[CompilerGenerated]
		[Serializable]
		public class Class876
		{
			// Token: 0x06011BB9 RID: 72633 RVA: 0x0023885D File Offset: 0x00236A5D
			public bool method_0(GPUInstancerSettingsExtension ex)
			{
				return ex == null;
			}

			// Token: 0x0400E3D5 RID: 58325
			public static readonly GPUInstancerSettings.Class876 class876_0 = new GPUInstancerSettings.Class876();

			// Token: 0x0400E3D6 RID: 58326
			public static Predicate<GPUInstancerSettingsExtension> predicate_0;
		}
	}
}
