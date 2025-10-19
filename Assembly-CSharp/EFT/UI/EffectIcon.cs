using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DB0 RID: 7600
	public class EffectIcon : UIElement
	{
		// Token: 0x17002800 RID: 10240
		// (get) Token: 0x0600E8C5 RID: 59589 RVA: 0x005B3CDC File Offset: 0x005B1EDC
		public string String_0
		{
			get
			{
				return string.Join("\n", this.list_0.Where(new Func<GClass3054, bool>(EffectIcon.Class2781.class2781_0.method_0)).Select(new Func<GClass3054, string>(this.method_2)).ToArray<string>());
			}
		}

		// Token: 0x0600E8C6 RID: 59590 RVA: 0x005B3D34 File Offset: 0x005B1F34
		public void Awake()
		{
			this.hoverTrigger_0 = base.gameObject.GetOrAddComponent<HoverTrigger>();
			this.hoverTrigger_0.OnHoverStart += this.method_3;
			this.hoverTrigger_0.OnHoverEnd += this.method_4;
		}

		// Token: 0x0600E8C7 RID: 59591 RVA: 0x00213681 File Offset: 0x00211881
		public void OnDestroy()
		{
			this.gclass3056_0.OnBuffsUpdated -= this.BuffsUpdatedHandler;
		}

		// Token: 0x0600E8C8 RID: 59592 RVA: 0x005B3D80 File Offset: 0x005B1F80
		public void Show(GClass3056 variation, [CanBeNull] SimpleTooltip tooltip, bool blinking)
		{
			base.ShowGameObject();
			this.gclass3056_0 = variation;
			this.simpleTooltip_0 = tooltip;
			this.bool_0 = blinking;
			this.gclass3056_0.OnBuffsUpdated += this.BuffsUpdatedHandler;
			this.BuffsUpdatedHandler();
			this._icon.color = (this.bool_0 ? new Color(1f, 1f, 1f, 0.2f) : Color.white);
			this._icon.sprite = EFTHardSettings.Instance.StaticIcons.EffectIcons.EffectIcons[variation.Type];
			if (!this.bool_0)
			{
				return;
			}
			if (this.coroutine_0 != null)
			{
				StaticManager.KillCoroutine(this.coroutine_0);
			}
			this.coroutine_0 = StaticManager.BeginCoroutine(this.method_1(true));
		}

		// Token: 0x0600E8C9 RID: 59593 RVA: 0x005B3E50 File Offset: 0x005B2050
		public void BuffsUpdatedHandler()
		{
			this.list_0 = this.gclass3056_0.Buffs;
			base.gameObject.SetActive(this.list_0.Count > 0);
			if (this.list_0.Count > 0)
			{
				if (this.simpleTooltip_0 != null && this.simpleTooltip_0.gameObject.activeSelf)
				{
					this.simpleTooltip_0.SetText(this.String_0);
					return;
				}
			}
			else if (this.simpleTooltip_0 != null)
			{
				this.simpleTooltip_0.Close();
			}
		}

		// Token: 0x0600E8CA RID: 59594 RVA: 0x005B3EE0 File Offset: 0x005B20E0
		public void Update()
		{
			if (this.list_0.Count <= 0)
			{
				return;
			}
			DateTime utcNow = EFTDateTimeClass.UtcNow;
			DateTime t = this.dateTime_0.AddSeconds(0.5);
			if (!(utcNow < t) && !(utcNow == this.dateTime_0))
			{
				this.dateTime_0 = utcNow;
				bool flag = true;
				using (List<GClass3054>.Enumerator enumerator = this.list_0.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.TimeLeft > 0)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					this.Close();
				}
				return;
			}
		}

		// Token: 0x0600E8CB RID: 59595 RVA: 0x0021369A File Offset: 0x0021189A
		public IEnumerator method_0()
		{
			EffectIcon.Class2783 @class = new EffectIcon.Class2783(0);
			@class.effectIcon_0 = this;
			return @class;
		}

		// Token: 0x0600E8CC RID: 59596 RVA: 0x002136A9 File Offset: 0x002118A9
		public IEnumerator method_1(bool direction)
		{
			EffectIcon.Class2782 @class = new EffectIcon.Class2782(0);
			@class.effectIcon_0 = this;
			@class.direction = direction;
			return @class;
		}

		// Token: 0x0600E8CD RID: 59597 RVA: 0x005B3F8C File Offset: 0x005B218C
		public override void Close()
		{
			this.gclass3056_0.OnBuffsUpdated -= this.BuffsUpdatedHandler;
			if (this.coroutine_0 != null)
			{
				StaticManager.KillCoroutine(this.coroutine_0);
			}
			if (this.simpleTooltip_0 != null)
			{
				this.simpleTooltip_0.Close();
			}
			if (this.coroutine_1 != null)
			{
				base.StopCoroutine(this.coroutine_1);
			}
			base.Close();
		}

		// Token: 0x0600E8CF RID: 59599 RVA: 0x002136D2 File Offset: 0x002118D2
		[CompilerGenerated]
		public string method_2(GClass3054 x)
		{
			if (!this.gclass3056_0.ExactTime)
			{
				return x.TimeLeftApproximatelyDisplay;
			}
			if (!this.bool_0)
			{
				return x.TimeLeftDisplay;
			}
			return x.NameDisplay;
		}

		// Token: 0x0600E8D0 RID: 59600 RVA: 0x005B3FF8 File Offset: 0x005B21F8
		[CompilerGenerated]
		public void method_3(PointerEventData arg)
		{
			if (this.coroutine_1 != null)
			{
				base.StopCoroutine(this.coroutine_1);
			}
			this.coroutine_1 = base.StartCoroutine(this.method_0());
			this.simpleTooltip_0.Show(this.String_0, null, 0f, null);
		}

		// Token: 0x0600E8D1 RID: 59601 RVA: 0x002136FD File Offset: 0x002118FD
		[CompilerGenerated]
		public void method_4(PointerEventData _)
		{
			if (this.coroutine_1 != null)
			{
				base.StopCoroutine(this.coroutine_1);
			}
			this.simpleTooltip_0.Close();
		}

		// Token: 0x0400B065 RID: 45157
		private const float float_0 = 0.5f;

		// Token: 0x0400B066 RID: 45158
		[SerializeField]
		private Image _icon;

		// Token: 0x0400B067 RID: 45159
		private DateTime dateTime_0;

		// Token: 0x0400B068 RID: 45160
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400B069 RID: 45161
		private float float_1;

		// Token: 0x0400B06A RID: 45162
		private bool bool_0;

		// Token: 0x0400B06B RID: 45163
		private GClass3056 gclass3056_0;

		// Token: 0x0400B06C RID: 45164
		private List<GClass3054> list_0 = new List<GClass3054>();

		// Token: 0x0400B06D RID: 45165
		private HoverTrigger hoverTrigger_0;

		// Token: 0x0400B06E RID: 45166
		private Coroutine coroutine_0;

		// Token: 0x0400B06F RID: 45167
		private Coroutine coroutine_1;

		// Token: 0x020033F6 RID: 13302
		[CompilerGenerated]
		[Serializable]
		public class Class2781
		{
			// Token: 0x06014A2B RID: 84523 RVA: 0x00258106 File Offset: 0x00256306
			public bool method_0(GClass3054 x)
			{
				return !string.IsNullOrEmpty(x.Text);
			}

			// Token: 0x040114CA RID: 70858
			public static readonly EffectIcon.Class2781 class2781_0 = new EffectIcon.Class2781();

			// Token: 0x040114CB RID: 70859
			public static Func<GClass3054, bool> func_0;
		}
	}
}
