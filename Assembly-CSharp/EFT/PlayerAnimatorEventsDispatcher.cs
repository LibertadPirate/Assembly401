using System;
using AnimationEventSystem;

namespace EFT
{
	// Token: 0x0200112F RID: 4399
	public class PlayerAnimatorEventsDispatcher
	{
		// Token: 0x170014D0 RID: 5328
		// (get) Token: 0x0600895E RID: 35166 RVA: 0x001D3BAD File Offset: 0x001D1DAD
		public IPlayerAnimatorEvents PlayerAnimatorEvents
		{
			get
			{
				return this.EventsTable;
			}
		}

		// Token: 0x0600895F RID: 35167 RVA: 0x00496A34 File Offset: 0x00494C34
		public PlayerAnimatorEventsDispatcher(IAnimator animator)
		{
			this.EventsTable = new GClass2096();
			this.AnimEventsEmitter = new AnimationEventsEmitter();
			this.AnimEventsEmitter.SetAnimator(animator, AnimationEventsEmitter.EEmitType.EmitOnDemand, "undefined", false);
			this.AnimEventsEmitter.OnEventAction += this.method_0;
		}

		// Token: 0x06008960 RID: 35168 RVA: 0x001D3BB5 File Offset: 0x001D1DB5
		public void EmitEvents()
		{
			this.AnimEventsEmitter.EmitEvents();
		}

		// Token: 0x06008961 RID: 35169 RVA: 0x001D3BC2 File Offset: 0x001D1DC2
		public void Dispose()
		{
			this.AnimEventsEmitter.OnEventAction -= this.method_0;
		}

		// Token: 0x06008962 RID: 35170 RVA: 0x001D3BDB File Offset: 0x001D1DDB
		public void method_0(int functionNameHash, AnimationEventParameter parameter)
		{
			this.EventsTable.DispatchEvents(functionNameHash, parameter);
		}

		// Token: 0x0400727A RID: 29306
		[NonSerialized]
		public AnimationEventsEmitter AnimEventsEmitter;

		// Token: 0x0400727B RID: 29307
		[NonSerialized]
		public GClass2096 EventsTable;
	}
}
