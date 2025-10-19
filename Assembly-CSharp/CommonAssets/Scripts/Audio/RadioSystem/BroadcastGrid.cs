using System;
using System.Collections.Generic;

namespace CommonAssets.Scripts.Audio.RadioSystem
{
	// Token: 0x02000E4F RID: 3663
	[Serializable]
	public class BroadcastGrid
	{
		// Token: 0x060071B7 RID: 29111 RVA: 0x001C452A File Offset: 0x001C272A
		public BroadcastGrid(BroadcastItemsContainer itemsContainer, BroadcastRule rule)
		{
			this.ItemsContainer = itemsContainer;
			this.Rule = rule;
			this.method_0();
		}

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x060071B8 RID: 29112 RVA: 0x001C4551 File Offset: 0x001C2751
		public int Count
		{
			get
			{
				return this.BroadcastQueue.Count;
			}
		}

		// Token: 0x060071B9 RID: 29113 RVA: 0x0044D908 File Offset: 0x0044BB08
		public void method_0()
		{
			this.BroadcastQueue.Clear();
			int num = 0;
			int num2 = 0;
			float num3 = this.Rule.tracksBeforeJingle.RandomInt(false);
			float num4 = this.Rule.adsAfterTracks.RandomInt(false);
			float num5 = this.Rule.showsCount.RandomInt(false);
			float num6 = this.Rule.showAfterTracks.RandomInt(false);
			for (int i = 0; i < this.Rule.broadcastItemsCount; i++)
			{
				if (this.method_1(EBroadcastItemType.Music))
				{
					num++;
					if ((float)num % num3 == 0f)
					{
						this.method_1(EBroadcastItemType.Jingle);
					}
					if ((float)num % num4 == 0f)
					{
						this.method_1(EBroadcastItemType.Ad);
					}
					if (this.Rule.includeShow && (float)num2 < num5 && (float)num % num6 == 0f && this.method_1(EBroadcastItemType.Show))
					{
						num2++;
					}
				}
			}
		}

		// Token: 0x060071BA RID: 29114 RVA: 0x0044D9E8 File Offset: 0x0044BBE8
		public bool method_1(EBroadcastItemType itemType)
		{
			BroadcastItemData item;
			if (!this.ItemsContainer.TryGetRandomBroadcastData(itemType, out item))
			{
				return false;
			}
			this.BroadcastQueue.Enqueue(item);
			return true;
		}

		// Token: 0x060071BB RID: 29115 RVA: 0x001C455E File Offset: 0x001C275E
		public bool TryGetBroadcastItemData(out BroadcastItemData item)
		{
			item = null;
			if (this.BroadcastQueue.Count == 0)
			{
				return false;
			}
			item = this.BroadcastQueue.Dequeue();
			return true;
		}

		// Token: 0x060071BC RID: 29116 RVA: 0x001C4580 File Offset: 0x001C2780
		public void RebuildGrid()
		{
			this.method_0();
		}

		// Token: 0x0400628B RID: 25227
		[NonSerialized]
		public Queue<BroadcastItemData> BroadcastQueue = new Queue<BroadcastItemData>();

		// Token: 0x0400628C RID: 25228
		[NonSerialized]
		public BroadcastItemsContainer ItemsContainer;

		// Token: 0x0400628D RID: 25229
		[NonSerialized]
		public BroadcastRule Rule;
	}
}
