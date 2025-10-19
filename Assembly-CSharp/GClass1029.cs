using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using MultiFlare;
using Unity.Jobs;
using UnityEngine;

// Token: 0x020009AF RID: 2479
public class GClass1029 : GInterface59
{
	// Token: 0x17000BDB RID: 3035
	// (get) Token: 0x0600512E RID: 20782 RVA: 0x001AE25B File Offset: 0x001AC45B
	// (set) Token: 0x0600512F RID: 20783 RVA: 0x001AE263 File Offset: 0x001AC463
	public bool IsRendering { get; set; }

	// Token: 0x06005130 RID: 20784 RVA: 0x001AE26C File Offset: 0x001AC46C
	public IEnumerable<Camera> GetCameras()
	{
		return this.HashSet_0.Select(new Func<GClass1025, Camera>(GClass1029.Class716.class716_0.method_0));
	}

	// Token: 0x06005131 RID: 20785 RVA: 0x001AE298 File Offset: 0x001AC498
	public IEnumerable<GInterface58> GetBatches()
	{
		return this.Gclass1024_0;
	}

	// Token: 0x17000BDC RID: 3036
	// (get) Token: 0x06005132 RID: 20786 RVA: 0x001AE2A0 File Offset: 0x001AC4A0
	// (set) Token: 0x06005133 RID: 20787 RVA: 0x001AE2AC File Offset: 0x001AC4AC
	public bool IsDebugModeEnabled
	{
		get
		{
			return Shader.IsKeywordEnabled("OVERDRAW_MODE");
		}
		set
		{
			if (value)
			{
				Shader.EnableKeyword("OVERDRAW_MODE");
				return;
			}
			Shader.DisableKeyword("OVERDRAW_MODE");
		}
	}

	// Token: 0x06005134 RID: 20788 RVA: 0x001AE2C6 File Offset: 0x001AC4C6
	public GClass1029(GClass1030 lightStorage)
	{
		this.Gclass1030_0 = lightStorage;
		this.Gclass1024_0 = new GClass1024();
	}

	// Token: 0x06005135 RID: 20789 RVA: 0x001AE2EB File Offset: 0x001AC4EB
	public void RegisterBatch(FlareType flareType, GClass1027 batch)
	{
		this.Gclass1024_0.Register(flareType, batch);
	}

	// Token: 0x06005136 RID: 20790 RVA: 0x003CAD28 File Offset: 0x003C8F28
	public void AddFlare(int lightIndex, FlareLight flareLight)
	{
		for (int i = 0; i < flareLight.Flares.Count; i++)
		{
			MultiFlare.Flare flare = flareLight.Flares[i];
			this.Gclass1024_0[flare.FlareType].Add(lightIndex, flare);
		}
	}

	// Token: 0x06005137 RID: 20791 RVA: 0x003CAD70 File Offset: 0x003C8F70
	public void RemoveFlare(int lightIndex, int replacedIndex)
	{
		foreach (GClass1027 gclass in this.Gclass1024_0)
		{
			gclass.Remove(lightIndex, replacedIndex);
		}
	}

	// Token: 0x06005138 RID: 20792 RVA: 0x003CADC0 File Offset: 0x003C8FC0
	public void Dispose()
	{
		foreach (GClass1025 gclass in this.HashSet_0)
		{
			gclass.Dispose();
		}
		foreach (GClass1027 gclass2 in this.Gclass1024_0)
		{
			gclass2.Dispose();
		}
		this.HashSet_0.Clear();
		this.Gclass1024_0.Clear();
	}

	// Token: 0x06005139 RID: 20793 RVA: 0x001AE2FA File Offset: 0x001AC4FA
	public void AddCamera(GClass1025 camera)
	{
		this.HashSet_0.Add(camera);
	}

	// Token: 0x0600513A RID: 20794 RVA: 0x003CAE64 File Offset: 0x003C9064
	public void RemoveCamera(Camera camera)
	{
		GClass1029.Class717 @class = new GClass1029.Class717();
		@class.camera = camera;
		GClass1025 gclass = this.HashSet_0.FirstOrDefault(new Func<GClass1025, bool>(@class.method_0));
		if (gclass == null)
		{
			return;
		}
		gclass.Dispose();
		this.HashSet_0.Remove(gclass);
	}

	// Token: 0x0600513B RID: 20795 RVA: 0x003CAEB0 File Offset: 0x003C90B0
	public void StartRendering()
	{
		foreach (GClass1025 gclass in this.HashSet_0)
		{
			gclass.StartRendering();
		}
		JobHandle dependsOn = this.Gclass1030_0.UpdatePositions();
		for (int i = 0; i < this.Gclass1024_0.DefaultBatches.Count; i++)
		{
			this.Gclass1024_0.DefaultBatches[i].Schedule(dependsOn);
		}
		JobHandle.ScheduleBatchedJobs();
		this.IsRendering = true;
	}

	// Token: 0x0600513C RID: 20796 RVA: 0x003CAF4C File Offset: 0x003C914C
	public void CompleteRendering()
	{
		for (int i = 0; i < this.Gclass1024_0.DefaultBatches.Count; i++)
		{
			this.Gclass1024_0.DefaultBatches[i].Complete();
		}
		this.method_0(this.Gclass1024_0.DefaultBatches);
		this.Gclass1030_0.DisposeIntermediateData();
		this.IsRendering = false;
	}

	// Token: 0x0600513D RID: 20797 RVA: 0x003CAFB0 File Offset: 0x003C91B0
	public void RenderInstantBatches()
	{
		JobHandle dependsOn = this.Gclass1030_0.UpdatePositions();
		for (int i = 0; i < this.Gclass1024_0.InstantBatches.Count; i++)
		{
			GClass1027 gclass = this.Gclass1024_0.InstantBatches[i];
			gclass.Schedule(dependsOn);
			gclass.Complete();
		}
		this.method_0(this.Gclass1024_0.InstantBatches);
		this.Gclass1030_0.DisposeIntermediateData();
	}

	// Token: 0x0600513E RID: 20798 RVA: 0x003CB020 File Offset: 0x003C9220
	public void method_0(IReadOnlyList<GClass1027> batches)
	{
		for (int i = 0; i < batches.Count; i++)
		{
			foreach (GClass1025 gclass in this.HashSet_0)
			{
				gclass.ApplyRenderCommands(batches[i]);
			}
		}
	}

	// Token: 0x040047D4 RID: 18388
	[NonSerialized]
	public const string String_0 = "OVERDRAW_MODE";

	// Token: 0x040047D5 RID: 18389
	[NonSerialized]
	public HashSet<GClass1025> HashSet_0 = new HashSet<GClass1025>();

	// Token: 0x040047D6 RID: 18390
	[NonSerialized]
	public GClass1024 Gclass1024_0;

	// Token: 0x040047D7 RID: 18391
	[NonSerialized]
	public GClass1030 Gclass1030_0;

	// Token: 0x040047D8 RID: 18392
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0200260C RID: 9740
	[CompilerGenerated]
	[Serializable]
	public class Class716
	{
		// Token: 0x0601188C RID: 71820 RVA: 0x0023674D File Offset: 0x0023494D
		public Camera method_0(GClass1025 renderer)
		{
			return renderer.Camera;
		}

		// Token: 0x0400DF24 RID: 57124
		public static readonly GClass1029.Class716 class716_0 = new GClass1029.Class716();

		// Token: 0x0400DF25 RID: 57125
		public static Func<GClass1025, Camera> func_0;
	}

	// Token: 0x0200260D RID: 9741
	[CompilerGenerated]
	public class Class717
	{
		// Token: 0x0601188E RID: 71822 RVA: 0x0023675D File Offset: 0x0023495D
		public bool method_0(GClass1025 cameraRenderer)
		{
			return cameraRenderer.Camera == this.camera;
		}

		// Token: 0x0400DF26 RID: 57126
		public Camera camera;
	}
}
