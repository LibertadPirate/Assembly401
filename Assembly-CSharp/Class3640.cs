using System;
using System.Collections.Generic;
using AmplifyMotion;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020021C6 RID: 8646
public class Class3640 : MotionState
{
	// Token: 0x06010C64 RID: 68708 RVA: 0x0022E6CB File Offset: 0x0022C8CB
	public Class3640(AmplifyMotionCamera owner, AmplifyMotionObjectBase obj) : base(owner, obj)
	{
		this.MeshRenderer_0 = this.M_obj.GetComponent<MeshRenderer>();
	}

	// Token: 0x06010C65 RID: 68709 RVA: 0x0022E6E6 File Offset: 0x0022C8E6
	public void method_1(string message)
	{
		if (!Class3640.HashSet_0.Contains(this.M_obj))
		{
			Debug.LogWarning(message);
			Class3640.HashSet_0.Add(this.M_obj);
		}
		this.M_error = true;
	}

	// Token: 0x06010C66 RID: 68710 RVA: 0x0063DEC0 File Offset: 0x0063C0C0
	public override void vmethod_0()
	{
		MeshFilter component = this.M_obj.GetComponent<MeshFilter>();
		if (!(component == null) && !(component.mesh == null))
		{
			base.vmethod_0();
			this.Mesh_0 = component.mesh;
			this.Struct1313_0 = base.method_0(this.MeshRenderer_0.sharedMaterials);
			this.Bool_0 = false;
			return;
		}
		this.method_1("[AmplifyMotion] Invalid MeshFilter/Mesh in object " + this.M_obj.name + ". Skipping.");
	}

	// Token: 0x06010C67 RID: 68711 RVA: 0x0063DF44 File Offset: 0x0063C144
	public override void vmethod_3(CommandBuffer updateCB, bool starting)
	{
		if (!this.M_initialized)
		{
			this.vmethod_0();
			return;
		}
		if (!starting && this.Bool_0)
		{
			this.Struct1314_0 = this.Struct1314_1;
		}
		this.Struct1314_1 = this.M_transform.localToWorldMatrix;
		this.m_moved = true;
		if (!this.M_owner.Overlay)
		{
			this.m_moved = (starting || MotionState.smethod_0(this.Struct1314_1, this.Struct1314_0));
		}
		if (starting || !this.Bool_0)
		{
			this.Struct1314_0 = this.Struct1314_1;
		}
		this.Bool_0 = this.MeshRenderer_0.isVisible;
	}

	// Token: 0x06010C68 RID: 68712 RVA: 0x0063DFE8 File Offset: 0x0063C1E8
	public override void vmethod_4(Camera camera, CommandBuffer renderCB, float scale, Quality quality)
	{
		bool flag;
		if (this.M_initialized && !this.M_error && this.MeshRenderer_0.isVisible && (!(flag = ((this.M_owner.Instance.CullingMask & 1 << this.M_obj.gameObject.layer) != 0)) || (flag && this.m_moved)))
		{
			int num = flag ? this.M_owner.Instance.method_1(this.M_obj.gameObject) : 255;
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
			for (int i = 0; i < this.Struct1313_0.Length; i++)
			{
				MotionState.Struct1313 @struct = this.Struct1313_0[i];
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
				renderCB.DrawMesh(this.Mesh_0, this.M_transform.localToWorldMatrix, this.M_owner.Instance.Material_1, i, shaderPass, @struct.propertyBlock);
			}
		}
	}

	// Token: 0x0400CDCD RID: 52685
	[NonSerialized]
	public MeshRenderer MeshRenderer_0;

	// Token: 0x0400CDCE RID: 52686
	[NonSerialized]
	public MotionState.Struct1314 Struct1314_0;

	// Token: 0x0400CDCF RID: 52687
	[NonSerialized]
	public MotionState.Struct1314 Struct1314_1;

	// Token: 0x0400CDD0 RID: 52688
	[NonSerialized]
	public Mesh Mesh_0;

	// Token: 0x0400CDD1 RID: 52689
	[NonSerialized]
	public MotionState.Struct1313[] Struct1313_0;

	// Token: 0x0400CDD2 RID: 52690
	public bool m_moved;

	// Token: 0x0400CDD3 RID: 52691
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400CDD4 RID: 52692
	[NonSerialized]
	public static HashSet<AmplifyMotionObjectBase> HashSet_0 = new HashSet<AmplifyMotionObjectBase>();
}
