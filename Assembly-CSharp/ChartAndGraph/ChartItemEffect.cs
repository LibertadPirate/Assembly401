using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000EE1 RID: 3809
	public abstract class ChartItemEffect : MonoBehaviour
	{
		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x060075B0 RID: 30128 RVA: 0x0045732C File Offset: 0x0045552C
		public CharItemEffectController Controller
		{
			get
			{
				if (this.charItemEffectController_0 == null)
				{
					this.charItemEffectController_0 = base.GetComponent<CharItemEffectController>();
					if (this.charItemEffectController_0 == null)
					{
						this.charItemEffectController_0 = base.gameObject.AddComponent<CharItemEffectController>();
					}
				}
				return this.charItemEffectController_0;
			}
		}

		// Token: 0x1400017E RID: 382
		// (add) Token: 0x060075B1 RID: 30129 RVA: 0x00457378 File Offset: 0x00455578
		// (remove) Token: 0x060075B2 RID: 30130 RVA: 0x004573B0 File Offset: 0x004555B0
		public event Action<ChartItemEffect> Deactivate
		{
			[CompilerGenerated]
			add
			{
				Action<ChartItemEffect> action = this.action_0;
				Action<ChartItemEffect> action2;
				do
				{
					action2 = action;
					Action<ChartItemEffect> value2 = (Action<ChartItemEffect>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<ChartItemEffect>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<ChartItemEffect> action = this.action_0;
				Action<ChartItemEffect> action2;
				do
				{
					action2 = action;
					Action<ChartItemEffect> value2 = (Action<ChartItemEffect>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<ChartItemEffect>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x060075B3 RID: 30131 RVA: 0x001C6D2D File Offset: 0x001C4F2D
		public void RaiseDeactivated()
		{
			if (this.action_0 != null)
			{
				this.action_0(this);
			}
		}

		// Token: 0x060075B4 RID: 30132 RVA: 0x004573E8 File Offset: 0x004555E8
		public void method_0()
		{
			CharItemEffectController controller = this.Controller;
			if (controller != null)
			{
				controller.Register(this);
			}
		}

		// Token: 0x060075B5 RID: 30133 RVA: 0x0045740C File Offset: 0x0045560C
		public void method_1()
		{
			CharItemEffectController controller = this.Controller;
			if (controller != null)
			{
				controller.Unregister(this);
			}
		}

		// Token: 0x060075B6 RID: 30134 RVA: 0x001C6D43 File Offset: 0x001C4F43
		public virtual void OnDisable()
		{
			this.method_1();
		}

		// Token: 0x060075B7 RID: 30135 RVA: 0x001C6D4B File Offset: 0x001C4F4B
		public virtual void OnEnable()
		{
			this.method_0();
		}

		// Token: 0x060075B8 RID: 30136 RVA: 0x001C6D53 File Offset: 0x001C4F53
		public virtual void Start()
		{
			this.method_0();
		}

		// Token: 0x060075B9 RID: 30137 RVA: 0x001C6D5B File Offset: 0x001C4F5B
		public virtual void Destroy()
		{
			this.method_1();
		}

		// Token: 0x060075BA RID: 30138
		public abstract void TriggerIn(bool deactivateOnEnd);

		// Token: 0x060075BB RID: 30139
		public abstract void TriggerOut(bool deactivateOnEnd);

		// Token: 0x17001092 RID: 4242
		// (get) Token: 0x060075BC RID: 30140
		public abstract Vector3 Vector3_0 { get; }

		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x060075BD RID: 30141
		public abstract Quaternion Quaternion_0 { get; }

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x060075BE RID: 30142
		public abstract Vector3 Vector3_1 { get; }

		// Token: 0x060075BF RID: 30143 RVA: 0x001C6D63 File Offset: 0x001C4F63
		public ChartItemEffect()
		{
		}

		// Token: 0x040064D4 RID: 25812
		internal int int_0;

		// Token: 0x040064D5 RID: 25813
		private CharItemEffectController charItemEffectController_0;

		// Token: 0x040064D6 RID: 25814
		[CompilerGenerated]
		private Action<ChartItemEffect> action_0;
	}
}
