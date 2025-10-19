using System;

namespace UnityEngine.UI.Extensions
{
	// Token: 0x020009CE RID: 2510
	[ExecuteInEditMode]
	public class SoftMask : MonoBehaviour
	{
		// Token: 0x06005238 RID: 21048 RVA: 0x003D38E8 File Offset: 0x003D1AE8
		public void Start()
		{
			this.rectTransform_0 = (base.transform as RectTransform);
			if (!this.MaskArea)
			{
				this.MaskArea = this.rectTransform_0;
			}
			if (this.ImageMaskShader == null)
			{
				this.ImageMaskShader = GClass872.Find("UI Extensions/SoftMask");
			}
			if (base.GetComponent<Graphic>() != null)
			{
				this.material_0 = new Material(this.ImageMaskShader);
				base.GetComponent<Graphic>().material = this.material_0;
			}
			if (this.CascadeToALLChildren)
			{
				for (int i = 0; i < base.transform.childCount; i++)
				{
					this.method_0(base.transform.GetChild(i));
				}
			}
			this.bool_0 = (this.material_0 == null);
		}

		// Token: 0x06005239 RID: 21049 RVA: 0x003D39B0 File Offset: 0x003D1BB0
		public void method_0(Transform t)
		{
			SoftMask softMask = t.gameObject.GetComponent<SoftMask>();
			if (softMask == null)
			{
				softMask = t.gameObject.AddComponent<SoftMask>();
			}
			softMask.MaskArea = this.MaskArea;
			softMask.AlphaMask = this.AlphaMask;
			softMask.CutOff = this.CutOff;
			softMask.HardBlend = this.HardBlend;
			softMask.FlipAlphaMask = this.FlipAlphaMask;
			softMask.maskScalingRect = this.maskScalingRect;
			softMask.DontClipMaskScalingRect = this.DontClipMaskScalingRect;
			softMask.CascadeToALLChildren = this.CascadeToALLChildren;
		}

		// Token: 0x0600523A RID: 21050 RVA: 0x003D3A40 File Offset: 0x003D1C40
		public void method_1()
		{
			Transform transform = base.transform;
			int num = 100;
			int num2 = 0;
			while (this.canvas_0 == null && num2 < num)
			{
				this.canvas_0 = transform.gameObject.GetComponent<Canvas>();
				if (this.canvas_0 == null)
				{
					transform = transform.parent;
				}
				num2++;
			}
		}

		// Token: 0x0600523B RID: 21051 RVA: 0x001AED6C File Offset: 0x001ACF6C
		public void Update()
		{
			this.method_2();
		}

		// Token: 0x0600523C RID: 21052 RVA: 0x003D3A98 File Offset: 0x003D1C98
		public void method_2()
		{
			if (this.bool_0)
			{
				return;
			}
			this.rect_0 = this.MaskArea.rect;
			this.rect_1 = this.rectTransform_0.rect;
			if (this.maskScalingRect != null)
			{
				this.rect_0 = this.maskScalingRect.rect;
			}
			if (this.maskScalingRect != null)
			{
				this.vector2_6 = this.rectTransform_0.transform.InverseTransformPoint(this.maskScalingRect.transform.TransformPoint(this.maskScalingRect.rect.center));
			}
			else
			{
				this.vector2_6 = this.rectTransform_0.transform.InverseTransformPoint(this.MaskArea.transform.TransformPoint(this.MaskArea.rect.center));
			}
			this.vector2_6 += this.rectTransform_0.transform.InverseTransformPoint(this.rectTransform_0.transform.position) - this.rectTransform_0.rect.center;
			this.vector2_0 = new Vector2(this.rect_0.width / this.rect_1.width, this.rect_0.height / this.rect_1.height);
			this.vector2_1 = this.vector2_6;
			this.vector2_2 = this.vector2_1;
			this.vector2_4 = new Vector2(this.rect_0.width, this.rect_0.height) * 0.5f;
			this.vector2_1 -= this.vector2_4;
			this.vector2_2 += this.vector2_4;
			this.vector2_1 = new Vector2(this.vector2_1.x / this.rect_1.width, this.vector2_1.y / this.rect_1.height) + this.vector2_5;
			this.vector2_2 = new Vector2(this.vector2_2.x / this.rect_1.width, this.vector2_2.y / this.rect_1.height) + this.vector2_5;
			this.material_0.SetFloat(SoftMask.int_0, (float)(this.HardBlend ? 1 : 0));
			this.material_0.SetVector(SoftMask.int_1, this.vector2_1);
			this.material_0.SetVector(SoftMask.int_2, this.vector2_2);
			this.material_0.SetInt(SoftMask.int_3, this.FlipAlphaMask ? 1 : 0);
			this.material_0.SetTexture(SoftMask.int_4, this.AlphaMask);
			this.material_0.SetVector(SoftMask.int_5, this.vector2_0);
			this.material_0.SetInt(SoftMask.int_6, (!this.DontClipMaskScalingRect || !(this.maskScalingRect != null)) ? 0 : 1);
			this.material_0.SetFloat(SoftMask.int_7, this.CutOff);
		}

		// Token: 0x0400489C RID: 18588
		private Material material_0;

		// Token: 0x0400489D RID: 18589
		private Canvas canvas_0;

		// Token: 0x0400489E RID: 18590
		public Shader ImageMaskShader;

		// Token: 0x0400489F RID: 18591
		[Tooltip("The area that is to be used as the container.")]
		public RectTransform MaskArea;

		// Token: 0x040048A0 RID: 18592
		private RectTransform rectTransform_0;

		// Token: 0x040048A1 RID: 18593
		[Tooltip("A Rect Transform that can be used to scale and move the mask - Does not apply to Text UI Components being masked")]
		public RectTransform maskScalingRect;

		// Token: 0x040048A2 RID: 18594
		[Tooltip("Texture to be used to do the soft alpha")]
		public Texture AlphaMask;

		// Token: 0x040048A3 RID: 18595
		[Tooltip("At what point to apply the alpha min range 0-1")]
		[Range(0f, 1f)]
		public float CutOff;

		// Token: 0x040048A4 RID: 18596
		[Tooltip("Implement a hard blend based on the Cutoff")]
		public bool HardBlend;

		// Token: 0x040048A5 RID: 18597
		[Tooltip("Flip the masks alpha value")]
		public bool FlipAlphaMask;

		// Token: 0x040048A6 RID: 18598
		[Tooltip("If Mask Scaling Rect is given and this value is true, the area around the mask will not be clipped")]
		public bool DontClipMaskScalingRect;

		// Token: 0x040048A7 RID: 18599
		[Tooltip("If set to true, this mask is applied to all child Graphic objects belonging to this object.")]
		public bool CascadeToALLChildren;

		// Token: 0x040048A8 RID: 18600
		private Vector3[] vector3_0;

		// Token: 0x040048A9 RID: 18601
		private Vector2 vector2_0;

		// Token: 0x040048AA RID: 18602
		private Vector2 vector2_1;

		// Token: 0x040048AB RID: 18603
		private Vector2 vector2_2 = Vector2.one;

		// Token: 0x040048AC RID: 18604
		private Vector2 vector2_3;

		// Token: 0x040048AD RID: 18605
		private Vector2 vector2_4;

		// Token: 0x040048AE RID: 18606
		private Vector2 vector2_5 = new Vector2(0.5f, 0.5f);

		// Token: 0x040048AF RID: 18607
		private bool bool_0;

		// Token: 0x040048B0 RID: 18608
		private Rect rect_0;

		// Token: 0x040048B1 RID: 18609
		private Rect rect_1;

		// Token: 0x040048B2 RID: 18610
		private Vector2 vector2_6;

		// Token: 0x040048B3 RID: 18611
		private static readonly int int_0 = Shader.PropertyToID("_HardBlend");

		// Token: 0x040048B4 RID: 18612
		private static readonly int int_1 = Shader.PropertyToID("_Min");

		// Token: 0x040048B5 RID: 18613
		private static readonly int int_2 = Shader.PropertyToID("_Max");

		// Token: 0x040048B6 RID: 18614
		private static readonly int int_3 = Shader.PropertyToID("_FlipAlphaMask");

		// Token: 0x040048B7 RID: 18615
		private static readonly int int_4 = Shader.PropertyToID("_AlphaMask");

		// Token: 0x040048B8 RID: 18616
		private static readonly int int_5 = Shader.PropertyToID("_AlphaUV");

		// Token: 0x040048B9 RID: 18617
		private static readonly int int_6 = Shader.PropertyToID("_NoOuterClip");

		// Token: 0x040048BA RID: 18618
		private static readonly int int_7 = Shader.PropertyToID("_CutOff");
	}
}
