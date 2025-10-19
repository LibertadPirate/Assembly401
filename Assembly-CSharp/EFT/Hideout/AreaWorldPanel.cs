using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.Hideout
{
	// Token: 0x02001434 RID: 5172
	public class AreaWorldPanel : AreaPanel
	{
		// Token: 0x170018C8 RID: 6344
		// (get) Token: 0x0600A627 RID: 42535 RVA: 0x001E63F3 File Offset: 0x001E45F3
		// (set) Token: 0x0600A628 RID: 42536 RVA: 0x004F4658 File Offset: 0x004F2858
		public bool Boolean_0
		{
			get
			{
				return this.bool_3;
			}
			set
			{
				if (!base.gameObject.activeSelf)
				{
					return;
				}
				if (this.bool_3 == value)
				{
					return;
				}
				this.bool_3 = value;
				if (this.coroutine_0 != null)
				{
					base.StopCoroutine(this.coroutine_0);
				}
				this.coroutine_0 = base.StartCoroutine(this.method_3(this.bool_3));
			}
		}

		// Token: 0x0600A629 RID: 42537 RVA: 0x001E63FB File Offset: 0x001E45FB
		public void Awake()
		{
			this.method_4(false);
			this._panelCanvasGroup.alpha = 0f;
			this.float_2 = 0f;
			this.float_3 = 0f;
		}

		// Token: 0x0600A62A RID: 42538 RVA: 0x004F46B0 File Offset: 0x004F28B0
		public void Update()
		{
			float num = this.float_2 - this.float_3;
			if (num.IsZero())
			{
				return;
			}
			float num2 = Time.deltaTime / 0.8f;
			num = Mathf.Clamp(num, -num2, num2);
			this.float_3 += num;
			this._panelCanvasGroup.alpha = this.float_3;
		}

		// Token: 0x0600A62B RID: 42539 RVA: 0x004F470C File Offset: 0x004F290C
		public override void SetInfo()
		{
			IEnumerable<AreaRequirement> source = base.Data.NextStage.Requirements.OfType<AreaRequirement>();
			bool flag;
			if (!source.All(new Func<AreaRequirement, bool>(AreaWorldPanel.Class2001.class2001_0.method_0)) && base.Data.CurrentLevel < 1)
			{
				flag = false;
			}
			else
			{
				flag = base.Data.Requirements.All(new Func<Requirement, bool>(AreaWorldPanel.Class2001.class2001_0.method_1));
			}
			this.bool_2 = flag;
			this._panelCanvasGroup.interactable = this.bool_2;
			this._panelCanvasGroup.blocksRaycasts = this.bool_2;
			if (this.bool_2)
			{
				base.SetInfo();
			}
		}

		// Token: 0x0600A62C RID: 42540 RVA: 0x001E642A File Offset: 0x001E462A
		public IEnumerator method_3(bool offscreen)
		{
			if (!this.bool_2)
			{
				yield break;
			}
			Vector3 vector = offscreen ? new Vector3(0.5f, 0.5f, 0.5f) : Vector3.one;
			Vector3 localScale = offscreen ? Vector3.one : new Vector3(0.5f, 0.5f, 0.5f);
			base.transform.localScale = localScale;
			while (base.transform.localScale != vector)
			{
				if (this.Boolean_0 != offscreen)
				{
					break;
				}
				base.transform.localScale = Vector3.Lerp(base.transform.localScale, vector, 10f * Time.deltaTime);
				yield return null;
			}
			base.transform.localScale = vector;
			yield break;
		}

		// Token: 0x0600A62D RID: 42541 RVA: 0x001E6440 File Offset: 0x001E4640
		public void SetPointOfView(bool firstPerson)
		{
			this.bool_1 = firstPerson;
			this.PointerExitHandler();
			if (!this.bool_1)
			{
				this.float_2 = (this.bool_2 ? 1f : 0f);
			}
		}

		// Token: 0x0600A62E RID: 42542 RVA: 0x004F47CC File Offset: 0x004F29CC
		public void SetPosition(Vector3 pos)
		{
			AreaWorldPanel.Struct689 @struct;
			@struct.pos = pos;
			if (!this.bool_2)
			{
				return;
			}
			if (this.vector3_0 == @struct.pos)
			{
				return;
			}
			this.vector3_0 = @struct.pos;
			@struct.screenSize = new Vector2((float)Screen.width, (float)Screen.height);
			@struct.restrictedBorder = this._restrictedBorder * @struct.screenSize;
			Vector2 vector = this._cameraOffset * @struct.screenSize;
			float num = 0f;
			float y = vector.y;
			float num2 = @struct.screenSize.x - vector.x;
			float y2 = @struct.screenSize.y;
			@struct.pos.x = Mathf.Clamp(@struct.pos.x, num, num2);
			@struct.pos.y = Mathf.Clamp(@struct.pos.y, y, y2);
			bool flag = false;
			if (AreaWorldPanel.smethod_0(ref @struct))
			{
				flag = true;
				@struct.pos.x = @struct.restrictedBorder.x;
			}
			if (AreaWorldPanel.smethod_0(ref @struct))
			{
				flag = true;
				@struct.pos.y = @struct.screenSize.y - @struct.restrictedBorder.y;
			}
			Transform transform = base.transform;
			bool flag2 = @struct.pos.z < 0.5f;
			this.Boolean_0 = (@struct.pos.x <= num || @struct.pos.x >= num2 || @struct.pos.y <= y || @struct.pos.y >= y2 || flag || flag2);
			if (flag2)
			{
				float a = @struct.pos.x - num;
				float b = num2 - @struct.pos.x;
				float a2 = @struct.pos.y - y;
				float b2 = y2 - @struct.pos.y;
				float num3 = Mathf.Min(a, b);
				float num4 = Mathf.Min(a2, b2);
				float num5 = Mathf.Max(a, b);
				float num6 = Mathf.Max(a2, b2);
				if (num3 < num4)
				{
					@struct.pos.y = y;
				}
				else if (num3 > num4)
				{
					@struct.pos.x = num;
				}
				else if (num5 > num6)
				{
					@struct.pos.x = num2;
				}
				else if (num5 < num6)
				{
					@struct.pos.y = y2;
				}
			}
			transform.position = @struct.pos;
			if (this.bool_1)
			{
				this.float_2 = Mathf.Clamp01(1f - Mathf.Abs(@struct.pos.z) / 10f);
			}
		}

		// Token: 0x0600A62F RID: 42543 RVA: 0x001E6471 File Offset: 0x001E4671
		public void method_4(bool visible)
		{
			this._labelsGroup.gameObject.SetActive(visible);
		}

		// Token: 0x0600A630 RID: 42544 RVA: 0x001E6484 File Offset: 0x001E4684
		public override void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			if (this.bool_1)
			{
				return;
			}
			base.OnPointerClick(eventData);
		}

		// Token: 0x0600A631 RID: 42545 RVA: 0x001E649F File Offset: 0x001E469F
		public override void PointerEnterHandler()
		{
			if (this.bool_1)
			{
				return;
			}
			base.PointerEnterHandler();
			this.method_4(true);
		}

		// Token: 0x0600A632 RID: 42546 RVA: 0x001E64B7 File Offset: 0x001E46B7
		public override void PointerExitHandler()
		{
			if (this.bool_1)
			{
				return;
			}
			base.PointerExitHandler();
			this.method_4(false);
		}

		// Token: 0x0600A633 RID: 42547 RVA: 0x001E64CF File Offset: 0x001E46CF
		public override void Init(AreaData data, Action<AreaPanel> onSelected)
		{
			base.Init(data, onSelected);
			this.UI.AddDisposable(base.Data.IconStatusUpdated.Subscribe(new Action(this.SetInfo)));
		}

		// Token: 0x0600A635 RID: 42549 RVA: 0x001E6533 File Offset: 0x001E4733
		[CompilerGenerated]
		public static bool smethod_0(ref AreaWorldPanel.Struct689 struct689_0)
		{
			return struct689_0.pos.y > struct689_0.screenSize.y - struct689_0.restrictedBorder.y && struct689_0.pos.x < struct689_0.restrictedBorder.x;
		}

		// Token: 0x04008684 RID: 34436
		public const float FADE_DURATION = 0.8f;

		// Token: 0x04008685 RID: 34437
		private const float float_1 = 10f;

		// Token: 0x04008686 RID: 34438
		[SerializeField]
		private CanvasGroup _labelsGroup;

		// Token: 0x04008687 RID: 34439
		[SerializeField]
		private CanvasGroup _panelCanvasGroup;

		// Token: 0x04008688 RID: 34440
		[SerializeField]
		private Vector2 _restrictedBorder = new Vector2(0.1f, 0.185f);

		// Token: 0x04008689 RID: 34441
		[SerializeField]
		private Vector2 _cameraOffset = new Vector2(0.42f, 0.139f);

		// Token: 0x0400868A RID: 34442
		private bool bool_1;

		// Token: 0x0400868B RID: 34443
		private Coroutine coroutine_0;

		// Token: 0x0400868C RID: 34444
		private Vector3 vector3_0;

		// Token: 0x0400868D RID: 34445
		private bool bool_2;

		// Token: 0x0400868E RID: 34446
		private bool bool_3;

		// Token: 0x0400868F RID: 34447
		private float float_2;

		// Token: 0x04008690 RID: 34448
		private float float_3;

		// Token: 0x02002E09 RID: 11785
		[CompilerGenerated]
		[Serializable]
		public class Class2001
		{
			// Token: 0x0601355E RID: 79198 RVA: 0x0024A06D File Offset: 0x0024826D
			public bool method_0(AreaRequirement x)
			{
				return x.Fulfilled;
			}

			// Token: 0x0601355F RID: 79199 RVA: 0x0024A075 File Offset: 0x00248275
			public bool method_1(Requirement x)
			{
				return x.Fulfilled;
			}

			// Token: 0x04010011 RID: 65553
			public static readonly AreaWorldPanel.Class2001 class2001_0 = new AreaWorldPanel.Class2001();

			// Token: 0x04010012 RID: 65554
			public static Func<AreaRequirement, bool> func_0;

			// Token: 0x04010013 RID: 65555
			public static Func<Requirement, bool> func_1;
		}

		// Token: 0x02002E0A RID: 11786
		[CompilerGenerated]
		[StructLayout(LayoutKind.Auto)]
		public struct Struct689
		{
			// Token: 0x04010014 RID: 65556
			public Vector3 pos;

			// Token: 0x04010015 RID: 65557
			public Vector2 screenSize;

			// Token: 0x04010016 RID: 65558
			public Vector2 restrictedBorder;
		}
	}
}
