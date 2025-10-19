using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200087B RID: 2171
public class GClass968
{
	// Token: 0x17000AA1 RID: 2721
	// (get) Token: 0x06004631 RID: 17969 RVA: 0x001A661D File Offset: 0x001A481D
	public ComputeBuffer ArgsBuffer
	{
		get
		{
			return this.ComputeBuffer_0;
		}
	}

	// Token: 0x17000AA2 RID: 2722
	// (get) Token: 0x06004632 RID: 17970 RVA: 0x001A6625 File Offset: 0x001A4825
	public Material Material
	{
		get
		{
			return this.Material_0;
		}
	}

	// Token: 0x17000AA3 RID: 2723
	// (get) Token: 0x06004633 RID: 17971 RVA: 0x001A662D File Offset: 0x001A482D
	// (set) Token: 0x06004634 RID: 17972 RVA: 0x001A6635 File Offset: 0x001A4835
	public CommandBuffer CommandBuffer { get; set; }

	// Token: 0x17000AA4 RID: 2724
	// (get) Token: 0x06004635 RID: 17973 RVA: 0x001A663E File Offset: 0x001A483E
	// (set) Token: 0x06004636 RID: 17974 RVA: 0x001A6646 File Offset: 0x001A4846
	public Bounds Bounds { get; set; }

	// Token: 0x17000AA5 RID: 2725
	// (get) Token: 0x06004637 RID: 17975 RVA: 0x001A664F File Offset: 0x001A484F
	public int Count
	{
		get
		{
			return this.Int_3;
		}
	}

	// Token: 0x17000AA6 RID: 2726
	// (get) Token: 0x06004638 RID: 17976 RVA: 0x001A6657 File Offset: 0x001A4857
	public int StartIndex
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17000AA7 RID: 2727
	// (get) Token: 0x06004639 RID: 17977 RVA: 0x001A665F File Offset: 0x001A485F
	public ComputeBuffer LocalToWorldMatrixBuffer
	{
		get
		{
			return GClass968.ComputeBuffer_1;
		}
	}

	// Token: 0x17000AA8 RID: 2728
	// (get) Token: 0x0600463A RID: 17978 RVA: 0x001A6666 File Offset: 0x001A4866
	public ComputeBuffer WorldToLocalMatrixBuffer
	{
		get
		{
			return GClass968.ComputeBuffer_2;
		}
	}

	// Token: 0x17000AA9 RID: 2729
	// (get) Token: 0x0600463B RID: 17979 RVA: 0x001A666D File Offset: 0x001A486D
	public ComputeBuffer UVStartEndBuffer
	{
		get
		{
			return GClass968.ComputeBuffer_3;
		}
	}

	// Token: 0x17000AAA RID: 2730
	// (get) Token: 0x0600463C RID: 17980 RVA: 0x001A6674 File Offset: 0x001A4874
	public ComputeBuffer NormalEdgeClipAndFadeoffBuffer
	{
		get
		{
			return GClass968.ComputeBuffer_4;
		}
	}

	// Token: 0x17000AAB RID: 2731
	// (get) Token: 0x0600463D RID: 17981 RVA: 0x001A667B File Offset: 0x001A487B
	public ComputeBuffer TintBuffer
	{
		get
		{
			return GClass968.ComputeBuffer_5;
		}
	}

	// Token: 0x0600463E RID: 17982 RVA: 0x00387DA4 File Offset: 0x00385FA4
	public static void InitGlobalBuffers(int decalsCount)
	{
		if (decalsCount == 0)
		{
			return;
		}
		GClass968.smethod_0<Matrix4x4>(ref GClass968.ComputeBuffer_1, decalsCount);
		GClass968.smethod_0<Matrix4x4>(ref GClass968.ComputeBuffer_2, decalsCount);
		GClass968.smethod_0<Vector4>(ref GClass968.ComputeBuffer_3, decalsCount);
		GClass968.smethod_0<Vector4>(ref GClass968.ComputeBuffer_4, decalsCount);
		GClass968.smethod_0<Vector4>(ref GClass968.ComputeBuffer_5, decalsCount);
		GClass968.smethod_0<int>(ref GClass968.ComputeBuffer_6, decalsCount);
		GClass968.smethod_0<Color>(ref GClass968.ComputeBuffer_7, decalsCount);
		GClass968.smethod_0<Color>(ref GClass968.ComputeBuffer_8, decalsCount);
		GClass968.smethod_0<float>(ref GClass968.ComputeBuffer_9, decalsCount);
		GClass968.smethod_0<Color>(ref GClass968.ComputeBuffer_10, decalsCount);
		GClass968.smethod_0<float>(ref GClass968.ComputeBuffer_11, decalsCount);
		GClass968.smethod_0<float>(ref GClass968.ComputeBuffer_12, decalsCount);
		GClass968.smethod_0<Vector4>(ref GClass968.ComputeBuffer_13, decalsCount);
	}

	// Token: 0x0600463F RID: 17983 RVA: 0x001A6682 File Offset: 0x001A4882
	public void InitInstance(Material material, bool isMaterialInstance, int decalsCount, Mesh mesh)
	{
		this.Material_0 = material;
		this.Bool_0 = isMaterialInstance;
		if (decalsCount == 0)
		{
			return;
		}
		this.Int_3 = decalsCount;
		this.method_0(decalsCount, mesh);
	}

	// Token: 0x06004640 RID: 17984 RVA: 0x001A66A6 File Offset: 0x001A48A6
	public void SetStartIndex(int startIndex)
	{
		this.Int_0 = startIndex;
	}

	// Token: 0x06004641 RID: 17985 RVA: 0x00387E44 File Offset: 0x00386044
	public void method_0(int decalsCount, Mesh mesh)
	{
		this.Uint_0[0] = mesh.GetIndexCount(0);
		this.Uint_0[1] = (uint)decalsCount;
		this.Uint_0[2] = mesh.GetIndexStart(0);
		this.Uint_0[3] = mesh.GetBaseVertex(0);
		this.Uint_0[4] = 0U;
		if (this.ComputeBuffer_0 == null)
		{
			this.ComputeBuffer_0 = new ComputeBuffer(1, this.Uint_0.Length * 4, ComputeBufferType.DrawIndirect);
		}
		this.ComputeBuffer_0.SetData(this.Uint_0);
	}

	// Token: 0x06004642 RID: 17986 RVA: 0x001A66AF File Offset: 0x001A48AF
	public static void smethod_0<[Attribute1] T>(ref ComputeBuffer computeBuffer, int decalsCount) where T : struct, ValueType
	{
		if (computeBuffer != null)
		{
			computeBuffer.Release();
		}
		computeBuffer = new ComputeBuffer(decalsCount, sizeof(T));
	}

	// Token: 0x06004643 RID: 17987 RVA: 0x00387EC4 File Offset: 0x003860C4
	public void UpdateBuffers(List<StaticDeferredDecal> decals, Mesh mesh, Bounds bounds)
	{
		if (decals.Count == 0)
		{
			return;
		}
		this.method_3(decals.Count, mesh);
		this.method_4(decals);
		this.method_5(decals);
		this.method_6(decals);
		this.method_7(decals);
		this.method_8(decals);
		if (this.CommandBuffer != null)
		{
			this.CommandBuffer.Dispose();
		}
		this.CommandBuffer = new CommandBuffer();
		this.CommandBuffer.name = "StaticDeferredDecalInstanceCB";
		this.Bounds = bounds;
		if (this.method_9(decals))
		{
			Texture2D texture2D = this.Material_0.mainTexture as Texture2D;
			if (texture2D.format != TextureFormat.DXT1Crunched)
			{
				if (texture2D.format != TextureFormat.DXT5Crunched)
				{
					this.method_1(ref this.Texture2DArray_0, this.Material_0.mainTexture.width, this.Material_0.mainTexture.height, texture2D.format, GClass968.Int_23);
					this.Material_0.SetTexture(GClass968.Int_25, this.Texture2DArray_0);
					if (this.Int_1 != 0 && this.Int_2 != 0)
					{
						this.method_1(ref this.Texture2DArray_1, this.Int_1, this.Int_2, this.TextureFormat_0, GClass968.Int_24);
						this.Material_0.EnableKeyword("BUMP_MAP");
						this.Material_0.SetTexture(GClass968.Int_26, this.Texture2DArray_1);
						return;
					}
					this.Material_0.DisableKeyword("BUMP_MAP");
					return;
				}
			}
			Debug.LogError("Crunched texture! " + texture2D.name);
			return;
		}
	}

	// Token: 0x06004644 RID: 17988 RVA: 0x00388048 File Offset: 0x00386248
	public void method_1(ref Texture2DArray textureArray, int width, int height, TextureFormat format, int textureID)
	{
		this.method_12(ref textureArray);
		int num = Mathf.RoundToInt(Mathf.Log((float)(width >> QualitySettings.globalTextureMipmapLimit), 2f)) + 1;
		int num2 = Mathf.RoundToInt(Mathf.Log((float)(height >> QualitySettings.globalTextureMipmapLimit), 2f)) + 1;
		int num3 = Mathf.Max(num, num2);
		num3 -= Mathf.Abs(num - num2) + 2;
		num3 = Mathf.Max(num3, 1);
		textureArray = new Texture2DArray(width >> QualitySettings.globalTextureMipmapLimit, height >> QualitySettings.globalTextureMipmapLimit, this.SortedList_0.Count, format, num3, true);
		int num4 = 0;
		foreach (KeyValuePair<int, Material> keyValuePair in this.SortedList_0)
		{
			if (keyValuePair.Value.GetTexture(textureID) == null)
			{
				num4++;
			}
			else
			{
				Texture2D texture2D = keyValuePair.Value.GetTexture(textureID) as Texture2D;
				if (QualitySettings.globalTextureMipmapLimit == 0 && texture2D.mipmapCount == textureArray.mipmapCount)
				{
					Graphics.CopyTexture(texture2D, 0, textureArray, num4);
				}
				else
				{
					this.method_2(texture2D, textureArray, num4, 0, Mathf.Min(texture2D.mipmapCount, textureArray.mipmapCount));
				}
				num4++;
			}
		}
	}

	// Token: 0x06004645 RID: 17989 RVA: 0x003881A0 File Offset: 0x003863A0
	public void method_2(Texture2D texture, Texture2DArray textureArray, int slice, int startMip, int endMip)
	{
		for (int i = startMip; i < endMip; i++)
		{
			int srcWidth = texture.width >> i;
			int srcHeight = texture.height >> i;
			Graphics.CopyTexture(texture, 0, i, 0, 0, srcWidth, srcHeight, textureArray, slice, i, 0, 0);
		}
	}

	// Token: 0x06004646 RID: 17990 RVA: 0x001A66CA File Offset: 0x001A48CA
	public void method_3(int decalsCount, Mesh mesh)
	{
		if (this.ComputeBuffer_0 == null)
		{
			this.method_0(decalsCount, mesh);
			return;
		}
		this.Uint_0[1] = (uint)decalsCount;
		this.ComputeBuffer_0.SetData(this.Uint_0);
	}

	// Token: 0x06004647 RID: 17991 RVA: 0x003881E4 File Offset: 0x003863E4
	public void method_4(List<StaticDeferredDecal> decals)
	{
		Matrix4x4[] array = new Matrix4x4[decals.Count];
		for (int i = 0; i < decals.Count; i++)
		{
			array[i] = decals[i].transform.localToWorldMatrix;
		}
		GClass968.ComputeBuffer_1.SetData(array, 0, this.Int_0, decals.Count);
		this.Material_0.SetBuffer(GClass968.Int_4, GClass968.ComputeBuffer_1);
	}

	// Token: 0x06004648 RID: 17992 RVA: 0x00388254 File Offset: 0x00386454
	public void method_5(List<StaticDeferredDecal> decals)
	{
		Matrix4x4[] array = new Matrix4x4[decals.Count];
		for (int i = 0; i < decals.Count; i++)
		{
			array[i] = decals[i].transform.worldToLocalMatrix;
		}
		GClass968.ComputeBuffer_2.SetData(array, 0, this.Int_0, decals.Count);
		this.Material_0.SetBuffer(GClass968.Int_5, GClass968.ComputeBuffer_2);
	}

	// Token: 0x06004649 RID: 17993 RVA: 0x003882C4 File Offset: 0x003864C4
	public void method_6(List<StaticDeferredDecal> decals)
	{
		Vector4[] array = new Vector4[decals.Count];
		for (int i = 0; i < decals.Count; i++)
		{
			array[i] = decals[i].GetUVStartEnd();
		}
		GClass968.ComputeBuffer_3.SetData(array, 0, this.Int_0, decals.Count);
		this.Material_0.SetBuffer(GClass968.Int_6, GClass968.ComputeBuffer_3);
	}

	// Token: 0x0600464A RID: 17994 RVA: 0x00388330 File Offset: 0x00386530
	public void method_7(List<StaticDeferredDecal> decals)
	{
		Vector4[] array = new Vector4[decals.Count];
		for (int i = 0; i < decals.Count; i++)
		{
			array[i] = decals[i].GetNormalEdgeClipAndFadeoff();
		}
		GClass968.ComputeBuffer_4.SetData(array, 0, this.Int_0, decals.Count);
		this.Material_0.SetBuffer(GClass968.Int_7, GClass968.ComputeBuffer_4);
	}

	// Token: 0x0600464B RID: 17995 RVA: 0x0038839C File Offset: 0x0038659C
	public void method_8(List<StaticDeferredDecal> decals)
	{
		Vector4[] array = new Vector4[decals.Count];
		for (int i = 0; i < decals.Count; i++)
		{
			array[i] = decals[i].Tint;
		}
		GClass968.ComputeBuffer_5.SetData(array, 0, this.Int_0, decals.Count);
		this.Material_0.SetBuffer(GClass968.Int_8, GClass968.ComputeBuffer_5);
	}

	// Token: 0x0600464C RID: 17996 RVA: 0x0038840C File Offset: 0x0038660C
	public bool method_9(List<StaticDeferredDecal> decals)
	{
		int count = this.SortedList_0.Count;
		this.SortedList_0.Clear();
		for (int i = 0; i < decals.Count; i++)
		{
			if (!this.SortedList_0.ContainsKey(decals[i].DecalMaterial.GetHashCode()))
			{
				this.SortedList_0.Add(decals[i].DecalMaterial.GetHashCode(), decals[i].DecalMaterial);
				if (decals[i].DecalMaterial.HasProperty(GClass968.Int_24))
				{
					Texture texture = decals[i].DecalMaterial.GetTexture(GClass968.Int_24);
					if (texture)
					{
						this.Int_1 = texture.width;
						this.Int_2 = texture.height;
						this.TextureFormat_0 = (texture as Texture2D).format;
					}
				}
			}
		}
		int[] array = new int[decals.Count];
		Vector4[] array2 = new Vector4[decals.Count];
		Color[] array3 = new Color[decals.Count];
		float[] array4 = new float[decals.Count];
		Color[] array5 = new Color[decals.Count];
		float[] array6 = new float[decals.Count];
		float[] array7 = new float[decals.Count];
		Vector4[] array8 = new Vector4[decals.Count];
		for (int j = 0; j < decals.Count; j++)
		{
			Material decalMaterial = decals[j].DecalMaterial;
			array[j] = this.SortedList_0.IndexOfValue(decalMaterial);
			array2[j].Set(decalMaterial.mainTextureScale.x, decalMaterial.mainTextureScale.y, decalMaterial.mainTextureOffset.x, decalMaterial.mainTextureOffset.y);
			array3[j] = (decalMaterial.HasProperty(GClass968.Int_17) ? decalMaterial.GetColor(GClass968.Int_17) : Color.white);
			array4[j] = (decalMaterial.HasProperty(GClass968.Int_18) ? decalMaterial.GetFloat(GClass968.Int_18) : 1f);
			array5[j] = (decalMaterial.HasProperty(GClass968.Int_19) ? decalMaterial.GetColor(GClass968.Int_19) : Color.white);
			array6[j] = (decalMaterial.HasProperty(GClass968.Int_20) ? decalMaterial.GetFloat(GClass968.Int_20) : 1f);
			array7[j] = (decalMaterial.HasProperty(GClass968.Int_21) ? decalMaterial.GetFloat(GClass968.Int_21) : 1f);
			array8[j] = (decalMaterial.HasProperty(GClass968.Int_22) ? decalMaterial.GetVector(GClass968.Int_22) : Vector4.zero);
		}
		GClass968.ComputeBuffer_6.SetData(array, 0, this.Int_0, decals.Count);
		this.Material_0.SetBuffer(GClass968.Int_9, GClass968.ComputeBuffer_6);
		GClass968.ComputeBuffer_7.SetData(array2, 0, this.Int_0, decals.Count);
		this.Material_0.SetBuffer(GClass968.Int_10, GClass968.ComputeBuffer_7);
		GClass968.ComputeBuffer_8.SetData(array3, 0, this.Int_0, decals.Count);
		this.Material_0.SetBuffer(GClass968.Int_11, GClass968.ComputeBuffer_8);
		GClass968.ComputeBuffer_9.SetData(array4, 0, this.Int_0, decals.Count);
		this.Material_0.SetBuffer(GClass968.Int_12, GClass968.ComputeBuffer_9);
		GClass968.ComputeBuffer_10.SetData(array5, 0, this.Int_0, decals.Count);
		this.Material_0.SetBuffer(GClass968.Int_13, GClass968.ComputeBuffer_10);
		GClass968.ComputeBuffer_11.SetData(array6, 0, this.Int_0, decals.Count);
		this.Material_0.SetBuffer(GClass968.Int_14, GClass968.ComputeBuffer_11);
		GClass968.ComputeBuffer_12.SetData(array7, 0, this.Int_0, decals.Count);
		this.Material_0.SetBuffer(GClass968.Int_15, GClass968.ComputeBuffer_12);
		GClass968.ComputeBuffer_13.SetData(array8, 0, this.Int_0, decals.Count);
		this.Material_0.SetBuffer(GClass968.Int_16, GClass968.ComputeBuffer_13);
		return count != this.SortedList_0.Count;
	}

	// Token: 0x0600464D RID: 17997 RVA: 0x00388848 File Offset: 0x00386A48
	public void DestroyResources()
	{
		if (this.Bool_0)
		{
			UnityEngine.Object.Destroy(this.Material_0);
		}
		this.method_11(ref this.ComputeBuffer_0);
		this.method_10();
		this.method_12(ref this.Texture2DArray_0);
		this.method_12(ref this.Texture2DArray_1);
		this.SortedList_0.Clear();
	}

	// Token: 0x0600464E RID: 17998 RVA: 0x003888A0 File Offset: 0x00386AA0
	public void method_10()
	{
		this.method_11(ref GClass968.ComputeBuffer_1);
		this.method_11(ref GClass968.ComputeBuffer_2);
		this.method_11(ref GClass968.ComputeBuffer_3);
		this.method_11(ref GClass968.ComputeBuffer_4);
		this.method_11(ref GClass968.ComputeBuffer_5);
		this.method_11(ref GClass968.ComputeBuffer_6);
		this.method_11(ref GClass968.ComputeBuffer_7);
		this.method_11(ref GClass968.ComputeBuffer_8);
		this.method_11(ref GClass968.ComputeBuffer_9);
		this.method_11(ref GClass968.ComputeBuffer_10);
		this.method_11(ref GClass968.ComputeBuffer_11);
		this.method_11(ref GClass968.ComputeBuffer_12);
		this.method_11(ref GClass968.ComputeBuffer_13);
	}

	// Token: 0x0600464F RID: 17999 RVA: 0x001A66F7 File Offset: 0x001A48F7
	public void method_11(ref ComputeBuffer computeBuffer)
	{
		if (computeBuffer != null)
		{
			computeBuffer.Release();
		}
		computeBuffer = null;
	}

	// Token: 0x06004650 RID: 18000 RVA: 0x001A6707 File Offset: 0x001A4907
	public void method_12(ref Texture2DArray textureArray)
	{
		if (textureArray)
		{
			UnityEngine.Object.Destroy(textureArray);
		}
		textureArray = null;
	}

	// Token: 0x04003AA1 RID: 15009
	[CompilerGenerated]
	[NonSerialized]
	public CommandBuffer CommandBuffer_0;

	// Token: 0x04003AA2 RID: 15010
	[CompilerGenerated]
	[NonSerialized]
	public Bounds Bounds_0;

	// Token: 0x04003AA3 RID: 15011
	[NonSerialized]
	public Material Material_0;

	// Token: 0x04003AA4 RID: 15012
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04003AA5 RID: 15013
	[NonSerialized]
	public SortedList<int, Material> SortedList_0 = new SortedList<int, Material>();

	// Token: 0x04003AA6 RID: 15014
	[NonSerialized]
	public uint[] Uint_0 = new uint[5];

	// Token: 0x04003AA7 RID: 15015
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_0;

	// Token: 0x04003AA8 RID: 15016
	[NonSerialized]
	public int Int_0;

	// Token: 0x04003AA9 RID: 15017
	[NonSerialized]
	public int Int_1;

	// Token: 0x04003AAA RID: 15018
	[NonSerialized]
	public int Int_2;

	// Token: 0x04003AAB RID: 15019
	[NonSerialized]
	public TextureFormat TextureFormat_0;

	// Token: 0x04003AAC RID: 15020
	[NonSerialized]
	public static ComputeBuffer ComputeBuffer_1;

	// Token: 0x04003AAD RID: 15021
	[NonSerialized]
	public static ComputeBuffer ComputeBuffer_2;

	// Token: 0x04003AAE RID: 15022
	[NonSerialized]
	public static ComputeBuffer ComputeBuffer_3;

	// Token: 0x04003AAF RID: 15023
	[NonSerialized]
	public static ComputeBuffer ComputeBuffer_4;

	// Token: 0x04003AB0 RID: 15024
	[NonSerialized]
	public static ComputeBuffer ComputeBuffer_5;

	// Token: 0x04003AB1 RID: 15025
	[NonSerialized]
	public static ComputeBuffer ComputeBuffer_6;

	// Token: 0x04003AB2 RID: 15026
	[NonSerialized]
	public static ComputeBuffer ComputeBuffer_7;

	// Token: 0x04003AB3 RID: 15027
	[NonSerialized]
	public static ComputeBuffer ComputeBuffer_8;

	// Token: 0x04003AB4 RID: 15028
	[NonSerialized]
	public static ComputeBuffer ComputeBuffer_9;

	// Token: 0x04003AB5 RID: 15029
	[NonSerialized]
	public static ComputeBuffer ComputeBuffer_10;

	// Token: 0x04003AB6 RID: 15030
	[NonSerialized]
	public static ComputeBuffer ComputeBuffer_11;

	// Token: 0x04003AB7 RID: 15031
	[NonSerialized]
	public static ComputeBuffer ComputeBuffer_12;

	// Token: 0x04003AB8 RID: 15032
	[NonSerialized]
	public static ComputeBuffer ComputeBuffer_13;

	// Token: 0x04003AB9 RID: 15033
	[NonSerialized]
	public int Int_3;

	// Token: 0x04003ABA RID: 15034
	[NonSerialized]
	public static int Int_4 = Shader.PropertyToID("localToWorldMatrixBuffer");

	// Token: 0x04003ABB RID: 15035
	[NonSerialized]
	public static int Int_5 = Shader.PropertyToID("worldToLocalMatrixBuffer");

	// Token: 0x04003ABC RID: 15036
	[NonSerialized]
	public static int Int_6 = Shader.PropertyToID("uvStartEndBuffer");

	// Token: 0x04003ABD RID: 15037
	[NonSerialized]
	public static int Int_7 = Shader.PropertyToID("normalEdgeClipAndFadeoffBuffer");

	// Token: 0x04003ABE RID: 15038
	[NonSerialized]
	public static int Int_8 = Shader.PropertyToID("tintBuffer");

	// Token: 0x04003ABF RID: 15039
	[NonSerialized]
	public static int Int_9 = Shader.PropertyToID("textureArrayIndexBuffer");

	// Token: 0x04003AC0 RID: 15040
	[NonSerialized]
	public static int Int_10 = Shader.PropertyToID("scaleOffsetBuffer");

	// Token: 0x04003AC1 RID: 15041
	[NonSerialized]
	public static int Int_11 = Shader.PropertyToID("colorBuffer");

	// Token: 0x04003AC2 RID: 15042
	[NonSerialized]
	public static int Int_12 = Shader.PropertyToID("normalPowerBuffer");

	// Token: 0x04003AC3 RID: 15043
	[NonSerialized]
	public static int Int_13 = Shader.PropertyToID("specularColorBuffer");

	// Token: 0x04003AC4 RID: 15044
	[NonSerialized]
	public static int Int_14 = Shader.PropertyToID("specSmoothnessBuffer");

	// Token: 0x04003AC5 RID: 15045
	[NonSerialized]
	public static int Int_15 = Shader.PropertyToID("alphaMultiplierBuffer");

	// Token: 0x04003AC6 RID: 15046
	[NonSerialized]
	public static int Int_16 = Shader.PropertyToID("temperatureBuffer");

	// Token: 0x04003AC7 RID: 15047
	[NonSerialized]
	public static int Int_17 = Shader.PropertyToID("_Color");

	// Token: 0x04003AC8 RID: 15048
	[NonSerialized]
	public static int Int_18 = Shader.PropertyToID("_NormalPower");

	// Token: 0x04003AC9 RID: 15049
	[NonSerialized]
	public static int Int_19 = Shader.PropertyToID("_SpecularColor");

	// Token: 0x04003ACA RID: 15050
	[NonSerialized]
	public static int Int_20 = Shader.PropertyToID("_SpecSmoothness");

	// Token: 0x04003ACB RID: 15051
	[NonSerialized]
	public static int Int_21 = Shader.PropertyToID("_AlphaMultiplier");

	// Token: 0x04003ACC RID: 15052
	[NonSerialized]
	public static int Int_22 = Shader.PropertyToID("_Temperature");

	// Token: 0x04003ACD RID: 15053
	[NonSerialized]
	public static int Int_23 = Shader.PropertyToID("_MainTex");

	// Token: 0x04003ACE RID: 15054
	[NonSerialized]
	public static int Int_24 = Shader.PropertyToID("_BumpMap");

	// Token: 0x04003ACF RID: 15055
	[NonSerialized]
	public static int Int_25 = Shader.PropertyToID("_MainTexArray");

	// Token: 0x04003AD0 RID: 15056
	[NonSerialized]
	public static int Int_26 = Shader.PropertyToID("_BumpMapArray");

	// Token: 0x04003AD1 RID: 15057
	[NonSerialized]
	public Texture2DArray Texture2DArray_0;

	// Token: 0x04003AD2 RID: 15058
	[NonSerialized]
	public Texture2DArray Texture2DArray_1;
}
