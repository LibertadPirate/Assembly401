using System;
using System.Collections.Generic;
using AmplifyMotion;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020021C2 RID: 8642
public class Class3637 : MotionState
{
	// Token: 0x06010C35 RID: 68661 RVA: 0x0022E49C File Offset: 0x0022C69C
	public Class3637(AmplifyMotionCamera owner, AmplifyMotionObjectBase obj) : base(owner, obj)
	{
		this.Cloth_0 = this.M_obj.GetComponent<Cloth>();
	}

	// Token: 0x06010C36 RID: 68662 RVA: 0x0022E4B7 File Offset: 0x0022C6B7
	public void method_1(string message)
	{
		if (!Class3637.HashSet_0.Contains(this.M_obj))
		{
			Debug.LogWarning(message);
			Class3637.HashSet_0.Add(this.M_obj);
		}
		this.M_error = true;
	}

	// Token: 0x06010C37 RID: 68663 RVA: 0x0063B764 File Offset: 0x00639964
	public override void vmethod_0()
	{
		if (this.Cloth_0.vertices == null)
		{
			this.method_1(string.Concat(new string[]
			{
				"[AmplifyMotion] Invalid ",
				this.Cloth_0.GetType().Name,
				" vertices in object ",
				this.M_obj.name,
				". Skipping."
			}));
			return;
		}
		Mesh sharedMesh = this.Cloth_0.gameObject.GetComponent<SkinnedMeshRenderer>().sharedMesh;
		if (!(sharedMesh == null) && sharedMesh.vertices != null && sharedMesh.triangles != null)
		{
			base.vmethod_0();
			this.Renderer_0 = this.Cloth_0.gameObject.GetComponent<Renderer>();
			int vertexCount = sharedMesh.vertexCount;
			Vector3[] vertices = sharedMesh.vertices;
			Vector2[] uv = sharedMesh.uv;
			int[] triangles = sharedMesh.triangles;
			this.Int_1 = new int[vertexCount];
			if (this.Cloth_0.vertices.Length == sharedMesh.vertices.Length)
			{
				for (int i = 0; i < vertexCount; i++)
				{
					this.Int_1[i] = i;
				}
			}
			else
			{
				Dictionary<Vector3, int> dictionary = new Dictionary<Vector3, int>();
				int num = 0;
				for (int j = 0; j < vertexCount; j++)
				{
					int num2;
					if (dictionary.TryGetValue(vertices[j], out num2))
					{
						this.Int_1[j] = num2;
					}
					else
					{
						this.Int_1[j] = num;
						dictionary.Add(vertices[j], num++);
					}
				}
			}
			this.Int_0 = vertexCount;
			this.Vector3_0 = new Vector3[this.Int_0];
			this.Vector3_1 = new Vector3[this.Int_0];
			this.Mesh_0 = new Mesh();
			this.Mesh_0.vertices = vertices;
			this.Mesh_0.normals = vertices;
			this.Mesh_0.uv = uv;
			this.Mesh_0.triangles = triangles;
			this.Struct1313_0 = base.method_0(this.Renderer_0.sharedMaterials);
			this.Bool_1 = false;
			return;
		}
		this.method_1("[AmplifyMotion] Invalid Mesh on Cloth-enabled object " + this.M_obj.name);
	}

	// Token: 0x06010C38 RID: 68664 RVA: 0x0022E4E9 File Offset: 0x0022C6E9
	public override void vmethod_1()
	{
		UnityEngine.Object.Destroy(this.Mesh_0);
	}

	// Token: 0x06010C39 RID: 68665 RVA: 0x0063B974 File Offset: 0x00639B74
	public override void vmethod_3(CommandBuffer updateCB, bool starting)
	{
		if (!this.M_initialized)
		{
			this.vmethod_0();
			return;
		}
		if (!starting && this.Bool_1)
		{
			this.Struct1314_0 = this.Struct1314_1;
		}
		bool isVisible = this.Renderer_0.isVisible;
		if (!this.M_error && (isVisible || starting) && !starting && this.Bool_1)
		{
			Array.Copy(this.Vector3_1, this.Vector3_0, this.Int_0);
		}
		this.Struct1314_1 = Matrix4x4.TRS(this.M_transform.position, this.M_transform.rotation, Vector3.one);
		if (starting || !this.Bool_1)
		{
			this.Struct1314_0 = this.Struct1314_1;
		}
		this.Bool_0 = starting;
		this.Bool_1 = isVisible;
	}

	// Token: 0x06010C3A RID: 68666 RVA: 0x0063BA34 File Offset: 0x00639C34
	public override void vmethod_4(Camera camera, CommandBuffer renderCB, float scale, Quality quality)
	{
		if (this.M_initialized && !this.M_error && this.Renderer_0.isVisible)
		{
			bool flag;
			int num = (flag = ((this.M_owner.Instance.CullingMask & 1 << this.M_obj.gameObject.layer) != 0)) ? this.M_owner.Instance.method_1(this.M_obj.gameObject) : 255;
			Vector3[] vertices = this.Cloth_0.vertices;
			for (int i = 0; i < this.Int_0; i++)
			{
				this.Vector3_1[i] = vertices[this.Int_1[i]];
			}
			if (this.Bool_0 || !this.Bool_1)
			{
				Array.Copy(this.Vector3_1, this.Vector3_0, this.Int_0);
			}
			this.Mesh_0.vertices = this.Vector3_1;
			this.Mesh_0.normals = this.Vector3_0;
			Matrix4x4 value;
			if (this.M_obj.Boolean_0)
			{
				value = this.M_owner.PrevViewProjMatrixRT * this.Struct1314_1;
			}
			else
			{
				value = this.M_owner.PrevViewProjMatrixRT * this.Struct1314_0;
			}
			renderCB.SetGlobalMatrix("_AM_MATRIX_PREV_MVP", value);
			renderCB.SetGlobalFloat("_AM_OBJECT_ID", (float)num * 0.003921569f);
			renderCB.SetGlobalFloat("_AM_MOTION_SCALE", flag ? scale : 0f);
			int num2 = (quality == Quality.Mobile) ? 0 : 2;
			for (int j = 0; j < this.Struct1313_0.Length; j++)
			{
				MotionState.Struct1313 @struct = this.Struct1313_0[j];
				int shaderPass = num2 + (@struct.coverage ? 1 : 0);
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
				renderCB.DrawMesh(this.Mesh_0, this.Struct1314_1, this.M_owner.Instance.Material_3, j, shaderPass, @struct.propertyBlock);
			}
		}
	}

	// Token: 0x0400CD88 RID: 52616
	[NonSerialized]
	public Cloth Cloth_0;

	// Token: 0x0400CD89 RID: 52617
	[NonSerialized]
	public Renderer Renderer_0;

	// Token: 0x0400CD8A RID: 52618
	[NonSerialized]
	public MotionState.Struct1314 Struct1314_0;

	// Token: 0x0400CD8B RID: 52619
	[NonSerialized]
	public MotionState.Struct1314 Struct1314_1;

	// Token: 0x0400CD8C RID: 52620
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400CD8D RID: 52621
	[NonSerialized]
	public int[] Int_1;

	// Token: 0x0400CD8E RID: 52622
	[NonSerialized]
	public Vector3[] Vector3_0;

	// Token: 0x0400CD8F RID: 52623
	[NonSerialized]
	public Vector3[] Vector3_1;

	// Token: 0x0400CD90 RID: 52624
	[NonSerialized]
	public Mesh Mesh_0;

	// Token: 0x0400CD91 RID: 52625
	[NonSerialized]
	public MotionState.Struct1313[] Struct1313_0;

	// Token: 0x0400CD92 RID: 52626
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400CD93 RID: 52627
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400CD94 RID: 52628
	[NonSerialized]
	public static HashSet<AmplifyMotionObjectBase> HashSet_0 = new HashSet<AmplifyMotionObjectBase>();
}
