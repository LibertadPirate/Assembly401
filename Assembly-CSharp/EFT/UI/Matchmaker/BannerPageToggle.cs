using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FDC RID: 8156
	public class BannerPageToggle : Toggle, IDisposable
	{
		// Token: 0x1400041D RID: 1053
		// (add) Token: 0x0600FB8F RID: 64399 RVA: 0x005FCC34 File Offset: 0x005FAE34
		// (remove) Token: 0x0600FB90 RID: 64400 RVA: 0x005FCC6C File Offset: 0x005FAE6C
		public event Action<bool> OnSelected
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600FB91 RID: 64401 RVA: 0x00221F7C File Offset: 0x0022017C
		public void Init(ToggleGroup toggleGroup, MatchmakerBanner banner)
		{
			base.group = toggleGroup;
			this.onValueChanged.AddListener(new UnityAction<bool>(this.method_0));
		}

		// Token: 0x0600FB92 RID: 64402 RVA: 0x00221F9C File Offset: 0x0022019C
		public void method_0(bool value)
		{
			Action<bool> action = this.action_0;
			if (action != null)
			{
				action(value);
			}
			this.SetSprite(value);
		}

		// Token: 0x0600FB93 RID: 64403 RVA: 0x00221FB7 File Offset: 0x002201B7
		public void SetSprite(bool active)
		{
			this._image.sprite = (active ? this._onSprite : this._offSprite);
		}

		// Token: 0x0600FB94 RID: 64404 RVA: 0x00221FD5 File Offset: 0x002201D5
		public void Dispose()
		{
			base.group.UnregisterToggle(this);
			this.onValueChanged.RemoveListener(new UnityAction<bool>(this.method_0));
			UnityEngine.Object.DestroyImmediate(base.gameObject);
		}

		// Token: 0x0400C190 RID: 49552
		[CompilerGenerated]
		private Action<bool> action_0;

		// Token: 0x0400C191 RID: 49553
		[SerializeField]
		private Image _image;

		// Token: 0x0400C192 RID: 49554
		[SerializeField]
		private Sprite _onSprite;

		// Token: 0x0400C193 RID: 49555
		[SerializeField]
		private Sprite _offSprite;
	}
}
