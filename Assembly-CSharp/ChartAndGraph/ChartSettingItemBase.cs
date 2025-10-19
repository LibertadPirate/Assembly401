using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000EFE RID: 3838
	[RequireComponent(typeof(AnyChart))]
	[ExecuteInEditMode]
	public abstract class ChartSettingItemBase : MonoBehaviour, IInternalSettings
	{
		// Token: 0x1400018B RID: 395
		// (add) Token: 0x0600778C RID: 30604 RVA: 0x0045E364 File Offset: 0x0045C564
		// (remove) Token: 0x0600778D RID: 30605 RVA: 0x0045E39C File Offset: 0x0045C59C
		public event EventHandler Event_0
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.eventHandler_0;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.eventHandler_0;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
		}

		// Token: 0x1400018C RID: 396
		// (add) Token: 0x0600778E RID: 30606 RVA: 0x0045E3D4 File Offset: 0x0045C5D4
		// (remove) Token: 0x0600778F RID: 30607 RVA: 0x0045E40C File Offset: 0x0045C60C
		public event EventHandler Event_1
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.eventHandler_1;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_1, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.eventHandler_1;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_1, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
		}

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x06007790 RID: 30608
		public abstract Action<IInternalUse, bool> Assign { get; }

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x06007791 RID: 30609 RVA: 0x001C82B1 File Offset: 0x001C64B1
		public AnyChart AnyChart_0
		{
			get
			{
				if (this.anyChart_0 == null)
				{
					this.anyChart_0 = base.GetComponent<AnyChart>();
				}
				return this.anyChart_0;
			}
		}

		// Token: 0x06007792 RID: 30610 RVA: 0x001C82D3 File Offset: 0x001C64D3
		public void AddInnerItem(IInternalSettings item)
		{
			item.InternalOnDataChanged += this.method_1;
			item.InternalOnDataUpdate += this.method_0;
		}

		// Token: 0x06007793 RID: 30611 RVA: 0x001C82F9 File Offset: 0x001C64F9
		public void method_0(object sender, EventArgs e)
		{
			this.RaiseOnUpdate();
		}

		// Token: 0x06007794 RID: 30612 RVA: 0x001C8301 File Offset: 0x001C6501
		public void method_1(object sender, EventArgs e)
		{
			this.RaiseOnChanged();
		}

		// Token: 0x06007795 RID: 30613 RVA: 0x001C8309 File Offset: 0x001C6509
		public virtual void RaiseOnChanged()
		{
			if (this.eventHandler_1 != null)
			{
				this.eventHandler_1(this, EventArgs.Empty);
			}
		}

		// Token: 0x06007796 RID: 30614 RVA: 0x001C8324 File Offset: 0x001C6524
		public virtual void RaiseOnUpdate()
		{
			if (this.eventHandler_0 != null)
			{
				this.eventHandler_0(this, EventArgs.Empty);
			}
		}

		// Token: 0x06007797 RID: 30615 RVA: 0x0045E444 File Offset: 0x0045C644
		public void method_2(bool clear)
		{
			AnyChart anyChart = this.AnyChart_0;
			if (anyChart != null)
			{
				this.Assign(anyChart, clear);
			}
		}

		// Token: 0x06007798 RID: 30616 RVA: 0x001C833F File Offset: 0x001C653F
		public virtual void OnEnable()
		{
			this.method_2(false);
		}

		// Token: 0x06007799 RID: 30617 RVA: 0x001C8348 File Offset: 0x001C6548
		public virtual void OnDisable()
		{
			this.method_2(true);
		}

		// Token: 0x0600779A RID: 30618 RVA: 0x001C8351 File Offset: 0x001C6551
		public virtual void OnDestory()
		{
			this.method_2(true);
		}

		// Token: 0x0600779B RID: 30619 RVA: 0x0045E470 File Offset: 0x0045C670
		public virtual void OnValidate()
		{
			AnyChart anyChart = this.AnyChart_0;
			if (anyChart != null)
			{
				((IInternalUse)anyChart).CallOnValidate();
			}
		}

		// Token: 0x0600779C RID: 30620 RVA: 0x001C835A File Offset: 0x001C655A
		public virtual void Start()
		{
			this.method_2(false);
		}

		// Token: 0x1400018D RID: 397
		// (add) Token: 0x0600779D RID: 30621 RVA: 0x001C8363 File Offset: 0x001C6563
		// (remove) Token: 0x0600779E RID: 30622 RVA: 0x001C836C File Offset: 0x001C656C
		public event EventHandler InternalOnDataUpdate
		{
			add
			{
				this.Event_0 += value;
			}
			remove
			{
				this.Event_0 -= value;
			}
		}

		// Token: 0x1400018E RID: 398
		// (add) Token: 0x0600779F RID: 30623 RVA: 0x001C8375 File Offset: 0x001C6575
		// (remove) Token: 0x060077A0 RID: 30624 RVA: 0x001C837E File Offset: 0x001C657E
		public event EventHandler InternalOnDataChanged
		{
			add
			{
				this.Event_1 += value;
			}
			remove
			{
				this.Event_1 -= value;
			}
		}

		// Token: 0x060077A1 RID: 30625 RVA: 0x001C8387 File Offset: 0x001C6587
		public ChartSettingItemBase()
		{
		}

		// Token: 0x0400656D RID: 25965
		[CompilerGenerated]
		private EventHandler eventHandler_0;

		// Token: 0x0400656E RID: 25966
		[CompilerGenerated]
		private EventHandler eventHandler_1;

		// Token: 0x0400656F RID: 25967
		private AnyChart anyChart_0;
	}
}
