using System;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph.Axis
{
	// Token: 0x02000F1A RID: 3866
	[RequireComponent(typeof(CanvasRenderer))]
	[ExecuteInEditMode]
	public class CanvasAxisGenerator : Image, GInterface164
	{
		// Token: 0x06007845 RID: 30789 RVA: 0x00460BE8 File Offset: 0x0045EDE8
		public override void OnPopulateMesh(VertexHelper vh)
		{
			base.OnPopulateMesh(vh);
			vh.Clear();
			if (!(this.axisBase_0 == null) && !(this.anyChart_0 == null))
			{
				Class1082 mesh = new Class1082(vh);
				this.method_0(mesh);
				return;
			}
		}

		// Token: 0x06007846 RID: 30790 RVA: 0x00460C30 File Offset: 0x0045EE30
		public void method_0(Class1082 mesh)
		{
			mesh.Orientation = this.chartOrientation_0;
			if (this.bool_0)
			{
				this.axisBase_0.method_8(this.double_0, this.anyChart_0, base.transform, mesh, this.chartOrientation_0);
				return;
			}
			this.axisBase_0.method_10(this.double_0, this.anyChart_0, base.transform, mesh, this.chartOrientation_0);
		}

		// Token: 0x06007847 RID: 30791 RVA: 0x00460C9C File Offset: 0x0045EE9C
		public override void OnPopulateMesh(Mesh m)
		{
			m.Clear();
			if (!(this.axisBase_0 == null) && !(this.anyChart_0 == null))
			{
				GClass1670 gclass = new GClass1670(true);
				gclass.Orientation = this.chartOrientation_0;
				if (this.bool_0)
				{
					this.axisBase_0.method_10(this.double_0, this.anyChart_0, base.transform, gclass, this.chartOrientation_0);
				}
				else
				{
					this.axisBase_0.method_8(this.double_0, this.anyChart_0, base.transform, gclass, this.chartOrientation_0);
				}
				gclass.ApplyToMesh(m);
				return;
			}
		}

		// Token: 0x06007848 RID: 30792 RVA: 0x00460D38 File Offset: 0x0045EF38
		public override void UpdateMaterial()
		{
			base.UpdateMaterial();
			if (this.material == null)
			{
				return;
			}
			if (this.material.mainTexture != null)
			{
				base.canvasRenderer.SetTexture(this.material.mainTexture);
			}
			base.canvasRenderer.SetColor(Color.white);
		}

		// Token: 0x06007849 RID: 30793 RVA: 0x001C8AB8 File Offset: 0x001C6CB8
		public override void OnDestroy()
		{
			base.OnDestroy();
			if (this.material_0 != null)
			{
				GClass1664.SafeDestroy(this.material_0);
			}
		}

		// Token: 0x0600784A RID: 30794 RVA: 0x00460D94 File Offset: 0x0045EF94
		public float method_1(MaterialTiling tiling)
		{
			if (tiling.EnableTiling && tiling.TileFactor > 0f)
			{
				ChartDivisionInfo info = this.axisBase_0.MainDivisions;
				if (this.bool_0)
				{
					info = this.axisBase_0.SubDivisions;
				}
				return GClass1664.smethod_6(this.anyChart_0, this.chartOrientation_0, info) / tiling.TileFactor;
			}
			return 1f;
		}

		// Token: 0x0600784B RID: 30795 RVA: 0x00460DF8 File Offset: 0x0045EFF8
		public void SetAxis(double scrollOffset, AnyChart parent, AxisBase axis, ChartOrientation axisOrientation, bool isSubDivisions)
		{
			this.double_0 = scrollOffset;
			this.raycastTarget = false;
			this.color = Color.white;
			this.axisBase_0 = axis;
			this.anyChart_0 = parent;
			this.bool_0 = isSubDivisions;
			this.chartOrientation_0 = axisOrientation;
			if (this.class1082_0 == null)
			{
				this.class1082_0 = new Class1082(true);
				this.class1082_0.RecycleText = true;
			}
			this.class1082_0.Clear();
			if (this.bool_0)
			{
				this.axisBase_0.method_10(this.double_0, this.anyChart_0, base.transform, this.class1082_0, this.chartOrientation_0);
			}
			else
			{
				this.axisBase_0.method_8(this.double_0, this.anyChart_0, base.transform, this.class1082_0, this.chartOrientation_0);
			}
			if (this.class1082_0.TextObjects != null)
			{
				foreach (BillboardText billboard in this.class1082_0.TextObjects)
				{
					((IInternalUse)parent).InternalTextController.AddText(billboard);
				}
			}
			base.canvasRenderer.materialCount = 1;
			if (this.material_0 != null)
			{
				GClass1664.SafeDestroy(this.material_0);
			}
			float value = 1f;
			if (isSubDivisions)
			{
				if (axis.SubDivisions.Material != null)
				{
					this.material_0 = new Material(this.material_1 = axis.SubDivisions.Material);
					this.material_0.hideFlags = HideFlags.DontSave;
					this.material = this.material_0;
					value = this.method_1(axis.SubDivisions.MaterialTiling);
				}
			}
			else if (axis.MainDivisions.Material != null)
			{
				this.material_0 = new Material(this.material_1 = axis.MainDivisions.Material);
				this.material_0.hideFlags = HideFlags.DontSave;
				this.material = this.material_0;
				value = this.method_1(axis.MainDivisions.MaterialTiling);
			}
			this.float_0 = value;
			if (this.material_0 != null && this.material_0.HasProperty("_ChartTiling"))
			{
				this.material_0.SetFloat(CanvasAxisGenerator.int_0, value);
			}
			this.SetAllDirty();
			this.Rebuild(CanvasUpdate.PreRender);
			this.class1082_0.DestoryRecycled();
		}

		// Token: 0x0600784C RID: 30796 RVA: 0x00461060 File Offset: 0x0045F260
		public virtual void Update()
		{
			if (this.material_1 != null && this.material_0 != null && this.material_0.HasProperty("_ChartTiling"))
			{
				if (this.material_0 != this.material_1)
				{
					this.material_0.CopyPropertiesFromMaterial(this.material_1);
				}
				this.material_0.SetFloat(CanvasAxisGenerator.int_0, this.float_0);
			}
		}

		// Token: 0x0600784D RID: 30797 RVA: 0x001C8AD9 File Offset: 0x001C6CD9
		public GameObject GetGameObject()
		{
			return base.gameObject;
		}

		// Token: 0x0600784E RID: 30798 RVA: 0x001C8AE1 File Offset: 0x001C6CE1
		public UnityEngine.Object This()
		{
			return this;
		}

		// Token: 0x040065CA RID: 26058
		private MeshRenderer meshRenderer_0;

		// Token: 0x040065CB RID: 26059
		private MeshFilter meshFilter_0;

		// Token: 0x040065CC RID: 26060
		private Mesh mesh_0;

		// Token: 0x040065CD RID: 26061
		private AxisBase axisBase_0;

		// Token: 0x040065CE RID: 26062
		private AnyChart anyChart_0;

		// Token: 0x040065CF RID: 26063
		private ChartOrientation chartOrientation_0;

		// Token: 0x040065D0 RID: 26064
		private bool bool_0;

		// Token: 0x040065D1 RID: 26065
		private Material material_0;

		// Token: 0x040065D2 RID: 26066
		private Material material_1;

		// Token: 0x040065D3 RID: 26067
		private Class1082 class1082_0;

		// Token: 0x040065D4 RID: 26068
		private float float_0 = 1f;

		// Token: 0x040065D5 RID: 26069
		private double double_0;

		// Token: 0x040065D6 RID: 26070
		private static readonly int int_0 = Shader.PropertyToID("_ChartTiling");
	}
}
