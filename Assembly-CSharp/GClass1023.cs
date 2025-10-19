using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MultiFlare;
using UnityEngine;

// Token: 0x020009A7 RID: 2471
public class GClass1023
{
	// Token: 0x17000BCA RID: 3018
	// (get) Token: 0x060050F6 RID: 20726 RVA: 0x001ADE8B File Offset: 0x001AC08B
	public static GClass1023 Instance
	{
		get
		{
			GClass1023 result;
			if ((result = GClass1023.Gclass1023_0) == null)
			{
				result = (GClass1023.Gclass1023_0 = new GClass1023());
			}
			return result;
		}
	}

	// Token: 0x17000BCB RID: 3019
	// (get) Token: 0x060050F7 RID: 20727 RVA: 0x001ADEA1 File Offset: 0x001AC0A1
	// (set) Token: 0x060050F8 RID: 20728 RVA: 0x001ADEA9 File Offset: 0x001AC0A9
	public bool IsInitialized { get; set; }

	// Token: 0x17000BCC RID: 3020
	// (get) Token: 0x060050F9 RID: 20729 RVA: 0x001ADEB2 File Offset: 0x001AC0B2
	// (set) Token: 0x060050FA RID: 20730 RVA: 0x001ADEBA File Offset: 0x001AC0BA
	public bool IsRenderingEnabled { get; set; }

	// Token: 0x17000BCD RID: 3021
	// (get) Token: 0x060050FB RID: 20731 RVA: 0x001ADEC3 File Offset: 0x001AC0C3
	public GInterface59 FlareRenderer
	{
		get
		{
			return this.Gclass1029_0;
		}
	}

	// Token: 0x17000BCE RID: 3022
	// (get) Token: 0x060050FC RID: 20732 RVA: 0x001ADECB File Offset: 0x001AC0CB
	public GInterface60 LightStorage
	{
		get
		{
			return this.Gclass1030_0;
		}
	}

	// Token: 0x060050FE RID: 20734 RVA: 0x001ADEDB File Offset: 0x001AC0DB
	public void Initialize()
	{
		this.Dispose();
		this.Gclass1030_0 = new GClass1030();
		this.IsInitialized = true;
	}

	// Token: 0x060050FF RID: 20735 RVA: 0x003CA870 File Offset: 0x003C8A70
	public void SetupRenderer(FlareSettings settings)
	{
		if (!settings.IsPopulated)
		{
			return;
		}
		GClass1029 gclass1029_ = this.Gclass1029_0;
		if (gclass1029_ != null)
		{
			gclass1029_.Dispose();
		}
		this.Gclass1029_0 = new GClass1029(this.Gclass1030_0);
		this.Gclass1029_0.RegisterBatch(FlareType.Normal, new GClass1027(settings.Atlas, settings.NormalBatch, this.Gclass1030_0));
		this.Gclass1029_0.RegisterBatch(FlareType.Noise, new GClass1027(settings.Atlas, settings.ShitBatch, this.Gclass1030_0));
		this.Gclass1029_0.RegisterBatch(FlareType.FlashLight, new GClass1028(settings.Atlas, settings.FlareOverlapSettings, this.Gclass1030_0));
		foreach (ValueTuple<FlareLight, int> valueTuple in this.Gclass1030_0.GetAll())
		{
			this.Gclass1029_0.AddFlare(valueTuple.Item2, valueTuple.Item1);
		}
	}

	// Token: 0x06005100 RID: 20736 RVA: 0x001ADEF5 File Offset: 0x001AC0F5
	public void DisposeRenderer()
	{
		GClass1029 gclass1029_ = this.Gclass1029_0;
		if (gclass1029_ != null)
		{
			gclass1029_.Dispose();
		}
		this.Gclass1029_0 = null;
	}

	// Token: 0x06005101 RID: 20737 RVA: 0x001ADF0F File Offset: 0x001AC10F
	public void Dispose()
	{
		GClass1029 gclass1029_ = this.Gclass1029_0;
		if (gclass1029_ != null)
		{
			gclass1029_.Dispose();
		}
		GClass1030 gclass1030_ = this.Gclass1030_0;
		if (gclass1030_ != null)
		{
			gclass1030_.Dispose();
		}
		this.Gclass1029_0 = null;
		this.Gclass1030_0 = null;
		this.IsInitialized = false;
	}

	// Token: 0x06005102 RID: 20738 RVA: 0x003CA968 File Offset: 0x003C8B68
	public void AddLight(FlareLight flareLight)
	{
		if (!flareLight || this.Gclass1030_0.Contains(flareLight) || flareLight.Flares == null)
		{
			return;
		}
		GClass1029 gclass1029_ = this.Gclass1029_0;
		if (gclass1029_ != null && gclass1029_.IsRendering)
		{
			this.Gclass1029_0.CompleteRendering();
		}
		int lightIndex = this.Gclass1030_0.Add(flareLight);
		GClass1029 gclass1029_2 = this.Gclass1029_0;
		if (gclass1029_2 == null)
		{
			return;
		}
		gclass1029_2.AddFlare(lightIndex, flareLight);
	}

	// Token: 0x06005103 RID: 20739 RVA: 0x003CA9D0 File Offset: 0x003C8BD0
	public void RemoveLight(FlareLight flareLight)
	{
		if (!this.Gclass1030_0.Contains(flareLight))
		{
			return;
		}
		GClass1029 gclass1029_ = this.Gclass1029_0;
		if (gclass1029_ != null && gclass1029_.IsRendering)
		{
			this.Gclass1029_0.CompleteRendering();
		}
		int lightIndex;
		int replacedIndex;
		this.Gclass1030_0.Remove(flareLight, out lightIndex, out replacedIndex);
		GClass1029 gclass1029_2 = this.Gclass1029_0;
		if (gclass1029_2 == null)
		{
			return;
		}
		gclass1029_2.RemoveFlare(lightIndex, replacedIndex);
	}

	// Token: 0x06005104 RID: 20740 RVA: 0x001ADF48 File Offset: 0x001AC148
	public ref GStruct76 AccessLightData(FlareLight flareLight)
	{
		return this.Gclass1030_0.Get(flareLight);
	}

	// Token: 0x06005105 RID: 20741 RVA: 0x001ADF56 File Offset: 0x001AC156
	public void AddCamera(GClass1025 camera)
	{
		if (this.Gclass1029_0 == null)
		{
			return;
		}
		this.Gclass1029_0.AddCamera(camera);
	}

	// Token: 0x06005106 RID: 20742 RVA: 0x001ADF6D File Offset: 0x001AC16D
	public void RemoveCamera(Camera camera)
	{
		if (this.Gclass1029_0 == null)
		{
			return;
		}
		this.Gclass1029_0.RemoveCamera(camera);
	}

	// Token: 0x06005107 RID: 20743 RVA: 0x001ADF84 File Offset: 0x001AC184
	public void StartRendering()
	{
		if (!this.IsRenderingEnabled)
		{
			return;
		}
		GClass1029 gclass1029_ = this.Gclass1029_0;
		if (gclass1029_ == null)
		{
			return;
		}
		gclass1029_.StartRendering();
	}

	// Token: 0x06005108 RID: 20744 RVA: 0x001ADF9F File Offset: 0x001AC19F
	public void CompleteRendering()
	{
		if (!this.IsRenderingEnabled)
		{
			return;
		}
		GClass1029 gclass1029_ = this.Gclass1029_0;
		if (gclass1029_ == null)
		{
			return;
		}
		gclass1029_.CompleteRendering();
	}

	// Token: 0x06005109 RID: 20745 RVA: 0x001ADFBA File Offset: 0x001AC1BA
	public void RenderInstantBatches()
	{
		if (!this.IsRenderingEnabled)
		{
			return;
		}
		GClass1029 gclass1029_ = this.Gclass1029_0;
		if (gclass1029_ == null)
		{
			return;
		}
		gclass1029_.RenderInstantBatches();
	}

	// Token: 0x0600510A RID: 20746 RVA: 0x001ADFD5 File Offset: 0x001AC1D5
	[Conditional("DEBUG")]
	public void RenderNow()
	{
		if (this.Gclass1029_0 != null && !Application.isPlaying && this.IsRenderingEnabled)
		{
			this.Gclass1029_0.StartRendering();
			this.Gclass1029_0.CompleteRendering();
			this.Gclass1029_0.RenderInstantBatches();
			return;
		}
	}

	// Token: 0x040047A8 RID: 18344
	[NonSerialized]
	public static GClass1023 Gclass1023_0;

	// Token: 0x040047A9 RID: 18345
	[NonSerialized]
	public GClass1030 Gclass1030_0;

	// Token: 0x040047AA RID: 18346
	[NonSerialized]
	public GClass1029 Gclass1029_0;

	// Token: 0x040047AB RID: 18347
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040047AC RID: 18348
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;
}
