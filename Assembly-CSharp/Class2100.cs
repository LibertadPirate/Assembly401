using System;
using System.Collections.Generic;
using EFT.Impostors;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200154D RID: 5453
public class Class2100 : Class2098.Interface17, IDisposable
{
	// Token: 0x17001A49 RID: 6729
	// (get) Token: 0x0600AD08 RID: 44296 RVA: 0x001EAF04 File Offset: 0x001E9104
	public int[] Ids
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17001A4A RID: 6730
	// (get) Token: 0x0600AD09 RID: 44297 RVA: 0x001EAF0C File Offset: 0x001E910C
	public IReadOnlyList<AmplifyImpostorsArrayElement> Impostors
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x17001A4B RID: 6731
	// (get) Token: 0x0600AD0A RID: 44298 RVA: 0x001EAF14 File Offset: 0x001E9114
	public ComputeShader CullingShader
	{
		get
		{
			return this.AmplifyImpostorsArray_0.CullingShader;
		}
	}

	// Token: 0x17001A4C RID: 6732
	// (get) Token: 0x0600AD0B RID: 44299 RVA: 0x001EAF21 File Offset: 0x001E9121
	public Mesh Mesh
	{
		get
		{
			return this.AmplifyImpostorsArray_0.Mesh;
		}
	}

	// Token: 0x0600AD0C RID: 44300 RVA: 0x001EAF2E File Offset: 0x001E912E
	public List<ImpostorBounds> GetBounds()
	{
		return this.List_6;
	}

	// Token: 0x17001A4D RID: 6733
	// (get) Token: 0x0600AD0D RID: 44301 RVA: 0x001EAF36 File Offset: 0x001E9136
	public ImpostorBounds[] Bounds
	{
		get
		{
			return this.AmplifyImpostorsArray_0.Bounds;
		}
	}

	// Token: 0x17001A4E RID: 6734
	// (get) Token: 0x0600AD0E RID: 44302 RVA: 0x001EAF43 File Offset: 0x001E9143
	public IDictionary<GStruct303, uint> Winds
	{
		get
		{
			return this.Dictionary_0;
		}
	}

	// Token: 0x17001A4F RID: 6735
	// (get) Token: 0x0600AD0F RID: 44303 RVA: 0x001EAF4B File Offset: 0x001E914B
	public Material Material
	{
		get
		{
			return this.Class2105_0.Material;
		}
	}

	// Token: 0x17001A50 RID: 6736
	// (get) Token: 0x0600AD10 RID: 44304 RVA: 0x001EAF58 File Offset: 0x001E9158
	public ComputeBuffer LocalToWorldMatrixBuffer
	{
		get
		{
			return this.ComputeBuffer_0;
		}
	}

	// Token: 0x17001A51 RID: 6737
	// (get) Token: 0x0600AD11 RID: 44305 RVA: 0x001EAF60 File Offset: 0x001E9160
	public ComputeBuffer WorldToLocalMatrixBuffer
	{
		get
		{
			return this.ComputeBuffer_1;
		}
	}

	// Token: 0x17001A52 RID: 6738
	// (get) Token: 0x0600AD12 RID: 44306 RVA: 0x001EAF68 File Offset: 0x001E9168
	public ComputeBuffer PropBlockBuffer
	{
		get
		{
			return this.ComputeBuffer_2;
		}
	}

	// Token: 0x17001A53 RID: 6739
	// (get) Token: 0x0600AD13 RID: 44307 RVA: 0x001EAF70 File Offset: 0x001E9170
	public ComputeBuffer ImpostorsVertexBuffer
	{
		get
		{
			return this.ComputeBuffer_3;
		}
	}

	// Token: 0x17001A54 RID: 6740
	// (get) Token: 0x0600AD14 RID: 44308 RVA: 0x001EAF78 File Offset: 0x001E9178
	public ComputeBuffer ImpostorsWindBuffer
	{
		get
		{
			return this.ComputeBuffer_4;
		}
	}

	// Token: 0x0600AD15 RID: 44309 RVA: 0x00505AB4 File Offset: 0x00503CB4
	public Class2100()
	{
		this.Class2105_0 = new Class2105();
	}

	// Token: 0x0600AD16 RID: 44310 RVA: 0x001EAF80 File Offset: 0x001E9180
	public void Dispose()
	{
		this.method_0();
		this.Class2105_0.Dispose();
	}

	// Token: 0x0600AD17 RID: 44311 RVA: 0x00505B3C File Offset: 0x00503D3C
	public void method_0()
	{
		this.Int_0 = null;
		this.AmplifyImpostorsArray_0 = null;
		this.Class2105_0.ImpostorsArray = null;
		this.List_0.Clear();
		this.Interface15_0 = null;
		foreach (Interface14 @interface in this.Gclass818_0.GetValuesEnumerator())
		{
			@interface.Dispose();
		}
		this.Gclass818_0.Clear();
		Class494.smethod_1(ref this.ComputeBuffer_0);
		Class494.smethod_1(ref this.ComputeBuffer_1);
		Class494.smethod_1(ref this.ComputeBuffer_2);
		Class494.smethod_1(ref this.ComputeBuffer_3);
		Class494.smethod_1(ref this.ComputeBuffer_4);
	}

	// Token: 0x17001A55 RID: 6741
	// (get) Token: 0x0600AD18 RID: 44312 RVA: 0x001EAF93 File Offset: 0x001E9193
	public int ImpostorsToRenderCount
	{
		get
		{
			List<AmplifyImpostorsArrayElement> list_ = this.List_0;
			if (list_ == null)
			{
				return 0;
			}
			return list_.Count;
		}
	}

	// Token: 0x0600AD19 RID: 44313 RVA: 0x00505C04 File Offset: 0x00503E04
	public void EnablesChanged()
	{
		for (int i = 0; i < this.Gclass818_0.Count; i++)
		{
			Interface15 @interface = this.Gclass818_0.GetByIndex(i) as Interface15;
			if (@interface != null)
			{
				@interface.EnablesChanged();
			}
		}
	}

	// Token: 0x0600AD1A RID: 44314 RVA: 0x00505C44 File Offset: 0x00503E44
	public void Update(AmplifyImpostorsArray impostorsArray, IReadOnlyList<Class2101> groups, int firstMipLevel, EImpostorsShadowMode shadowMode)
	{
		this.EimpostorsShadowMode_0 = shadowMode;
		this.AmplifyImpostorsArray_0 = impostorsArray;
		this.Class2105_0.ImpostorsArray = impostorsArray;
		bool updated = this.method_1(groups);
		this.Update(groups, firstMipLevel);
		this.method_5();
		this.method_4();
		for (int i = 0; i < this.Gclass818_0.Count; i++)
		{
			Interface15 @interface = this.Gclass818_0.GetByIndex(i) as Interface15;
			if (@interface != null)
			{
				@interface.Refresh();
			}
		}
		if (firstMipLevel == 0)
		{
			this.Class2105_0.GenerateMaterialQualityHigh(updated, this.Int_0);
			return;
		}
		if (firstMipLevel != 1)
		{
			this.Class2105_0.GenerateMaterialQualityLow(updated);
			return;
		}
		this.Class2105_0.GenerateMaterialQualityMedium(updated);
	}

	// Token: 0x0600AD1B RID: 44315 RVA: 0x00505CEC File Offset: 0x00503EEC
	public bool method_1(IReadOnlyList<Class2101> groups)
	{
		int length = this.AmplifyImpostorsArray_0.Length;
		bool result;
		if (result = (this.Int_0 == null || this.Int_0.Length != length))
		{
			this.method_2(length, groups);
		}
		else
		{
			result = this.method_3(groups);
		}
		return result;
	}

	// Token: 0x0600AD1C RID: 44316 RVA: 0x00505D38 File Offset: 0x00503F38
	public void method_2(int length, IReadOnlyList<Class2101> groups)
	{
		this.Int_0 = new int[length];
		for (int i = 0; i < this.Int_0.Length; i++)
		{
			this.Int_0[i] = -1;
		}
		for (int j = 0; j < groups.Count; j++)
		{
			Class2101 @class = groups[j];
			this.Int_0[(int)@class.UInt32_0] = j;
		}
	}

	// Token: 0x0600AD1D RID: 44317 RVA: 0x00505D94 File Offset: 0x00503F94
	public bool method_3(IReadOnlyList<Class2101> groups)
	{
		bool result = false;
		int num = 0;
		uint num2 = groups[0].UInt32_0;
		for (int i = 0; i < this.Int_0.Length; i++)
		{
			if ((long)i < (long)((ulong)num2))
			{
				if (this.Int_0[i] != -1)
				{
					this.Int_0[i] = -1;
					result = true;
				}
			}
			else
			{
				if (this.Int_0[i] != num)
				{
					this.Int_0[i] = num;
					result = true;
				}
				num++;
				num2 = ((num < groups.Count) ? groups[num].UInt32_0 : ((uint)this.Int_0.Length));
			}
		}
		return result;
	}

	// Token: 0x0600AD1E RID: 44318 RVA: 0x00505E20 File Offset: 0x00504020
	public void Update(IReadOnlyList<Class2101> groups, int firstMipLevel)
	{
		this.List_0.Clear();
		this.List_4.Clear();
		this.List_5.Clear();
		this.List_6.Clear();
		for (int i = 0; i < groups.Count; i++)
		{
			Class2101 @class = groups[i];
			uint uint32_ = @class.UInt32_0;
			this.List_0.AddRange(@class.List_0);
			uint num = uint32_ * 8U;
			for (int j = 0; j < 8; j++)
			{
				ImpostorVertex item = this.AmplifyImpostorsArray_0.Vertices[(int)(checked((IntPtr)(unchecked((ulong)num + (ulong)((long)j)))))];
				this.List_4.Add(item);
			}
			ImpostorPropBlock item2 = this.AmplifyImpostorsArray_0.ImpostorPropBlocks[(int)uint32_];
			item2._Index = (uint)((firstMipLevel == 0) ? i : ((int)uint32_));
			this.List_5.Add(item2);
			ImpostorBounds item3 = this.AmplifyImpostorsArray_0.Bounds[(int)uint32_];
			this.List_6.Add(item3);
		}
		Class494.smethod_0(ref this.ComputeBuffer_3, this.List_4.Count, ImpostorVertex.Stride, ComputeBufferType.Default);
		this.ComputeBuffer_3.SetData<ImpostorVertex>(this.List_4);
		Class494.smethod_0(ref this.ComputeBuffer_2, this.List_5.Count, ImpostorPropBlock.Stride, ComputeBufferType.Default);
		this.ComputeBuffer_2.SetData<ImpostorPropBlock>(this.List_5);
	}

	// Token: 0x0600AD1F RID: 44319 RVA: 0x00505F74 File Offset: 0x00504174
	public void method_4()
	{
		this.Dictionary_0.Clear();
		this.List_1.Clear();
		for (int i = 0; i < this.List_0.Count; i++)
		{
			GStruct303 impostorWind = this.List_0[i].ImpostorWind;
			if (!this.Dictionary_0.ContainsKey(impostorWind))
			{
				uint count = (uint)this.List_1.Count;
				this.List_1.Add(impostorWind);
				this.Dictionary_0[impostorWind] = count;
			}
		}
		Class494.smethod_0(ref this.ComputeBuffer_4, this.List_1.Count, GStruct303.Stride, ComputeBufferType.Default);
		this.ComputeBuffer_4.SetData<GStruct303>(this.List_1);
	}

	// Token: 0x0600AD20 RID: 44320 RVA: 0x00506020 File Offset: 0x00504220
	public void method_5()
	{
		this.List_3.Clear();
		this.List_2.Clear();
		for (int i = 0; i < this.List_0.Count; i++)
		{
			AmplifyImpostorsArrayElement amplifyImpostorsArrayElement = this.List_0[i];
			this.List_3.Add(amplifyImpostorsArrayElement.transform.localToWorldMatrix);
			this.List_2.Add(amplifyImpostorsArrayElement.transform.worldToLocalMatrix);
		}
		Class494.smethod_0(ref this.ComputeBuffer_0, this.List_3.Count, 64, ComputeBufferType.Default);
		this.ComputeBuffer_0.SetData<Matrix4x4>(this.List_3);
		Class494.smethod_0(ref this.ComputeBuffer_1, this.List_2.Count, 64, ComputeBufferType.Default);
		this.ComputeBuffer_1.SetData<Matrix4x4>(this.List_2);
	}

	// Token: 0x0600AD21 RID: 44321 RVA: 0x005060E8 File Offset: 0x005042E8
	public void method_6(Camera currentCamera, CommandBuffer shadowCommandBuffer, uint impostorsPerFrame, out int impostorsRest)
	{
		impostorsRest = 0;
		if (this.Class2105_0.Material == null)
		{
			return;
		}
		if (this.EimpostorsShadowMode_0 != EImpostorsShadowMode.DistantShadow)
		{
			return;
		}
		if (this.Interface15_0 != null && this.Interface15_0.Camera == currentCamera)
		{
			this.Interface15_0.DrawDistantShadow(shadowCommandBuffer, impostorsPerFrame, out impostorsRest);
			return;
		}
		Interface14 @interface;
		if (this.Gclass818_0.TryGetByKey(currentCamera, out @interface))
		{
			Interface15 interface2 = @interface as Interface15;
			if (interface2 != null)
			{
				interface2.DrawDistantShadow(shadowCommandBuffer, impostorsPerFrame, out impostorsRest);
			}
		}
	}

	// Token: 0x0600AD22 RID: 44322 RVA: 0x00506160 File Offset: 0x00504360
	public void OnPreCull(Camera currentCamera)
	{
		if (this.Interface15_0 != null && currentCamera == this.Interface15_0.Camera)
		{
			this.Interface15_0.OnPreCull();
			return;
		}
		Interface14 @interface;
		if (!this.Gclass818_0.TryGetByKey(currentCamera, out @interface))
		{
			@interface = this.method_7(currentCamera);
		}
		if (@interface != null)
		{
			@interface.OnPreCull();
		}
	}

	// Token: 0x0600AD23 RID: 44323 RVA: 0x005061B0 File Offset: 0x005043B0
	public Interface14 method_7(Camera currentCamera)
	{
		if (this.List_0.Count == 0)
		{
			return null;
		}
		Interface14 @interface;
		if (currentCamera.CompareTag("MainCamera"))
		{
			this.Interface15_0 = new Class2098(this, currentCamera);
			this.Interface15_0.Refresh();
			@interface = this.Interface15_0;
		}
		else if (currentCamera.CompareTag("OpticCamera"))
		{
			if (this.Interface15_0 == null)
			{
				return null;
			}
			@interface = new Class2099(currentCamera, this.Interface15_0);
		}
		else
		{
			if (currentCamera.name != "SceneCamera")
			{
				return null;
			}
			Class2098 @class = new Class2098(this, currentCamera);
			@class.Refresh();
			@interface = @class;
		}
		this.Gclass818_0.Add(currentCamera, @interface);
		return @interface;
	}

	// Token: 0x04008B68 RID: 35688
	[NonSerialized]
	public const string String_0 = "SceneCamera";

	// Token: 0x04008B69 RID: 35689
	[NonSerialized]
	public const string String_1 = "OpticCamera";

	// Token: 0x04008B6A RID: 35690
	[NonSerialized]
	public const string String_2 = "MainCamera";

	// Token: 0x04008B6B RID: 35691
	[NonSerialized]
	public const string String_3 = "Untagged";

	// Token: 0x04008B6C RID: 35692
	[NonSerialized]
	public const string String_4 = "Preview Scene Camera";

	// Token: 0x04008B6D RID: 35693
	[NonSerialized]
	public Class2105 Class2105_0;

	// Token: 0x04008B6E RID: 35694
	[NonSerialized]
	public List<AmplifyImpostorsArrayElement> List_0 = new List<AmplifyImpostorsArrayElement>();

	// Token: 0x04008B6F RID: 35695
	[NonSerialized]
	public Dictionary<GStruct303, uint> Dictionary_0 = new Dictionary<GStruct303, uint>(new GClass2599());

	// Token: 0x04008B70 RID: 35696
	[NonSerialized]
	public List<GStruct303> List_1 = new List<GStruct303>();

	// Token: 0x04008B71 RID: 35697
	[NonSerialized]
	public List<Matrix4x4> List_2 = new List<Matrix4x4>();

	// Token: 0x04008B72 RID: 35698
	[NonSerialized]
	public List<Matrix4x4> List_3 = new List<Matrix4x4>();

	// Token: 0x04008B73 RID: 35699
	[NonSerialized]
	public List<ImpostorVertex> List_4 = new List<ImpostorVertex>();

	// Token: 0x04008B74 RID: 35700
	[NonSerialized]
	public List<ImpostorPropBlock> List_5 = new List<ImpostorPropBlock>();

	// Token: 0x04008B75 RID: 35701
	[NonSerialized]
	public List<ImpostorBounds> List_6 = new List<ImpostorBounds>();

	// Token: 0x04008B76 RID: 35702
	[NonSerialized]
	public GClass818<Camera, Interface14> Gclass818_0 = new GClass818<Camera, Interface14>(0);

	// Token: 0x04008B77 RID: 35703
	[NonSerialized]
	public Interface15 Interface15_0;

	// Token: 0x04008B78 RID: 35704
	[NonSerialized]
	public int[] Int_0;

	// Token: 0x04008B79 RID: 35705
	[NonSerialized]
	public AmplifyImpostorsArray AmplifyImpostorsArray_0;

	// Token: 0x04008B7A RID: 35706
	[NonSerialized]
	public EImpostorsShadowMode EimpostorsShadowMode_0;

	// Token: 0x04008B7B RID: 35707
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_0;

	// Token: 0x04008B7C RID: 35708
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_1;

	// Token: 0x04008B7D RID: 35709
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_2;

	// Token: 0x04008B7E RID: 35710
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_3;

	// Token: 0x04008B7F RID: 35711
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_4;
}
