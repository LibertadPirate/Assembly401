using System;
using System.Collections.Generic;
using System.Threading;
using AmplifyMotion;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020021C5 RID: 8645
public class Class3639 : MotionState
{
	// Token: 0x06010C4D RID: 68685 RVA: 0x0022E63E File Offset: 0x0022C83E
	public Class3639(AmplifyMotionCamera owner, AmplifyMotionObjectBase obj) : base(owner, obj)
	{
		this.SkinnedMeshRenderer_0 = this.M_obj.GetComponent<SkinnedMeshRenderer>();
	}

	// Token: 0x06010C4E RID: 68686 RVA: 0x0022E659 File Offset: 0x0022C859
	public void method_1(string message)
	{
		if (!Class3639.HashSet_0.Contains(this.M_obj))
		{
			Debug.LogWarning(message);
			Class3639.HashSet_0.Add(this.M_obj);
		}
	}

	// Token: 0x06010C4F RID: 68687 RVA: 0x0022E684 File Offset: 0x0022C884
	public void method_2(string message)
	{
		this.method_1(message);
		this.M_error = true;
	}

	// Token: 0x06010C50 RID: 68688 RVA: 0x0063C688 File Offset: 0x0063A888
	public override void vmethod_0()
	{
		if (!this.SkinnedMeshRenderer_0.sharedMesh.isReadable)
		{
			this.method_2("[AmplifyMotion] Read/Write Import Setting disabled in object " + this.M_obj.name + ". Skipping.");
			return;
		}
		Transform[] bones = this.SkinnedMeshRenderer_0.bones;
		this.Bool_3 = (bones == null || bones.Length == 0);
		if (!this.Bool_3)
		{
			this.Bool_4 = this.M_owner.Instance.CanUseGPU;
		}
		base.vmethod_0();
		this.Int_3 = this.SkinnedMeshRenderer_0.sharedMesh.vertexCount;
		this.Vector3_0 = new Vector3[this.Int_3];
		this.Vector3_1 = new Vector3[this.Int_3];
		this.Mesh_0 = new Mesh();
		if (!this.Bool_3)
		{
			if (this.SkinnedMeshRenderer_0.quality == SkinQuality.Auto)
			{
				this.Int_1 = (int)QualitySettings.skinWeights;
			}
			else
			{
				this.Int_1 = (int)this.SkinnedMeshRenderer_0.quality;
			}
			this.Transform_0 = this.SkinnedMeshRenderer_0.bones;
			this.Int_0 = this.SkinnedMeshRenderer_0.bones.Length;
			this.Struct1314_0 = new MotionState.Struct1314[this.Int_0];
			Vector4[] array = new Vector4[this.Int_3 * this.Int_1];
			int[] array2 = new int[this.Int_3 * this.Int_1];
			float[] array3 = (this.Int_1 > 1) ? new float[this.Int_3 * this.Int_1] : null;
			if (this.Int_1 == 1)
			{
				this.method_10(array, array2);
			}
			else if (this.Int_1 == 2)
			{
				this.method_11(array, array2, array3);
			}
			else
			{
				this.method_12(array, array2, array3);
			}
			this.Vector4_0 = array;
			this.Int_2 = array2;
			this.Float_0 = array3;
			Mesh sharedMesh = this.SkinnedMeshRenderer_0.sharedMesh;
			this.Mesh_0.vertices = sharedMesh.vertices;
			this.Mesh_0.normals = sharedMesh.vertices;
			this.Mesh_0.uv = sharedMesh.uv;
			this.Mesh_0.subMeshCount = sharedMesh.subMeshCount;
			for (int i = 0; i < sharedMesh.subMeshCount; i++)
			{
				this.Mesh_0.SetTriangles(sharedMesh.GetTriangles(i), i);
			}
			if (this.Bool_4)
			{
				if (!this.method_3())
				{
					Debug.LogWarning("[AmplifyMotion] Failed initializing GPU skin deform for object " + this.M_obj.name + ". Falling back to CPU path.");
					this.Bool_4 = false;
				}
				else
				{
					this.Int_2 = null;
					this.Float_0 = null;
					this.Vector4_0 = null;
					this.Vector3_0 = null;
					this.Vector3_1 = null;
				}
			}
			if (!this.Bool_4)
			{
				this.ManualResetEvent_0 = new ManualResetEvent(false);
				this.Bool_0 = false;
			}
		}
		this.Struct1313_0 = base.method_0(this.SkinnedMeshRenderer_0.sharedMaterials);
		this.Bool_2 = false;
	}

	// Token: 0x06010C51 RID: 68689 RVA: 0x0063C958 File Offset: 0x0063AB58
	public override void vmethod_1()
	{
		if (!this.Bool_3 && !this.Bool_4)
		{
			this.method_16();
		}
		if (this.Bool_4)
		{
			this.method_4();
		}
		if (this.Mesh_0 != null)
		{
			UnityEngine.Object.Destroy(this.Mesh_0);
			this.Mesh_0 = null;
		}
		this.Transform_0 = null;
		this.Struct1314_0 = null;
		this.Int_2 = null;
		this.Float_0 = null;
		this.Vector4_0 = null;
		this.Vector3_0 = null;
		this.Vector3_1 = null;
		this.Struct1313_0 = null;
	}

	// Token: 0x06010C52 RID: 68690 RVA: 0x0063C9E4 File Offset: 0x0063ABE4
	public bool method_3()
	{
		bool result = true;
		try
		{
			this.Int_4 = this.Int_0;
			this.Int_5 = 3;
			this.Int_6 = Mathf.CeilToInt(Mathf.Sqrt((float)this.Int_3));
			this.Int_7 = Mathf.CeilToInt((float)this.Int_3 / (float)this.Int_6);
			this.Material_0 = new Material(GClass872.Find("Hidden/Amplify Motion/GPUSkinDeform"))
			{
				hideFlags = HideFlags.DontSave
			};
			this.Texture2D_0 = new Texture2D(this.Int_4, this.Int_5, TextureFormat.RGBAFloat, false, true);
			this.Texture2D_0.hideFlags = HideFlags.DontSave;
			this.Texture2D_0.name = "AM-" + this.M_obj.name + "-Bones";
			this.Texture2D_0.filterMode = FilterMode.Point;
			this.Color_0 = new Color[this.Int_4 * this.Int_5];
			this.method_5();
			TextureFormat textureFormat = TextureFormat.RHalf;
			textureFormat = ((this.Int_1 == 2) ? TextureFormat.RGHalf : textureFormat);
			textureFormat = ((this.Int_1 == 4) ? TextureFormat.RGBAHalf : textureFormat);
			this.Texture2D_1 = new Texture2D(this.Int_6, this.Int_7, textureFormat, false, true);
			this.Texture2D_1.hideFlags = HideFlags.DontSave;
			this.Texture2D_1.name = "AM-" + this.M_obj.name + "-Bones";
			this.Texture2D_1.filterMode = FilterMode.Point;
			this.Texture2D_1.wrapMode = TextureWrapMode.Clamp;
			BoneWeight[] boneWeights = this.SkinnedMeshRenderer_0.sharedMesh.boneWeights;
			Color[] array = new Color[this.Int_6 * this.Int_7];
			for (int i = 0; i < this.Int_3; i++)
			{
				int num = i % this.Int_6;
				int num2 = i / this.Int_6 * this.Int_6 + num;
				BoneWeight boneWeight = boneWeights[i];
				array[num2] = new Vector4((float)boneWeight.boneIndex0, (float)boneWeight.boneIndex1, (float)boneWeight.boneIndex2, (float)boneWeight.boneIndex3);
			}
			this.Texture2D_1.SetPixels(array);
			this.Texture2D_1.Apply();
			this.Texture2D_2 = new Texture2D[this.Int_1];
			for (int j = 0; j < this.Int_1; j++)
			{
				this.Texture2D_2[j] = new Texture2D(this.Int_6, this.Int_7, TextureFormat.RGBAFloat, false, true);
				this.Texture2D_2[j].hideFlags = HideFlags.DontSave;
				this.Texture2D_2[j].name = "AM-" + this.M_obj.name + "-BaseVerts";
				this.Texture2D_2[j].filterMode = FilterMode.Point;
			}
			List<Color[]> list = new List<Color[]>(this.Int_1);
			for (int k = 0; k < this.Int_1; k++)
			{
				list.Add(new Color[this.Int_6 * this.Int_7]);
			}
			for (int l = 0; l < this.Int_3; l++)
			{
				int num3 = l % this.Int_6;
				int num4 = l / this.Int_6 * this.Int_6 + num3;
				for (int m = 0; m < this.Int_1; m++)
				{
					list[m][num4] = this.Vector4_0[l * this.Int_1 + m];
				}
			}
			for (int n = 0; n < this.Int_1; n++)
			{
				this.Texture2D_2[n].SetPixels(list[n]);
				this.Texture2D_2[n].Apply();
			}
			this.RenderTexture_0 = new RenderTexture(this.Int_6, this.Int_7, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
			this.RenderTexture_0.hideFlags = HideFlags.DontSave;
			this.RenderTexture_0.name = "AM-" + this.M_obj.name + "-PrevVerts";
			this.RenderTexture_0.filterMode = FilterMode.Point;
			this.RenderTexture_0.wrapMode = TextureWrapMode.Clamp;
			this.RenderTexture_0.Create();
			this.RenderTexture_1 = new RenderTexture(this.Int_6, this.Int_7, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
			this.RenderTexture_1.hideFlags = HideFlags.DontSave;
			this.RenderTexture_1.name = "AM-" + this.M_obj.name + "-CurrVerts";
			this.RenderTexture_1.filterMode = FilterMode.Point;
			this.RenderTexture_1.wrapMode = TextureWrapMode.Clamp;
			this.RenderTexture_1.Create();
			this.Material_0.SetTexture("_AM_BONE_TEX", this.Texture2D_0);
			this.Material_0.SetTexture("_AM_BONE_INDEX_TEX", this.Texture2D_1);
			for (int num5 = 0; num5 < this.Int_1; num5++)
			{
				this.Material_0.SetTexture("_AM_BASE_VERTEX" + num5.ToString() + "_TEX", this.Texture2D_2[num5]);
			}
			Vector4 vector = new Vector4(1f / (float)this.Int_4, 1f / (float)this.Int_5, (float)this.Int_4, (float)this.Int_5);
			Vector4 vector2 = new Vector4(1f / (float)this.Int_6, 1f / (float)this.Int_7, (float)this.Int_6, (float)this.Int_7);
			this.Material_0.SetVector("_AM_BONE_TEXEL_SIZE", vector);
			this.Material_0.SetVector("_AM_BONE_TEXEL_HALFSIZE", vector * 0.5f);
			this.Material_0.SetVector("_AM_VERTEX_TEXEL_SIZE", vector2);
			this.Material_0.SetVector("_AM_VERTEX_TEXEL_HALFSIZE", vector2 * 0.5f);
			Vector2[] array2 = new Vector2[this.Int_3];
			for (int num6 = 0; num6 < this.Int_3; num6++)
			{
				float num7 = (float)(num6 % this.Int_6);
				int num8 = num6 / this.Int_6;
				float x = num7 / (float)this.Int_6 + vector2.x * 0.5f;
				float y = (float)num8 / (float)this.Int_7 + vector2.y * 0.5f;
				array2[num6] = new Vector2(x, y);
			}
			this.Mesh_0.uv2 = array2;
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06010C53 RID: 68691 RVA: 0x0063D028 File Offset: 0x0063B228
	public void method_4()
	{
		if (this.Material_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.Material_0);
			this.Material_0 = null;
		}
		this.Color_0 = null;
		if (this.Texture2D_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.Texture2D_0);
			this.Texture2D_0 = null;
		}
		if (this.Texture2D_1 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.Texture2D_1);
			this.Texture2D_1 = null;
		}
		if (this.Texture2D_2 != null)
		{
			for (int i = 0; i < this.Texture2D_2.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(this.Texture2D_2[i]);
			}
			this.Texture2D_2 = null;
		}
		if (this.RenderTexture_0 != null)
		{
			RenderTexture.active = null;
			this.RenderTexture_0.Release();
			UnityEngine.Object.DestroyImmediate(this.RenderTexture_0);
			this.RenderTexture_0 = null;
		}
		if (this.RenderTexture_1 != null)
		{
			RenderTexture.active = null;
			this.RenderTexture_1.Release();
			UnityEngine.Object.DestroyImmediate(this.RenderTexture_1);
			this.RenderTexture_1 = null;
		}
	}

	// Token: 0x06010C54 RID: 68692 RVA: 0x0063D130 File Offset: 0x0063B330
	public void method_5()
	{
		for (int i = 0; i < this.Int_0; i++)
		{
			for (int j = 0; j < this.Int_5; j++)
			{
				this.Color_0[j * this.Int_4 + i] = this.Struct1314_0[i].GetRow(j);
			}
		}
		this.Texture2D_0.SetPixels(this.Color_0);
		this.Texture2D_0.Apply();
	}

	// Token: 0x06010C55 RID: 68693 RVA: 0x0063D1A8 File Offset: 0x0063B3A8
	public void method_6(CommandBuffer updateCB, bool starting)
	{
		if (!starting && this.Bool_2)
		{
			this.RenderTexture_0.DiscardContents();
			updateCB.Blit(new RenderTargetIdentifier(this.RenderTexture_1), this.RenderTexture_0);
		}
		updateCB.SetGlobalMatrix("_AM_WORLD_TO_LOCAL_MATRIX", this.Struct1314_1);
		this.RenderTexture_1.DiscardContents();
		RenderTexture tex = null;
		updateCB.Blit(new RenderTargetIdentifier(tex), this.RenderTexture_1, this.Material_0, Mathf.Min(this.Int_1 - 1, 2));
		if (starting || !this.Bool_2)
		{
			this.RenderTexture_0.DiscardContents();
			updateCB.Blit(new RenderTargetIdentifier(this.RenderTexture_1), this.RenderTexture_0);
		}
	}

	// Token: 0x06010C56 RID: 68694 RVA: 0x0063D268 File Offset: 0x0063B468
	public void method_7()
	{
		for (int i = 0; i < this.Int_0; i++)
		{
			this.Struct1314_0[i] = ((this.Transform_0[i] != null) ? this.Transform_0[i].localToWorldMatrix : Matrix4x4.identity);
		}
		this.Struct1314_1 = this.M_transform.worldToLocalMatrix;
		if (this.Bool_4)
		{
			this.method_5();
		}
	}

	// Token: 0x06010C57 RID: 68695 RVA: 0x0063D2E0 File Offset: 0x0063B4E0
	public void method_8(bool starting)
	{
		if (!starting && this.Bool_2)
		{
			Array.Copy(this.Vector3_1, this.Vector3_0, this.Int_3);
		}
		this.SkinnedMeshRenderer_0.BakeMesh(this.Mesh_0);
		if (this.Mesh_0.vertexCount != 0)
		{
			if (this.Mesh_0.vertexCount == this.Vector3_0.Length)
			{
				Array.Copy(this.Mesh_0.vertices, this.Vector3_1, this.Int_3);
				if (starting || !this.Bool_2)
				{
					Array.Copy(this.Vector3_1, this.Vector3_0, this.Int_3);
				}
				return;
			}
		}
		this.method_2("[AmplifyMotion] Invalid mesh obtained from SkinnedMeshRenderer.BakeMesh in object " + this.M_obj.name + ". Skipping.");
	}

	// Token: 0x06010C58 RID: 68696 RVA: 0x0063D3A4 File Offset: 0x0063B5A4
	public void method_9(bool starting)
	{
		if (!starting && this.Bool_2)
		{
			Array.Copy(this.Vector3_1, this.Vector3_0, this.Int_3);
		}
		for (int i = 0; i < this.Int_0; i++)
		{
			this.Struct1314_0[i] = this.Struct1314_1 * this.Struct1314_0[i];
		}
		if (this.Int_1 == 1)
		{
			this.method_13();
		}
		else if (this.Int_1 == 2)
		{
			this.method_14();
		}
		else
		{
			this.method_15();
		}
		if (starting || !this.Bool_2)
		{
			Array.Copy(this.Vector3_1, this.Vector3_0, this.Int_3);
		}
	}

	// Token: 0x06010C59 RID: 68697 RVA: 0x0063D454 File Offset: 0x0063B654
	public void method_10(Vector4[] baseVertices, int[] boneIndices)
	{
		Vector3[] vertices = this.SkinnedMeshRenderer_0.sharedMesh.vertices;
		Matrix4x4[] bindposes = this.SkinnedMeshRenderer_0.sharedMesh.bindposes;
		BoneWeight[] boneWeights = this.SkinnedMeshRenderer_0.sharedMesh.boneWeights;
		for (int i = 0; i < this.Int_3; i++)
		{
			int num = i * this.Int_1;
			int num2 = boneIndices[num] = boneWeights[i].boneIndex0;
			Vector3 vector = bindposes[num2].MultiplyPoint3x4(vertices[i]);
			baseVertices[num] = new Vector4(vector.x, vector.y, vector.z, 1f);
		}
	}

	// Token: 0x06010C5A RID: 68698 RVA: 0x0063D504 File Offset: 0x0063B704
	public void method_11(Vector4[] baseVertices, int[] boneIndices, float[] boneWeights)
	{
		Vector3[] vertices = this.SkinnedMeshRenderer_0.sharedMesh.vertices;
		Matrix4x4[] bindposes = this.SkinnedMeshRenderer_0.sharedMesh.bindposes;
		BoneWeight[] boneWeights2 = this.SkinnedMeshRenderer_0.sharedMesh.boneWeights;
		for (int i = 0; i < this.Int_3; i++)
		{
			int num = i * this.Int_1;
			int num2 = num + 1;
			BoneWeight boneWeight = boneWeights2[i];
			int num3 = boneIndices[num] = boneWeight.boneIndex0;
			int num4 = boneIndices[num2] = boneWeight.boneIndex1;
			float num5 = boneWeight.weight0;
			float num6 = boneWeight.weight1;
			float num7 = 1f / (num5 + num6);
			num5 = (boneWeights[num] = num5 * num7);
			num6 = (boneWeights[num2] = num6 * num7);
			Vector3 vector = num5 * bindposes[num3].MultiplyPoint3x4(vertices[i]);
			Vector3 vector2 = num6 * bindposes[num4].MultiplyPoint3x4(vertices[i]);
			baseVertices[num] = new Vector4(vector.x, vector.y, vector.z, num5);
			baseVertices[num2] = new Vector4(vector2.x, vector2.y, vector2.z, num6);
		}
	}

	// Token: 0x06010C5B RID: 68699 RVA: 0x0063D654 File Offset: 0x0063B854
	public void method_12(Vector4[] baseVertices, int[] boneIndices, float[] boneWeights)
	{
		Vector3[] vertices = this.SkinnedMeshRenderer_0.sharedMesh.vertices;
		Matrix4x4[] bindposes = this.SkinnedMeshRenderer_0.sharedMesh.bindposes;
		BoneWeight[] boneWeights2 = this.SkinnedMeshRenderer_0.sharedMesh.boneWeights;
		for (int i = 0; i < this.Int_3; i++)
		{
			int num = i * this.Int_1;
			int num2 = num + 1;
			int num3 = num + 2;
			int num4 = num + 3;
			BoneWeight boneWeight = boneWeights2[i];
			int num5 = boneIndices[num] = boneWeight.boneIndex0;
			int num6 = boneIndices[num2] = boneWeight.boneIndex1;
			int num7 = boneIndices[num3] = boneWeight.boneIndex2;
			int num8 = boneIndices[num4] = boneWeight.boneIndex3;
			float num9 = boneWeights[num] = boneWeight.weight0;
			float num10 = boneWeights[num2] = boneWeight.weight1;
			float num11 = boneWeights[num3] = boneWeight.weight2;
			float num12 = boneWeights[num4] = boneWeight.weight3;
			Vector3 vector = num9 * bindposes[num5].MultiplyPoint3x4(vertices[i]);
			Vector3 vector2 = num10 * bindposes[num6].MultiplyPoint3x4(vertices[i]);
			Vector3 vector3 = num11 * bindposes[num7].MultiplyPoint3x4(vertices[i]);
			Vector3 vector4 = num12 * bindposes[num8].MultiplyPoint3x4(vertices[i]);
			baseVertices[num] = new Vector4(vector.x, vector.y, vector.z, num9);
			baseVertices[num2] = new Vector4(vector2.x, vector2.y, vector2.z, num10);
			baseVertices[num3] = new Vector4(vector3.x, vector3.y, vector3.z, num11);
			baseVertices[num4] = new Vector4(vector4.x, vector4.y, vector4.z, num12);
		}
	}

	// Token: 0x06010C5C RID: 68700 RVA: 0x0063D864 File Offset: 0x0063BA64
	public void method_13()
	{
		for (int i = 0; i < this.Int_3; i++)
		{
			MotionState.smethod_1(ref this.Vector3_1[i], ref this.Struct1314_0[this.Int_2[i]], this.Vector4_0[i]);
		}
	}

	// Token: 0x06010C5D RID: 68701 RVA: 0x0063D8B4 File Offset: 0x0063BAB4
	public void method_14()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < this.Int_3; i++)
		{
			int num = i * 2;
			int num2 = num + 1;
			int num3 = this.Int_2[num];
			int num4 = this.Int_2[num2];
			float num5 = this.Float_0[num2];
			MotionState.smethod_2(ref zero, ref this.Struct1314_0[num3], this.Vector4_0[num]);
			if (num5 != 0f)
			{
				MotionState.smethod_3(ref zero, ref this.Struct1314_0[num4], this.Vector4_0[num2]);
			}
			this.Vector3_1[i] = zero;
		}
	}

	// Token: 0x06010C5E RID: 68702 RVA: 0x0063D954 File Offset: 0x0063BB54
	public void method_15()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < this.Int_3; i++)
		{
			int num = i * 4;
			int num2 = num + 1;
			int num3 = num + 2;
			int num4 = num + 3;
			int num5 = this.Int_2[num];
			int num6 = this.Int_2[num2];
			int num7 = this.Int_2[num3];
			int num8 = this.Int_2[num4];
			float num9 = this.Float_0[num2];
			float num10 = this.Float_0[num3];
			float num11 = this.Float_0[num4];
			MotionState.smethod_2(ref zero, ref this.Struct1314_0[num5], this.Vector4_0[num]);
			if (num9 != 0f)
			{
				MotionState.smethod_3(ref zero, ref this.Struct1314_0[num6], this.Vector4_0[num2]);
			}
			if (num10 != 0f)
			{
				MotionState.smethod_3(ref zero, ref this.Struct1314_0[num7], this.Vector4_0[num3]);
			}
			if (num11 != 0f)
			{
				MotionState.smethod_3(ref zero, ref this.Struct1314_0[num8], this.Vector4_0[num4]);
			}
			this.Vector3_1[i] = zero;
		}
	}

	// Token: 0x06010C5F RID: 68703 RVA: 0x0063DA80 File Offset: 0x0063BC80
	public override void vmethod_2()
	{
		try
		{
			this.method_9(this.Bool_1);
		}
		catch (Exception ex)
		{
			this.method_2("[AmplifyMotion] Failed on SkinnedMeshRenderer data. Please contact support.\n" + ex.Message);
		}
		finally
		{
			this.ManualResetEvent_0.Set();
		}
	}

	// Token: 0x06010C60 RID: 68704 RVA: 0x0063DAE0 File Offset: 0x0063BCE0
	public override void vmethod_3(CommandBuffer updateCB, bool starting)
	{
		if (!this.M_initialized)
		{
			this.vmethod_0();
			return;
		}
		if (!starting && this.Bool_2)
		{
			this.Struct1314_2 = this.Struct1314_3;
		}
		bool isVisible = this.SkinnedMeshRenderer_0.isVisible;
		if (!this.M_error && (isVisible || starting))
		{
			this.method_7();
			this.Bool_1 = (!this.Bool_2 || starting);
			if (!this.Bool_3)
			{
				if (!this.Bool_4)
				{
					this.ManualResetEvent_0.Reset();
					this.Bool_0 = true;
					this.M_owner.Instance.Class3642_0.method_2(this);
				}
				else
				{
					this.method_6(updateCB, this.Bool_1);
				}
			}
			else
			{
				this.method_8(this.Bool_1);
			}
		}
		if (!this.Bool_3)
		{
			this.Struct1314_3 = this.M_transform.localToWorldMatrix;
		}
		else
		{
			this.Struct1314_3 = Matrix4x4.TRS(this.M_transform.position, this.M_transform.rotation, Vector3.one);
		}
		if (starting || !this.Bool_2)
		{
			this.Struct1314_2 = this.Struct1314_3;
		}
		this.Bool_2 = isVisible;
	}

	// Token: 0x06010C61 RID: 68705 RVA: 0x0022E694 File Offset: 0x0022C894
	public void method_16()
	{
		if (this.Bool_0)
		{
			if (!this.ManualResetEvent_0.WaitOne(100))
			{
				Debug.LogWarning("[AmplifyMotion] Aborted abnormally long Async Skin deform operation. Not a critical error but might indicate a problem. Please contact support.");
				return;
			}
			this.Bool_0 = false;
		}
	}

	// Token: 0x06010C62 RID: 68706 RVA: 0x0063DC04 File Offset: 0x0063BE04
	public override void vmethod_4(Camera camera, CommandBuffer renderCB, float scale, Quality quality)
	{
		if (this.M_initialized && !this.M_error && this.SkinnedMeshRenderer_0.isVisible)
		{
			if (!this.Bool_3 && !this.Bool_4)
			{
				this.method_16();
			}
			if (!this.Bool_4)
			{
				if (!this.Bool_3)
				{
					this.Mesh_0.vertices = this.Vector3_1;
				}
				this.Mesh_0.normals = this.Vector3_0;
			}
			bool flag;
			int num = (flag = ((this.M_owner.Instance.CullingMask & 1 << this.M_obj.gameObject.layer) != 0)) ? this.M_owner.Instance.method_1(this.M_obj.gameObject) : 255;
			Matrix4x4 value;
			if (this.M_obj.Boolean_0)
			{
				value = this.M_owner.PrevViewProjMatrixRT * this.Struct1314_3;
			}
			else
			{
				value = this.M_owner.PrevViewProjMatrixRT * this.Struct1314_2;
			}
			renderCB.SetGlobalMatrix("_AM_MATRIX_PREV_MVP", value);
			renderCB.SetGlobalFloat("_AM_OBJECT_ID", (float)num * 0.003921569f);
			renderCB.SetGlobalFloat("_AM_MOTION_SCALE", flag ? scale : 0f);
			if (this.Bool_4)
			{
				Vector4 vector = new Vector4(1f / (float)this.Int_6, 1f / (float)this.Int_7, (float)this.Int_6, (float)this.Int_7);
				renderCB.SetGlobalVector("_AM_VERTEX_TEXEL_SIZE", vector);
				renderCB.SetGlobalVector("_AM_VERTEX_TEXEL_HALFSIZE", vector * 0.5f);
				renderCB.SetGlobalTexture("_AM_PREV_VERTEX_TEX", this.RenderTexture_0);
				renderCB.SetGlobalTexture("_AM_CURR_VERTEX_TEX", this.RenderTexture_1);
			}
			int num2 = this.Bool_4 ? 4 : 0;
			int num3 = (quality == Quality.Mobile) ? 0 : 2;
			int num4 = num2 + num3;
			for (int i = 0; i < this.Struct1313_0.Length; i++)
			{
				MotionState.Struct1313 @struct = this.Struct1313_0[i];
				int shaderPass = num4 + (@struct.coverage ? 1 : 0);
				if (@struct.coverage)
				{
					Texture mainTexture = @struct.material.mainTexture;
					if (mainTexture != null)
					{
						@struct.propertyBlock.SetTexture("_MainTex", mainTexture);
					}
					if (@struct.cutoff)
					{
						@struct.propertyBlock.SetFloat("_Cutoff", @struct.material.GetFloat("_Cutoff"));
					}
				}
				renderCB.DrawMesh(this.Mesh_0, this.Struct1314_3, this.M_owner.Instance.Material_2, i, shaderPass, @struct.propertyBlock);
			}
		}
	}

	// Token: 0x0400CDAB RID: 52651
	[NonSerialized]
	public SkinnedMeshRenderer SkinnedMeshRenderer_0;

	// Token: 0x0400CDAC RID: 52652
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400CDAD RID: 52653
	[NonSerialized]
	public Transform[] Transform_0;

	// Token: 0x0400CDAE RID: 52654
	[NonSerialized]
	public MotionState.Struct1314[] Struct1314_0;

	// Token: 0x0400CDAF RID: 52655
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400CDB0 RID: 52656
	[NonSerialized]
	public int[] Int_2;

	// Token: 0x0400CDB1 RID: 52657
	[NonSerialized]
	public float[] Float_0;

	// Token: 0x0400CDB2 RID: 52658
	[NonSerialized]
	public int Int_3;

	// Token: 0x0400CDB3 RID: 52659
	[NonSerialized]
	public Vector4[] Vector4_0;

	// Token: 0x0400CDB4 RID: 52660
	[NonSerialized]
	public Vector3[] Vector3_0;

	// Token: 0x0400CDB5 RID: 52661
	[NonSerialized]
	public Vector3[] Vector3_1;

	// Token: 0x0400CDB6 RID: 52662
	[NonSerialized]
	public int Int_4;

	// Token: 0x0400CDB7 RID: 52663
	[NonSerialized]
	public int Int_5;

	// Token: 0x0400CDB8 RID: 52664
	[NonSerialized]
	public int Int_6;

	// Token: 0x0400CDB9 RID: 52665
	[NonSerialized]
	public int Int_7;

	// Token: 0x0400CDBA RID: 52666
	[NonSerialized]
	public Material Material_0;

	// Token: 0x0400CDBB RID: 52667
	[NonSerialized]
	public Color[] Color_0;

	// Token: 0x0400CDBC RID: 52668
	[NonSerialized]
	public Texture2D Texture2D_0;

	// Token: 0x0400CDBD RID: 52669
	[NonSerialized]
	public Texture2D Texture2D_1;

	// Token: 0x0400CDBE RID: 52670
	[NonSerialized]
	public Texture2D[] Texture2D_2;

	// Token: 0x0400CDBF RID: 52671
	[NonSerialized]
	public RenderTexture RenderTexture_0;

	// Token: 0x0400CDC0 RID: 52672
	[NonSerialized]
	public RenderTexture RenderTexture_1;

	// Token: 0x0400CDC1 RID: 52673
	[NonSerialized]
	public Mesh Mesh_0;

	// Token: 0x0400CDC2 RID: 52674
	[NonSerialized]
	public MotionState.Struct1314 Struct1314_1;

	// Token: 0x0400CDC3 RID: 52675
	[NonSerialized]
	public MotionState.Struct1314 Struct1314_2;

	// Token: 0x0400CDC4 RID: 52676
	[NonSerialized]
	public MotionState.Struct1314 Struct1314_3;

	// Token: 0x0400CDC5 RID: 52677
	[NonSerialized]
	public MotionState.Struct1313[] Struct1313_0;

	// Token: 0x0400CDC6 RID: 52678
	[NonSerialized]
	public ManualResetEvent ManualResetEvent_0;

	// Token: 0x0400CDC7 RID: 52679
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400CDC8 RID: 52680
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400CDC9 RID: 52681
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400CDCA RID: 52682
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x0400CDCB RID: 52683
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400CDCC RID: 52684
	[NonSerialized]
	public static HashSet<AmplifyMotionObjectBase> HashSet_0 = new HashSet<AmplifyMotionObjectBase>();
}
