using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Koenigz.PerfectCulling;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000BBE RID: 3006
public class GClass1217 : IDisposable
{
	// Token: 0x17000D6E RID: 3438
	// (get) Token: 0x06005DBF RID: 23999 RVA: 0x001B6A78 File Offset: 0x001B4C78
	public int[] Hash
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17000D6F RID: 3439
	// (get) Token: 0x06005DC0 RID: 24000 RVA: 0x001B6A80 File Offset: 0x001B4C80
	public Color32[] Colors
	{
		get
		{
			return this.Color32_0;
		}
	}

	// Token: 0x06005DC1 RID: 24001 RVA: 0x003F64E4 File Offset: 0x003F46E4
	public GClass1217(PerfectCullingBakeGroup[] groups, List<Renderer> additionalOccluders, bool setupRenderers = true)
	{
		this.PerfectCullingBakeGroup_0 = groups;
		this.List_0 = additionalOccluders;
		this.Int_0 = new int[16777216];
		this.Color32_0 = new Color32[this.PerfectCullingBakeGroup_0.Length];
		this.method_0();
		if (this.Material_0 == null)
		{
			Debug.LogError("Missing material");
			return;
		}
		this.Material_0 = UnityEngine.Object.Instantiate<Material>(this.Material_0);
		this.List_1.Add(this.Material_0);
		this.Material_0.enableInstancing = false;
		if (setupRenderers)
		{
			this.method_1();
		}
	}

	// Token: 0x06005DC2 RID: 24002 RVA: 0x003F659C File Offset: 0x003F479C
	public void Dispose()
	{
		foreach (UnityEngine.Object obj in this.List_1)
		{
			UnityEngine.Object.DestroyImmediate(obj);
		}
		this.List_1.Clear();
		this.List_1 = null;
		this.Int_0 = null;
	}

	// Token: 0x06005DC3 RID: 24003 RVA: 0x003F6608 File Offset: 0x003F4808
	public void method_0()
	{
		Color32[] colors = PerfectCullingColorTable.Instance.Colors;
		for (int i = 0; i < this.Color32_0.Length; i++)
		{
			byte r = colors[i].r;
			byte g = colors[i].g;
			byte b = colors[i].b;
			int num = (int)b * 256 * 256 + (int)g * 256 + (int)r;
			this.Color32_0[i] = new Color32(r, g, b, byte.MaxValue);
			this.Int_0[num] = i;
		}
	}

	// Token: 0x06005DC4 RID: 24004 RVA: 0x003F669C File Offset: 0x003F489C
	public void method_1()
	{
		GClass1217.Class827 @class = new GClass1217.Class827();
		@class.gclass1217_0 = this;
		@class.propBlock = new MaterialPropertyBlock();
		@class.allRenderers = new HashSet<Renderer>();
		@class.groupIndex = 0;
		while (@class.groupIndex < this.PerfectCullingBakeGroup_0.Length)
		{
			PerfectCullingBakeGroup perfectCullingBakeGroup = this.PerfectCullingBakeGroup_0[@class.groupIndex];
			Action<Renderer> actionForRenderer;
			if ((actionForRenderer = @class.action_0) == null)
			{
				actionForRenderer = (@class.action_0 = new Action<Renderer>(@class.method_0));
			}
			perfectCullingBakeGroup.ForeachRenderer(actionForRenderer);
			int groupIndex = @class.groupIndex + 1;
			@class.groupIndex = groupIndex;
		}
		if (this.List_0 == null)
		{
			return;
		}
		foreach (Renderer renderer in this.List_0)
		{
			if (!@class.allRenderers.Contains(renderer))
			{
				this.method_2(renderer, GClass1224.ClearColor, @class.propBlock);
			}
		}
	}

	// Token: 0x06005DC5 RID: 24005 RVA: 0x003F6794 File Offset: 0x003F4994
	public void method_2(Renderer renderer, Color col, MaterialPropertyBlock propBlock)
	{
		Material[] sharedMaterials = renderer.sharedMaterials;
		renderer.enabled = true;
		renderer.shadowCastingMode = ShadowCastingMode.Off;
		renderer.receiveShadows = false;
		renderer.lightProbeUsage = LightProbeUsage.Off;
		renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
		renderer.motionVectorGenerationMode = MotionVectorGenerationMode.Camera;
		renderer.allowOcclusionWhenDynamic = false;
		renderer.lightmapIndex = -1;
		renderer.realtimeLightmapIndex = -1;
		if (!Application.isPlaying)
		{
			renderer.gameObject.layer = 30;
		}
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			bool flag = GClass1228.IsMaterialTransparent(sharedMaterials[i]);
			sharedMaterials[i] = this.Material_0;
			col.a = (float)(flag ? 128 : 0);
			renderer.name += string.Format(", Color: {0}", col);
			propBlock.SetColor(this.Int_1, col);
			renderer.SetPropertyBlock(propBlock, i);
		}
		renderer.sharedMaterials = sharedMaterials;
	}

	// Token: 0x04005324 RID: 21284
	[NonSerialized]
	public PerfectCullingBakeGroup[] PerfectCullingBakeGroup_0;

	// Token: 0x04005325 RID: 21285
	[NonSerialized]
	public List<Renderer> List_0;

	// Token: 0x04005326 RID: 21286
	[NonSerialized]
	public Color32[] Color32_0;

	// Token: 0x04005327 RID: 21287
	[NonSerialized]
	public int[] Int_0;

	// Token: 0x04005328 RID: 21288
	[NonSerialized]
	public int Int_1 = Shader.PropertyToID("_Color");

	// Token: 0x04005329 RID: 21289
	[NonSerialized]
	public Material Material_0;

	// Token: 0x0400532A RID: 21290
	[NonSerialized]
	public List<UnityEngine.Object> List_1 = new List<UnityEngine.Object>();

	// Token: 0x020026E2 RID: 9954
	[CompilerGenerated]
	public class Class827
	{
		// Token: 0x06011ADC RID: 72412 RVA: 0x00237EEF File Offset: 0x002360EF
		public void method_0(Renderer renderer)
		{
			this.allRenderers.Add(renderer);
			this.gclass1217_0.method_2(renderer, this.gclass1217_0.Color32_0[this.groupIndex], this.propBlock);
		}

		// Token: 0x0400E274 RID: 57972
		public HashSet<Renderer> allRenderers;

		// Token: 0x0400E275 RID: 57973
		public GClass1217 gclass1217_0;

		// Token: 0x0400E276 RID: 57974
		public MaterialPropertyBlock propBlock;

		// Token: 0x0400E277 RID: 57975
		public int groupIndex;

		// Token: 0x0400E278 RID: 57976
		public Action<Renderer> action_0;
	}
}
