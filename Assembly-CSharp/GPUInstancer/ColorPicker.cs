using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace GPUInstancer
{
	// Token: 0x02000C36 RID: 3126
	public class ColorPicker : MonoBehaviour
	{
		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x060060CB RID: 24779 RVA: 0x001B89D8 File Offset: 0x001B6BD8
		// (set) Token: 0x060060CC RID: 24780 RVA: 0x001B89E0 File Offset: 0x001B6BE0
		public Color Color
		{
			get
			{
				return this.color_0;
			}
			set
			{
				this.method_1(value);
			}
		}

		// Token: 0x060060CD RID: 24781 RVA: 0x001B89E9 File Offset: 0x001B6BE9
		public void SetOnValueChangeCallback(Action<Color> onValueChange)
		{
			this.action_0 = onValueChange;
		}

		// Token: 0x060060CE RID: 24782 RVA: 0x001B89F2 File Offset: 0x001B6BF2
		public void SetOnValueChangeCallback(Action onValueChange)
		{
			this.action_1 = onValueChange;
		}

		// Token: 0x060060CF RID: 24783 RVA: 0x004038BC File Offset: 0x00401ABC
		public static void smethod_0(Color color, out float h, out float s, out float v)
		{
			float num = Mathf.Min(new float[]
			{
				color.r,
				color.g,
				color.b
			});
			float num2 = Mathf.Max(new float[]
			{
				color.r,
				color.g,
				color.b
			});
			float num3 = num2 - num;
			if (num3 == 0f)
			{
				h = 0f;
			}
			else if (num2 == color.r)
			{
				h = Mathf.Repeat((color.g - color.b) / num3, 6f);
			}
			else if (num2 == color.g)
			{
				h = (color.b - color.r) / num3 + 2f;
			}
			else
			{
				h = (color.r - color.g) / num3 + 4f;
			}
			s = ((num2 == 0f) ? 0f : (num3 / num2));
			v = num2;
		}

		// Token: 0x060060D0 RID: 24784 RVA: 0x004039A4 File Offset: 0x00401BA4
		public static bool smethod_1(GameObject go, out Vector2 result)
		{
			RectTransform rectTransform = (RectTransform)go.transform;
			Vector3 vector = rectTransform.InverseTransformPoint(Input.mousePosition);
			result.x = Mathf.Clamp(vector.x, rectTransform.rect.min.x, rectTransform.rect.max.x);
			result.y = Mathf.Clamp(vector.y, rectTransform.rect.min.y, rectTransform.rect.max.y);
			return rectTransform.rect.Contains(vector);
		}

		// Token: 0x060060D1 RID: 24785 RVA: 0x00403A48 File Offset: 0x00401C48
		public static Vector2 smethod_2(GameObject go)
		{
			return ((RectTransform)go.transform).rect.size;
		}

		// Token: 0x060060D2 RID: 24786 RVA: 0x001B89FB File Offset: 0x001B6BFB
		public GameObject method_0(string name)
		{
			return base.transform.Find(name).gameObject;
		}

		// Token: 0x060060D3 RID: 24787 RVA: 0x00403A70 File Offset: 0x00401C70
		public void method_1(Color inputColor)
		{
			ColorPicker.Class872 @class = new ColorPicker.Class872();
			@class.colorPicker_0 = this;
			@class.satvalGO = this.method_0("SaturationValue");
			@class.satvalKnob = this.method_0("SaturationValue/Knob");
			@class.hueGO = this.method_0("Hue");
			@class.hueKnob = this.method_0("Hue/Knob");
			@class.result = this.method_0("Result");
			@class.hueColors = new Color[]
			{
				Color.red,
				Color.yellow,
				Color.green,
				Color.cyan,
				Color.blue,
				Color.magenta
			};
			@class.satvalColors = new Color[]
			{
				new Color(0f, 0f, 0f),
				new Color(0f, 0f, 0f),
				new Color(1f, 1f, 1f),
				@class.hueColors[0]
			};
			Texture2D texture2D = new Texture2D(1, 7);
			for (int i = 0; i < 7; i++)
			{
				texture2D.SetPixel(0, i, @class.hueColors[i % 6]);
			}
			texture2D.Apply();
			@class.hueGO.GetComponent<Image>().sprite = Sprite.Create(texture2D, new Rect(0f, 0.5f, 1f, 6f), new Vector2(0.5f, 0.5f));
			@class.hueSz = ColorPicker.smethod_2(@class.hueGO);
			@class.satvalTex = new Texture2D(2, 2);
			@class.satvalGO.GetComponent<Image>().sprite = Sprite.Create(@class.satvalTex, new Rect(0.5f, 0.5f, 1f, 1f), new Vector2(0.5f, 0.5f));
			@class.resetSatValTexture = new Action(@class.method_0);
			@class.satvalSz = ColorPicker.smethod_2(@class.satvalGO);
			ColorPicker.smethod_0(inputColor, out @class.Hue, out @class.Saturation, out @class.Value);
			@class.applyHue = new Action(@class.method_1);
			@class.applySaturationValue = new Action(@class.method_2);
			@class.applyHue();
			@class.applySaturationValue();
			@class.satvalKnob.transform.localPosition = new Vector2(@class.Saturation * @class.satvalSz.x, @class.Value * @class.satvalSz.y);
			@class.hueKnob.transform.localPosition = new Vector2(@class.hueKnob.transform.localPosition.x, @class.Hue / 6f * @class.satvalSz.y);
			@class.dragH = null;
			@class.dragSV = null;
			@class.idle = new Action(@class.method_3);
			@class.dragH = new Action(@class.method_4);
			@class.dragSV = new Action(@class.method_5);
			this.action_2 = @class.idle;
		}

		// Token: 0x060060D4 RID: 24788 RVA: 0x00403DBC File Offset: 0x00401FBC
		public void SetRandomColor()
		{
			System.Random random = new System.Random();
			float r = (float)(random.Next() % 1000) / 1000f;
			float g = (float)(random.Next() % 1000) / 1000f;
			float b = (float)(random.Next() % 1000) / 1000f;
			this.Color = new Color(r, g, b);
		}

		// Token: 0x060060D5 RID: 24789 RVA: 0x001B8A0E File Offset: 0x001B6C0E
		public void Awake()
		{
			this.Color = Color.red;
		}

		// Token: 0x060060D6 RID: 24790 RVA: 0x001B8A1B File Offset: 0x001B6C1B
		public void Update()
		{
			this.action_2();
		}

		// Token: 0x04005567 RID: 21863
		private Color color_0 = Color.red;

		// Token: 0x04005568 RID: 21864
		private Action<Color> action_0;

		// Token: 0x04005569 RID: 21865
		private Action action_1;

		// Token: 0x0400556A RID: 21866
		private Action action_2;

		// Token: 0x02002729 RID: 10025
		[CompilerGenerated]
		public class Class872
		{
			// Token: 0x06011B9C RID: 72604 RVA: 0x0066FB00 File Offset: 0x0066DD00
			public void method_0()
			{
				for (int i = 0; i < 2; i++)
				{
					for (int j = 0; j < 2; j++)
					{
						this.satvalTex.SetPixel(j, i, this.satvalColors[j + i * 2]);
					}
				}
				this.satvalTex.Apply();
			}

			// Token: 0x06011B9D RID: 72605 RVA: 0x0066FB50 File Offset: 0x0066DD50
			public void method_1()
			{
				int num = Mathf.Clamp((int)this.Hue, 0, 5);
				int num2 = (num + 1) % 6;
				Color color = Color.Lerp(this.hueColors[num], this.hueColors[num2], this.Hue - (float)num);
				this.satvalColors[3] = color;
				this.resetSatValTexture();
			}

			// Token: 0x06011B9E RID: 72606 RVA: 0x0066FBB4 File Offset: 0x0066DDB4
			public void method_2()
			{
				Vector2 vector = new Vector2(this.Saturation, this.Value);
				Vector2 vector2 = new Vector2(1f - vector.x, 1f - vector.y);
				Color a = vector2.x * vector2.y * this.satvalColors[0];
				Color b = vector.x * vector2.y * this.satvalColors[1];
				Color b2 = vector2.x * vector.y * this.satvalColors[2];
				Color b3 = vector.x * vector.y * this.satvalColors[3];
				Color color = a + b + b2 + b3;
				this.result.GetComponent<Image>().color = color;
				if (this.colorPicker_0.color_0 != color)
				{
					if (this.colorPicker_0.action_0 != null)
					{
						this.colorPicker_0.action_0(color);
					}
					if (this.colorPicker_0.action_1 != null)
					{
						this.colorPicker_0.action_1();
					}
					this.colorPicker_0.color_0 = color;
				}
			}

			// Token: 0x06011B9F RID: 72607 RVA: 0x0066FCF4 File Offset: 0x0066DEF4
			public void method_3()
			{
				if (Input.GetMouseButtonDown(0))
				{
					Vector2 vector;
					if (ColorPicker.smethod_1(this.hueGO, out vector))
					{
						this.colorPicker_0.action_2 = this.dragH;
						return;
					}
					if (ColorPicker.smethod_1(this.satvalGO, out vector))
					{
						this.colorPicker_0.action_2 = this.dragSV;
					}
				}
			}

			// Token: 0x06011BA0 RID: 72608 RVA: 0x0066FD4C File Offset: 0x0066DF4C
			public void method_4()
			{
				Vector2 vector;
				ColorPicker.smethod_1(this.hueGO, out vector);
				this.Hue = vector.y / this.hueSz.y * 6f;
				this.applyHue();
				this.applySaturationValue();
				this.hueKnob.transform.localPosition = new Vector2(this.hueKnob.transform.localPosition.x, vector.y);
				if (Input.GetMouseButtonUp(0))
				{
					this.colorPicker_0.action_2 = this.idle;
				}
			}

			// Token: 0x06011BA1 RID: 72609 RVA: 0x0066FDEC File Offset: 0x0066DFEC
			public void method_5()
			{
				Vector2 vector;
				ColorPicker.smethod_1(this.satvalGO, out vector);
				this.Saturation = vector.x / this.satvalSz.x;
				this.Value = vector.y / this.satvalSz.y;
				this.applySaturationValue();
				this.satvalKnob.transform.localPosition = vector;
				if (Input.GetMouseButtonUp(0))
				{
					this.colorPicker_0.action_2 = this.idle;
				}
			}

			// Token: 0x0400E367 RID: 58215
			public Texture2D satvalTex;

			// Token: 0x0400E368 RID: 58216
			public Color[] satvalColors;

			// Token: 0x0400E369 RID: 58217
			public float Hue;

			// Token: 0x0400E36A RID: 58218
			public Color[] hueColors;

			// Token: 0x0400E36B RID: 58219
			public Action resetSatValTexture;

			// Token: 0x0400E36C RID: 58220
			public float Saturation;

			// Token: 0x0400E36D RID: 58221
			public float Value;

			// Token: 0x0400E36E RID: 58222
			public GameObject result;

			// Token: 0x0400E36F RID: 58223
			public ColorPicker colorPicker_0;

			// Token: 0x0400E370 RID: 58224
			public GameObject hueGO;

			// Token: 0x0400E371 RID: 58225
			public Action dragH;

			// Token: 0x0400E372 RID: 58226
			public GameObject satvalGO;

			// Token: 0x0400E373 RID: 58227
			public Action dragSV;

			// Token: 0x0400E374 RID: 58228
			public Vector2 hueSz;

			// Token: 0x0400E375 RID: 58229
			public Action applyHue;

			// Token: 0x0400E376 RID: 58230
			public Action applySaturationValue;

			// Token: 0x0400E377 RID: 58231
			public GameObject hueKnob;

			// Token: 0x0400E378 RID: 58232
			public Action idle;

			// Token: 0x0400E379 RID: 58233
			public Vector2 satvalSz;

			// Token: 0x0400E37A RID: 58234
			public GameObject satvalKnob;
		}
	}
}
