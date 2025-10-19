using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Koenigz.PerfectCulling.EFT;
using UnityEngine;
using UnityEngine.Rendering;

namespace Koenigz.PerfectCulling
{
	// Token: 0x02000BB5 RID: 2997
	[Serializable]
	public class PerfectCullingBakeGroup
	{
		// Token: 0x06005D76 RID: 23926 RVA: 0x001B68B5 File Offset: 0x001B4AB5
		public bool ContainsRenderers()
		{
			return this.renderers != null && this.renderers.Length != 0;
		}

		// Token: 0x06005D77 RID: 23927 RVA: 0x003F58C0 File Offset: 0x003F3AC0
		public LODGroup TryGetLODGroupFromRenderersHierarchyUpwards()
		{
			if (this.renderers == null)
			{
				return null;
			}
			foreach (Renderer renderer in this.renderers)
			{
				if (!(renderer == null))
				{
					LODGroup lodgroup = GClass1228.TryGetParentLODGroup(renderer.transform);
					if (lodgroup != null)
					{
						return lodgroup;
					}
				}
			}
			return null;
		}

		// Token: 0x06005D78 RID: 23928 RVA: 0x003F5914 File Offset: 0x003F3B14
		public float GetVisualVerticalSize()
		{
			if (this.renderers != null && this.renderers.Length != 0)
			{
				return this.renderers[0].bounds.size.y;
			}
			return 1f;
		}

		// Token: 0x06005D79 RID: 23929 RVA: 0x003F5954 File Offset: 0x003F3B54
		public Vector3 GetCenter()
		{
			Vector3 vector = Vector3.zero;
			if (this.renderers == null || this.renderers.Length == 0)
			{
				return vector;
			}
			float num = 0f;
			foreach (Renderer renderer in this.renderers)
			{
				if (!(renderer == null))
				{
					vector += renderer.bounds.center;
					num += 1f;
				}
			}
			if (num > 0f)
			{
				return vector / num;
			}
			return Vector3.zero;
		}

		// Token: 0x06005D7A RID: 23930 RVA: 0x003F59D8 File Offset: 0x003F3BD8
		public bool ContainsRenderer(Renderer rend)
		{
			PerfectCullingBakeGroup.Class825 @class = new PerfectCullingBakeGroup.Class825();
			@class.rend = rend;
			return this.renderers != null && this.renderers.Length != 0 && !(@class.rend == null) && Array.Find<Renderer>(this.renderers, new Predicate<Renderer>(@class.method_0)) != null;
		}

		// Token: 0x06005D7B RID: 23931 RVA: 0x003F5A34 File Offset: 0x003F3C34
		public void DeleteRuntimeProxies()
		{
			Renderer[] array = this.runtimeProxies;
			for (int i = 0; i < array.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(array[i].gameObject);
			}
			this.runtimeProxies = null;
		}

		// Token: 0x06005D7C RID: 23932 RVA: 0x003F5A6C File Offset: 0x003F3C6C
		public void CreateRuntimeProxies()
		{
			if (this.runtimeProxies != null)
			{
				return;
			}
			List<Renderer> list = new List<Renderer>();
			Material rainbowProxyMaterial = PerfectCullingResourcesLocator.Instance.RainbowProxyMaterial;
			foreach (PerfectCullingBakeGroup.RuntimeGroupContent runtimeGroupContent in this.RuntimeGroupContent_0)
			{
				if (runtimeGroupContent.Renderer is MeshRenderer)
				{
					MeshRenderer meshRenderer = GClass1228.CloneRenderer(runtimeGroupContent.Renderer as MeshRenderer, rainbowProxyMaterial);
					meshRenderer.enabled = !this.isGroupEnabled;
					list.Add(meshRenderer);
				}
			}
			this.runtimeProxies = list.ToArray();
		}

		// Token: 0x06005D7D RID: 23933 RVA: 0x003F5AF8 File Offset: 0x003F3CF8
		public void method_0()
		{
			if (!Application.isPlaying)
			{
				throw new InvalidOperationException("Playmode only allowed for autotesting");
			}
			Material autotestRendererMaterialOpaque = PerfectCullingResourcesLocator.Instance.AutotestRendererMaterialOpaque;
			Material autotestRendererMaterialTransparent = PerfectCullingResourcesLocator.Instance.AutotestRendererMaterialTransparent;
			Material autotestProxyMaterialOpaque = PerfectCullingResourcesLocator.Instance.AutotestProxyMaterialOpaque;
			Material autotestProxyMaterialTransparent = PerfectCullingResourcesLocator.Instance.AutotestProxyMaterialTransparent;
			if (this.groupType == PerfectCullingBakeGroup.GroupType.LOD)
			{
				LODGroup original = this.method_1();
				foreach (Renderer renderer in this.renderers)
				{
					if (renderer != null)
					{
						renderer.enabled = false;
					}
				}
				this.renderers = GClass1228.smethod_1(original, autotestRendererMaterialOpaque, autotestRendererMaterialTransparent, null).ToArray();
				this.Init();
				this.runtimeProxies = GClass1228.smethod_1(original, autotestProxyMaterialOpaque, autotestProxyMaterialTransparent, null).ToArray();
				return;
			}
		}

		// Token: 0x06005D7E RID: 23934 RVA: 0x003F5BBC File Offset: 0x003F3DBC
		public LODGroup method_1()
		{
			foreach (Renderer renderer in this.renderers)
			{
				if (!(renderer == null))
				{
					LODGroup lodgroup = GClass1228.ContainsComponentOnParentInHierarchy<LODGroup>(renderer.transform);
					if (lodgroup != null)
					{
						return lodgroup;
					}
					lodgroup = renderer.GetComponent<LODGroup>();
					if (lodgroup != null)
					{
						return lodgroup;
					}
				}
			}
			return null;
		}

		// Token: 0x06005D7F RID: 23935 RVA: 0x003F5C18 File Offset: 0x003F3E18
		public void ValidateRuntime()
		{
			if (this.RuntimeGroupContent_0 != null)
			{
				for (int i = 0; i < this.Int_0; i++)
				{
					PerfectCullingBakeGroup.RuntimeGroupContent runtimeGroupContent = this.RuntimeGroupContent_0[i];
					if (runtimeGroupContent.Renderer == null)
					{
						if (runtimeGroupContent.RendererObj != null)
						{
							Debug.LogError("Null runtime renderer " + runtimeGroupContent.RendererObjName, runtimeGroupContent.RendererObj);
						}
						else
						{
							Debug.LogError("Null runtime renderer and GameObject " + runtimeGroupContent.RendererObjName);
						}
					}
				}
			}
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06005D80 RID: 23936 RVA: 0x001B68CB File Offset: 0x001B4ACB
		public IEnumerator<Vector3> EnumerateCenters
		{
			get
			{
				PerfectCullingBakeGroup.Class826 @class = new PerfectCullingBakeGroup.Class826(0);
				@class.perfectCullingBakeGroup_0 = this;
				return @class;
			}
		}

		// Token: 0x06005D81 RID: 23937 RVA: 0x003F5C9C File Offset: 0x003F3E9C
		public Bounds method_2()
		{
			foreach (Renderer renderer in this.renderers)
			{
				if (renderer != null && (!(renderer is MeshRenderer) || !((renderer as MeshRenderer).GetComponent<MeshFilter>().sharedMesh == null)))
				{
					return renderer.bounds;
				}
			}
			Debug.LogError("No valid bounds or renderers in group");
			return default(Bounds);
		}

		// Token: 0x06005D82 RID: 23938 RVA: 0x003F5D08 File Offset: 0x003F3F08
		public ValueTuple<bool, Bounds> GetGroupBounds()
		{
			if (this.renderers != null && this.renderers.Length != 0)
			{
				Bounds item = this.method_2();
				foreach (Renderer renderer in this.renderers)
				{
					if (renderer != null && (!(renderer is MeshRenderer) || !((renderer as MeshRenderer).GetComponent<MeshFilter>().sharedMesh == null)))
					{
						item.Encapsulate(renderer.bounds);
					}
				}
				return new ValueTuple<bool, Bounds>(true, item);
			}
			return new ValueTuple<bool, Bounds>(false, default(Bounds));
		}

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06005D83 RID: 23939 RVA: 0x001B68DA File Offset: 0x001B4ADA
		public PerfectCullingBakeGroup.RuntimeGroupContent[] RuntimeGroupData
		{
			get
			{
				return this.RuntimeGroupContent_0;
			}
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06005D84 RID: 23940 RVA: 0x001B68E2 File Offset: 0x001B4AE2
		// (set) Token: 0x06005D85 RID: 23941 RVA: 0x001B68EA File Offset: 0x001B4AEA
		public bool IsEnabled
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.isGroupEnabled;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.isGroupEnabled = value;
				this.Toggle(value);
			}
		}

		// Token: 0x06005D86 RID: 23942 RVA: 0x003F5D94 File Offset: 0x003F3F94
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void RuntimeSetForceRenderingOff(bool forceRenderingOff)
		{
			for (int i = 0; i < this.Int_0; i++)
			{
				this.RuntimeGroupContent_0[i].Renderer.forceRenderingOff = forceRenderingOff;
			}
		}

		// Token: 0x06005D87 RID: 23943 RVA: 0x003F5DCC File Offset: 0x003F3FCC
		public int Init()
		{
			int num = 0;
			this.RuntimeGroupContent_0 = new PerfectCullingBakeGroup.RuntimeGroupContent[this.renderers.Length];
			if (this.groupType == PerfectCullingBakeGroup.GroupType.LOD && this.renderers != null)
			{
				foreach (Renderer renderer in this.renderers)
				{
					if (renderer != null)
					{
						this.runtimeLodGroup = renderer.transform.parent.GetComponent<LODGroup>();
						break;
					}
				}
			}
			if (this.cullingLightObjects != null && this.cullingLightObjects.Length != 0)
			{
				List<Light> list = new List<Light>();
				foreach (CullingObject cullingObject in this.cullingLightObjects)
				{
					if (!(cullingObject == null))
					{
						Light component = cullingObject.GetComponent<Light>();
						if (component != null)
						{
							list.Add(component);
						}
					}
				}
				this.runtimeLights = list.ToArray();
			}
			foreach (Renderer renderer2 in this.renderers)
			{
				if (renderer2 == null)
				{
					num++;
				}
				else if (renderer2.shadowCastingMode == ShadowCastingMode.ShadowsOnly)
				{
					Vector3 size = renderer2.bounds.size;
					PerfectCullingBakeGroup.numPersistentShadowLods++;
				}
				else
				{
					this.PushRuntimeRenderer(renderer2);
				}
			}
			return num;
		}

		// Token: 0x06005D88 RID: 23944 RVA: 0x001B68FA File Offset: 0x001B4AFA
		public void PushRuntimeRenderer(Renderer renderer)
		{
			this.method_3(new PerfectCullingBakeGroup.RuntimeGroupContent(renderer, renderer.shadowCastingMode));
		}

		// Token: 0x06005D89 RID: 23945 RVA: 0x003F5F00 File Offset: 0x003F4100
		public bool PopRuntimeRenderer(Renderer renderer)
		{
			int num = -1;
			int i = 0;
			while (i < this.Int_0)
			{
				if (!(this.RuntimeGroupContent_0[i].Renderer == renderer))
				{
					i++;
				}
				else
				{
					num = i;
					IL_30:
					if (num == -1)
					{
						return false;
					}
					if (this.Int_0 >= 2)
					{
						ref PerfectCullingBakeGroup.RuntimeGroupContent ptr = ref this.RuntimeGroupContent_0[num];
						PerfectCullingBakeGroup.RuntimeGroupContent[] runtimeGroupContent_ = this.RuntimeGroupContent_0;
						int num2 = this.Int_0 - 1;
						PerfectCullingBakeGroup.RuntimeGroupContent runtimeGroupContent = this.RuntimeGroupContent_0[this.Int_0 - 1];
						PerfectCullingBakeGroup.RuntimeGroupContent runtimeGroupContent2 = this.RuntimeGroupContent_0[num];
						ptr = runtimeGroupContent;
						runtimeGroupContent_[num2] = runtimeGroupContent2;
					}
					this.method_4();
					return true;
				}
			}
			goto IL_30;
		}

		// Token: 0x06005D8A RID: 23946 RVA: 0x003F5FA4 File Offset: 0x003F41A4
		public void method_3(PerfectCullingBakeGroup.RuntimeGroupContent groupContent)
		{
			if (this.Int_0 >= this.RuntimeGroupContent_0.Length)
			{
				Array.Resize<PerfectCullingBakeGroup.RuntimeGroupContent>(ref this.RuntimeGroupContent_0, Mathf.Max(1, this.Int_0) * 2);
			}
			this.RuntimeGroupContent_0[this.Int_0] = groupContent;
			this.Int_0++;
		}

		// Token: 0x06005D8B RID: 23947 RVA: 0x003F5FFC File Offset: 0x003F41FC
		public PerfectCullingBakeGroup.RuntimeGroupContent method_4()
		{
			if (this.Int_0 <= 0)
			{
				return default(PerfectCullingBakeGroup.RuntimeGroupContent);
			}
			this.Int_0--;
			return this.RuntimeGroupContent_0[this.Int_0];
		}

		// Token: 0x06005D8C RID: 23948 RVA: 0x003F603C File Offset: 0x003F423C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Toggle(bool rendererEnabled)
		{
			if (this.runtimeProxies != null)
			{
				Renderer[] array = this.runtimeProxies;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].enabled = !rendererEnabled;
				}
			}
			if (this.cullingLightObjects != null)
			{
				foreach (CullingObject cullingObject in this.cullingLightObjects)
				{
					if (cullingObject != null)
					{
						cullingObject.SetAutocullVisibility(rendererEnabled);
					}
				}
			}
			if (this.analyticSources != null)
			{
				foreach (AnalyticSource analyticSource in this.analyticSources)
				{
					if (analyticSource != null)
					{
						analyticSource.IsAutocullVisible = rendererEnabled;
					}
				}
			}
			if (this.screenDistanceSwitcher != null)
			{
				this.screenDistanceSwitcher.IsBakedAutocullVisible = rendererEnabled;
			}
			for (int j = 0; j < this.Int_0; j++)
			{
				this.RuntimeGroupContent_0[j].Renderer.enabled = rendererEnabled;
			}
		}

		// Token: 0x06005D8D RID: 23949 RVA: 0x003F6124 File Offset: 0x003F4324
		public void ForeachRenderer(Action<Renderer> actionForRenderer)
		{
			foreach (Renderer obj in this.renderers)
			{
				actionForRenderer(obj);
			}
		}

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06005D8E RID: 23950 RVA: 0x003F6154 File Offset: 0x003F4354
		public float Volume
		{
			get
			{
				Vector3 vector = Vector3.zero;
				if (this.renderers != null && this.renderers.Length != 0)
				{
					foreach (Renderer renderer in this.renderers)
					{
						if (renderer != null)
						{
							vector = Vector3.Max(vector, renderer.bounds.size);
						}
					}
					return Mathf.Max(vector.x, Mathf.Max(vector.y, vector.z));
				}
				return 0f;
			}
		}

		// Token: 0x040052EF RID: 21231
		public PerfectCullingBakeGroup.GroupType groupType;

		// Token: 0x040052F0 RID: 21232
		public Renderer[] renderers;

		// Token: 0x040052F1 RID: 21233
		public ScreenDistanceSwitcher screenDistanceSwitcher;

		// Token: 0x040052F2 RID: 21234
		public EOccludeMode occludeMode;

		// Token: 0x040052F3 RID: 21235
		public int serializedGroupId;

		// Token: 0x040052F4 RID: 21236
		public float lightBakeSize;

		// Token: 0x040052F5 RID: 21237
		public Vector3 lightBakePosition;

		// Token: 0x040052F6 RID: 21238
		public Vector3 lightDir;

		// Token: 0x040052F7 RID: 21239
		public float lightAngle;

		// Token: 0x040052F8 RID: 21240
		public LightType lightType;

		// Token: 0x040052F9 RID: 21241
		public CullingObject[] cullingLightObjects;

		// Token: 0x040052FA RID: 21242
		public AnalyticSource[] analyticSources;

		// Token: 0x040052FB RID: 21243
		[NonSerialized]
		public int vertexCount;

		// Token: 0x040052FC RID: 21244
		[NonSerialized]
		public ushort runtimeGroupIndex;

		// Token: 0x040052FD RID: 21245
		[NonSerialized]
		public int updateCounter;

		// Token: 0x040052FE RID: 21246
		[NonSerialized]
		public Renderer[] runtimeProxies;

		// Token: 0x040052FF RID: 21247
		[NonSerialized]
		public LODGroup runtimeLodGroup;

		// Token: 0x04005300 RID: 21248
		[NonSerialized]
		public int Int_0;

		// Token: 0x04005301 RID: 21249
		[NonSerialized]
		public PerfectCullingBakeGroup.RuntimeGroupContent[] RuntimeGroupContent_0;

		// Token: 0x04005302 RID: 21250
		[NonSerialized]
		public bool isGroupEnabled = true;

		// Token: 0x04005303 RID: 21251
		public const float PERSISTENT_SHADOW_OBJ_SIZE = 2.5f;

		// Token: 0x04005304 RID: 21252
		public static int numPersistentShadowLods;

		// Token: 0x04005305 RID: 21253
		[NonSerialized]
		public Light[] runtimeLights;

		// Token: 0x020026DE RID: 9950
		public readonly struct RuntimeGroupContent
		{
			// Token: 0x06011AD2 RID: 72402 RVA: 0x00237E77 File Offset: 0x00236077
			public RuntimeGroupContent(Renderer renderer, ShadowCastingMode shadowCastingMode)
			{
				this.Renderer = renderer;
				this.ShadowCastingMode = shadowCastingMode;
				this.RendererObj = renderer.gameObject;
				this.RendererObjName = renderer.gameObject.name;
			}

			// Token: 0x0400E25D RID: 57949
			public readonly Renderer Renderer;

			// Token: 0x0400E25E RID: 57950
			public readonly ShadowCastingMode ShadowCastingMode;

			// Token: 0x0400E25F RID: 57951
			public readonly GameObject RendererObj;

			// Token: 0x0400E260 RID: 57952
			public readonly string RendererObjName;
		}

		// Token: 0x020026DF RID: 9951
		public enum GroupType
		{
			// Token: 0x0400E262 RID: 57954
			Other,
			// Token: 0x0400E263 RID: 57955
			LOD,
			// Token: 0x0400E264 RID: 57956
			User,
			// Token: 0x0400E265 RID: 57957
			Light,
			// Token: 0x0400E266 RID: 57958
			CullingLightObject,
			// Token: 0x0400E267 RID: 57959
			Door,
			// Token: 0x0400E268 RID: 57960
			Portal,
			// Token: 0x0400E269 RID: 57961
			CullingCell,
			// Token: 0x0400E26A RID: 57962
			BakedLod
		}

		// Token: 0x020026E0 RID: 9952
		[CompilerGenerated]
		public class Class825
		{
			// Token: 0x06011AD4 RID: 72404 RVA: 0x00237EAC File Offset: 0x002360AC
			public bool method_0(Renderer x)
			{
				return this.rend == x;
			}

			// Token: 0x0400E26B RID: 57963
			public Renderer rend;
		}
	}
}
