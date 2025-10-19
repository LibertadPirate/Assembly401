using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChartAndGraph
{
	// Token: 0x02000EE7 RID: 3815
	public class ChartMaterialController : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
	{
		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x060075EE RID: 30190 RVA: 0x001C70A1 File Offset: 0x001C52A1
		// (set) Token: 0x060075EF RID: 30191 RVA: 0x001C70A9 File Offset: 0x001C52A9
		public ChartDynamicMaterial ChartDynamicMaterial_0
		{
			get
			{
				return this.materials;
			}
			set
			{
				this.materials = value;
				if (this.materials != null)
				{
					if (this.materials.Normal == null)
					{
						this.method_1();
						return;
					}
					this.method_0(this.materials.Normal, null);
				}
			}
		}

		// Token: 0x060075F0 RID: 30192 RVA: 0x00457978 File Offset: 0x00455B78
		public void method_0(Material m, Material fallback)
		{
			if (this.renderer_0 == null)
			{
				this.renderer_0 = base.GetComponent<Renderer>();
			}
			if (this.renderer_0 != null)
			{
				GClass1664.smethod_12(this.renderer_0, m, fallback);
				return;
			}
			if (this.graphic_0 == null)
			{
				this.graphic_0 = base.GetComponent<Graphic>();
			}
			if (this.material_0 == null)
			{
				this.material_0 = new Material(this.materials.Normal);
				this.material_0.hideFlags = HideFlags.DontSave;
			}
			if (this.graphic_0 != null)
			{
				this.graphic_0.material = this.material_0;
			}
		}

		// Token: 0x060075F1 RID: 30193 RVA: 0x001C70E6 File Offset: 0x001C52E6
		public void method_1()
		{
			if (!ChartMaterialController.bool_0)
			{
				Debug.LogWarning("null material are not allowed");
				ChartMaterialController.bool_0 = true;
			}
		}

		// Token: 0x060075F2 RID: 30194 RVA: 0x001C70FF File Offset: 0x001C52FF
		public void Start()
		{
			this.chartItemMaterialLerpEffect_0 = base.GetComponent<ChartItemMaterialLerpEffect>();
			this.Refresh();
		}

		// Token: 0x060075F3 RID: 30195 RVA: 0x001C7113 File Offset: 0x001C5313
		public int method_2()
		{
			if (this.nullable_0 == null)
			{
				this.nullable_0 = new int?(Shader.PropertyToID("_Combine"));
			}
			return this.nullable_0.Value;
		}

		// Token: 0x060075F4 RID: 30196 RVA: 0x001C7142 File Offset: 0x001C5342
		public void TriggerOn()
		{
			this.bool_1 = true;
			this.Refresh();
		}

		// Token: 0x060075F5 RID: 30197 RVA: 0x001C7151 File Offset: 0x001C5351
		public void TriggerOff()
		{
			this.bool_1 = false;
			this.Refresh();
		}

		// Token: 0x060075F6 RID: 30198 RVA: 0x001C7160 File Offset: 0x001C5360
		public void OnMouseEnter()
		{
			if (!this.HandleEvents)
			{
				return;
			}
			this.bool_1 = true;
			this.Refresh();
		}

		// Token: 0x060075F7 RID: 30199 RVA: 0x001C7178 File Offset: 0x001C5378
		public void OnMouseExit()
		{
			if (!this.HandleEvents)
			{
				return;
			}
			this.bool_1 = false;
			this.Refresh();
		}

		// Token: 0x060075F8 RID: 30200 RVA: 0x001C7190 File Offset: 0x001C5390
		public void OnMouseDown()
		{
			if (!this.HandleEvents)
			{
				return;
			}
			this.bool_2 = true;
			this.Refresh();
		}

		// Token: 0x060075F9 RID: 30201 RVA: 0x001C71A8 File Offset: 0x001C53A8
		public void OnMouseUp()
		{
			if (!this.HandleEvents)
			{
				return;
			}
			this.bool_2 = false;
			this.Refresh();
		}

		// Token: 0x060075FA RID: 30202 RVA: 0x00457A28 File Offset: 0x00455C28
		public void Update()
		{
			if (this.chartItemMaterialLerpEffect_0 != null && this.bool_3)
			{
				this.float_0 += Time.deltaTime;
				if (this.float_0 > this.chartItemMaterialLerpEffect_0.LerpTime)
				{
					this.method_5(this.color_0);
					return;
				}
				this.method_5(Color.Lerp(this.color_1, this.color_0, this.float_0 / this.chartItemMaterialLerpEffect_0.LerpTime));
			}
		}

		// Token: 0x060075FB RID: 30203 RVA: 0x001C71C0 File Offset: 0x001C53C0
		public Color method_3(Material m)
		{
			if (m.HasProperty(this.method_2()))
			{
				return m.GetColor(this.method_2());
			}
			return m.color;
		}

		// Token: 0x060075FC RID: 30204 RVA: 0x001C71E3 File Offset: 0x001C53E3
		public void method_4(Material m, Color c)
		{
			if (m.HasProperty(this.method_2()))
			{
				m.SetColor(this.method_2(), c);
				return;
			}
			m.color = c;
		}

		// Token: 0x060075FD RID: 30205 RVA: 0x00457AA8 File Offset: 0x00455CA8
		public void method_5(Color c)
		{
			if (this.renderer_0 == null)
			{
				this.renderer_0 = base.GetComponent<Renderer>();
			}
			if (!(this.renderer_0 != null))
			{
				if (this.graphic_0 == null)
				{
					this.graphic_0 = base.GetComponent<Graphic>();
				}
				if (this.graphic_0 != null)
				{
					if (this.material_0 == null)
					{
						this.material_0 = new Material(this.materials.Normal);
						this.material_0.hideFlags = HideFlags.DontSave;
						this.graphic_0.material = this.material_0;
					}
					if (this.graphic_0.material != this.material_0)
					{
						this.graphic_0.material = this.material_0;
					}
					this.method_4(this.material_0, c);
					if (c == this.method_3(this.materials.Normal) && !this.bool_1 && !this.bool_2)
					{
						this.bool_3 = false;
						this.graphic_0.material = this.materials.Normal;
					}
				}
				return;
			}
			if (c == this.method_3(this.materials.Normal) && !this.bool_1 && !this.bool_2)
			{
				GClass1664.SafeDestroy(this.renderer_0.material);
				this.renderer_0.material = null;
				this.renderer_0.sharedMaterial = this.materials.Normal;
				this.bool_3 = false;
				return;
			}
			this.method_4(this.renderer_0.material, c);
		}

		// Token: 0x060075FE RID: 30206 RVA: 0x00457C3C File Offset: 0x00455E3C
		public void method_6(Color c)
		{
			if (GClass1664.Boolean_0)
			{
				return;
			}
			if (c == Color.clear)
			{
				c = this.method_3(this.materials.Normal);
			}
			if (this.chartItemMaterialLerpEffect_0 == null)
			{
				this.method_5(c);
				return;
			}
			if (this.material_0 == null)
			{
				this.material_0 = new Material(this.materials.Normal);
				this.material_0.hideFlags = HideFlags.DontSave;
				if (this.graphic_0 != null)
				{
					this.graphic_0.material = this.material_0;
				}
			}
			if (this.renderer_0 != null)
			{
				this.color_1 = this.method_3(this.renderer_0.material);
			}
			else if (this.graphic_0 != null && this.material_0 != null)
			{
				this.color_1 = this.method_3(this.material_0);
			}
			else
			{
				this.color_1 = this.method_3(this.materials.Normal);
			}
			this.color_0 = c;
			this.bool_3 = true;
			this.float_0 = 0f;
		}

		// Token: 0x060075FF RID: 30207 RVA: 0x001C7208 File Offset: 0x001C5408
		public void OnDestroy()
		{
			if (this.renderer_0 != null)
			{
				GClass1664.SafeDestroy(this.renderer_0.material);
			}
			GClass1664.SafeDestroy(this.material_0);
		}

		// Token: 0x06007600 RID: 30208 RVA: 0x00457D60 File Offset: 0x00455F60
		public void Refresh()
		{
			if (this.ChartDynamicMaterial_0 == null || this.materials.Normal == null)
			{
				return;
			}
			if (!this.bool_1)
			{
				this.method_6(Color.clear);
				return;
			}
			if (this.bool_2 && !(this.ChartDynamicMaterial_0.Selected == Color.clear))
			{
				this.method_6(this.materials.Selected);
				return;
			}
			this.method_6(this.materials.Hover);
		}

		// Token: 0x06007601 RID: 30209 RVA: 0x001C7233 File Offset: 0x001C5433
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.OnMouseEnter();
		}

		// Token: 0x06007602 RID: 30210 RVA: 0x001C723B File Offset: 0x001C543B
		public void OnPointerExit(PointerEventData eventData)
		{
			this.OnMouseExit();
		}

		// Token: 0x06007603 RID: 30211 RVA: 0x001C7243 File Offset: 0x001C5443
		public void OnPointerDown(PointerEventData eventData)
		{
			this.OnMouseDown();
		}

		// Token: 0x06007604 RID: 30212 RVA: 0x001C724B File Offset: 0x001C544B
		public void OnPointerUp(PointerEventData eventData)
		{
			this.OnMouseUp();
		}

		// Token: 0x040064FA RID: 25850
		private static bool bool_0;

		// Token: 0x040064FB RID: 25851
		public bool HandleEvents = true;

		// Token: 0x040064FC RID: 25852
		[SerializeField]
		private ChartDynamicMaterial materials;

		// Token: 0x040064FD RID: 25853
		internal ChartItemMaterialLerpEffect chartItemMaterialLerpEffect_0;

		// Token: 0x040064FE RID: 25854
		private Color color_0 = Color.clear;

		// Token: 0x040064FF RID: 25855
		private Color color_1;

		// Token: 0x04006500 RID: 25856
		private Renderer renderer_0;

		// Token: 0x04006501 RID: 25857
		private Material material_0;

		// Token: 0x04006502 RID: 25858
		private Graphic graphic_0;

		// Token: 0x04006503 RID: 25859
		private bool bool_1;

		// Token: 0x04006504 RID: 25860
		private bool bool_2;

		// Token: 0x04006505 RID: 25861
		private int? nullable_0;

		// Token: 0x04006506 RID: 25862
		private float float_0;

		// Token: 0x04006507 RID: 25863
		private bool bool_3;
	}
}
