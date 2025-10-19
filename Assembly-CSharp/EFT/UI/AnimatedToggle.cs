using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F28 RID: 7976
	public class AnimatedToggle : Toggle
	{
		// Token: 0x140003FE RID: 1022
		// (add) Token: 0x0600F5C5 RID: 62917 RVA: 0x005E9AB4 File Offset: 0x005E7CB4
		// (remove) Token: 0x0600F5C6 RID: 62918 RVA: 0x005E9AEC File Offset: 0x005E7CEC
		public event Action OnMouseDown
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002940 RID: 10560
		// (get) Token: 0x0600F5C7 RID: 62919 RVA: 0x0021D8F9 File Offset: 0x0021BAF9
		// (set) Token: 0x0600F5C8 RID: 62920 RVA: 0x0021D901 File Offset: 0x0021BB01
		public string OnTrigger
		{
			get
			{
				return this._onTrigger;
			}
			set
			{
				this._onTrigger = value;
			}
		}

		// Token: 0x17002941 RID: 10561
		// (get) Token: 0x0600F5C9 RID: 62921 RVA: 0x0021D90A File Offset: 0x0021BB0A
		// (set) Token: 0x0600F5CA RID: 62922 RVA: 0x0021D912 File Offset: 0x0021BB12
		public string OffTrigger
		{
			get
			{
				return this._offTrigger;
			}
			set
			{
				this._offTrigger = value;
			}
		}

		// Token: 0x0600F5CB RID: 62923 RVA: 0x0021D91B File Offset: 0x0021BB1B
		public override void OnPointerDown(PointerEventData eventData)
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			base.OnPointerDown(eventData);
		}

		// Token: 0x0600F5CC RID: 62924 RVA: 0x0021D935 File Offset: 0x0021BB35
		public override void OnPointerEnter(PointerEventData eventData)
		{
			base.OnPointerEnter(eventData);
			GClass3746.SetCursor(ECursorType.Hover);
		}

		// Token: 0x0600F5CD RID: 62925 RVA: 0x0021D944 File Offset: 0x0021BB44
		public override void OnPointerExit(PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			GClass3746.SetCursor(ECursorType.Idle);
		}

		// Token: 0x0600F5CE RID: 62926 RVA: 0x005E9B24 File Offset: 0x005E7D24
		public override void Awake()
		{
			base.Awake();
			if (!base.isOn)
			{
				base.animator.ResetTrigger(this.OnTrigger);
				base.animator.ResetTrigger(this.OffTrigger);
			}
			this.onValueChanged.AddListener(new UnityAction<bool>(this.ToggleSilent));
		}

		// Token: 0x0600F5CF RID: 62927 RVA: 0x0021D953 File Offset: 0x0021BB53
		public override void OnEnable()
		{
			base.OnEnable();
			this.ToggleSilent(base.isOn);
		}

		// Token: 0x17002942 RID: 10562
		// (get) Token: 0x0600F5D0 RID: 62928 RVA: 0x0021D967 File Offset: 0x0021BB67
		// (set) Token: 0x0600F5D1 RID: 62929 RVA: 0x0021D96F File Offset: 0x0021BB6F
		public bool Boolean_0
		{
			get
			{
				return base.isOn;
			}
			set
			{
				base.isOn = value;
				if (base.transition == Selectable.Transition.Animation)
				{
					this.TriggerAnimation(value);
				}
			}
		}

		// Token: 0x0600F5D2 RID: 62930 RVA: 0x0021D988 File Offset: 0x0021BB88
		public void ToggleSilent(bool value)
		{
			base.SetIsOnWithoutNotify(value);
			if (base.transition == Selectable.Transition.Animation)
			{
				this.TriggerAnimation(value);
			}
		}

		// Token: 0x0600F5D3 RID: 62931 RVA: 0x0021D9A1 File Offset: 0x0021BBA1
		public void TriggerAnimation(bool value)
		{
			this.method_0(value ? this.OnTrigger : this.OffTrigger);
		}

		// Token: 0x0600F5D4 RID: 62932 RVA: 0x005E9B78 File Offset: 0x005E7D78
		public void method_0(string triggerName)
		{
			if (!(base.animator == null) && base.animator.enabled && base.animator.isActiveAndEnabled && !(base.animator.runtimeAnimatorController == null) && !string.IsNullOrEmpty(triggerName))
			{
				base.animator.ResetTrigger(this.OnTrigger);
				base.animator.ResetTrigger(this.OffTrigger);
				base.animator.SetTrigger(triggerName);
				return;
			}
		}

		// Token: 0x0600F5D5 RID: 62933 RVA: 0x0021D9BA File Offset: 0x0021BBBA
		public override void OnPointerClick(PointerEventData eventData)
		{
			if (base.group.allowSwitchOff || !base.isOn)
			{
				base.OnPointerClick(eventData);
			}
		}

		// Token: 0x0600F5D6 RID: 62934 RVA: 0x0021D9D8 File Offset: 0x0021BBD8
		public override void InstantClearState()
		{
			if (base.transition == Selectable.Transition.Animation)
			{
				this.method_0(this.OffTrigger);
			}
			base.InstantClearState();
		}

		// Token: 0x0400BCB6 RID: 48310
		[SerializeField]
		private string _onTrigger = "On";

		// Token: 0x0400BCB7 RID: 48311
		[SerializeField]
		private string _offTrigger = "Off";

		// Token: 0x0400BCB8 RID: 48312
		[CompilerGenerated]
		private Action action_0;
	}
}
