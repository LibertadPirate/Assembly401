using System;
using UnityEngine;

namespace ChartAndGraph.Axis
{
	// Token: 0x02000F19 RID: 3865
	[RequireComponent(typeof(MeshRenderer))]
	[RequireComponent(typeof(MeshFilter))]
	[ExecuteInEditMode]
	public class AxisGenerator : MonoBehaviour, GInterface164
	{
		// Token: 0x0600783D RID: 30781 RVA: 0x001C8A70 File Offset: 0x001C6C70
		public void OnDestroy()
		{
			GClass1664.smethod_13(null, ref this.mesh_0);
			GClass1664.SafeDestroy(this.material_0);
		}

		// Token: 0x0600783E RID: 30782 RVA: 0x004608AC File Offset: 0x0045EAAC
		public float method_0(AnyChart parent, ChartOrientation orientation, ChartDivisionInfo inf)
		{
			MaterialTiling materialTiling = inf.MaterialTiling;
			if (materialTiling.EnableTiling && materialTiling.TileFactor > 0f)
			{
				float num = Math.Abs(GClass1664.smethod_6(parent, orientation, inf));
				float num2 = GClass1664.smethod_4(parent, orientation);
				float num3 = GClass1664.smethod_5(parent, orientation, inf);
				if (!inf.MarkBackLength.Automatic)
				{
					num2 = inf.MarkBackLength.Value;
				}
				if (num2 != 0f && num3 > 0f)
				{
					num += Math.Abs(num2) + Math.Abs(num3);
				}
				return num / materialTiling.TileFactor;
			}
			return 1f;
		}

		// Token: 0x0600783F RID: 30783 RVA: 0x0046093C File Offset: 0x0045EB3C
		public void SetAxis(double scrollOffset, AnyChart parent, AxisBase axis, ChartOrientation axisOrientation, bool isSubDivisions)
		{
			this.axisBase_0 = axis;
			if (this.gclass1670_0 == null)
			{
				this.gclass1670_0 = new GClass1670(2);
				this.gclass1670_0.RecycleText = true;
			}
			this.gclass1670_0.Clear();
			this.gclass1670_0.Orientation = axisOrientation;
			this.axisBase_0 = axis;
			if (isSubDivisions)
			{
				axis.method_8(scrollOffset, parent, base.transform, this.gclass1670_0, axisOrientation);
			}
			else
			{
				axis.method_10(scrollOffset, parent, base.transform, this.gclass1670_0, axisOrientation);
			}
			if (this.gclass1670_0.TextObjects != null)
			{
				foreach (BillboardText billboard in this.gclass1670_0.TextObjects)
				{
					((IInternalUse)parent).InternalTextController.AddText(billboard);
				}
			}
			Mesh mesh = this.gclass1670_0.Generate(this.mesh_1);
			this.mesh_1 = mesh;
			mesh.hideFlags = HideFlags.DontSave;
			if (this.meshFilter_0 == null)
			{
				this.meshFilter_0 = base.GetComponent<MeshFilter>();
			}
			this.meshFilter_0.sharedMesh = mesh;
			MeshCollider component = base.GetComponent<MeshCollider>();
			if (component != null)
			{
				component.sharedMesh = mesh;
			}
			GClass1664.smethod_13(mesh, ref this.mesh_0);
			MeshRenderer component2 = base.GetComponent<MeshRenderer>();
			if (component2 != null)
			{
				Material material = this.axisBase_0.MainDivisions.Material;
				float num = this.method_0(parent, axisOrientation, this.axisBase_0.MainDivisions);
				if (isSubDivisions)
				{
					material = this.axisBase_0.SubDivisions.Material;
					num = this.method_0(parent, axisOrientation, this.axisBase_0.SubDivisions);
				}
				this.material_1 = material;
				if (material != null)
				{
					GClass1664.SafeDestroy(this.material_0);
					this.material_0 = new Material(material);
					this.material_0.hideFlags = HideFlags.DontSave;
					component2.sharedMaterial = this.material_0;
					this.float_0 = num;
					if (this.material_0.HasProperty("_ChartTiling"))
					{
						this.material_0.SetFloat(AxisGenerator.int_0, this.float_0);
					}
				}
			}
			this.gclass1670_0.DestoryRecycled();
		}

		// Token: 0x06007840 RID: 30784 RVA: 0x00460B70 File Offset: 0x0045ED70
		public virtual void Update()
		{
			if (this.material_1 != null && this.material_0 != null && this.material_0.HasProperty("_ChartTiling"))
			{
				if (this.material_0 != this.material_1)
				{
					this.material_0.CopyPropertiesFromMaterial(this.material_1);
				}
				this.material_0.SetFloat(AxisGenerator.int_0, this.float_0);
			}
		}

		// Token: 0x06007841 RID: 30785 RVA: 0x001C8A89 File Offset: 0x001C6C89
		public UnityEngine.Object This()
		{
			return this;
		}

		// Token: 0x06007842 RID: 30786 RVA: 0x001C8A8C File Offset: 0x001C6C8C
		public GameObject GetGameObject()
		{
			return base.gameObject;
		}

		// Token: 0x040065C0 RID: 26048
		private MeshRenderer meshRenderer_0;

		// Token: 0x040065C1 RID: 26049
		private MeshFilter meshFilter_0;

		// Token: 0x040065C2 RID: 26050
		private Mesh mesh_0;

		// Token: 0x040065C3 RID: 26051
		private AxisBase axisBase_0;

		// Token: 0x040065C4 RID: 26052
		private Material material_0;

		// Token: 0x040065C5 RID: 26053
		private Material material_1;

		// Token: 0x040065C6 RID: 26054
		private float float_0 = 1f;

		// Token: 0x040065C7 RID: 26055
		private GClass1670 gclass1670_0;

		// Token: 0x040065C8 RID: 26056
		private Mesh mesh_1;

		// Token: 0x040065C9 RID: 26057
		private static readonly int int_0 = Shader.PropertyToID("_ChartTiling");
	}
}
