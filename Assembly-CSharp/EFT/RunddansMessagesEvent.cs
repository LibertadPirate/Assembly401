using System;
using EFT.GlobalEvents;

namespace EFT
{
	// Token: 0x02001200 RID: 4608
	public class RunddansMessagesEvent : SyncEventFromServer
	{
		// Token: 0x170015F7 RID: 5623
		// (get) Token: 0x0600909C RID: 37020 RVA: 0x001D8C9F File Offset: 0x001D6E9F
		// (set) Token: 0x0600909D RID: 37021 RVA: 0x001D8CA7 File Offset: 0x001D6EA7
		public int PlayerId { get; set; }

		// Token: 0x170015F8 RID: 5624
		// (get) Token: 0x0600909E RID: 37022 RVA: 0x001D8CB0 File Offset: 0x001D6EB0
		// (set) Token: 0x0600909F RID: 37023 RVA: 0x001D8CB8 File Offset: 0x001D6EB8
		public RunddansMessagesEvent.EType Type { get; set; }

		// Token: 0x060090A0 RID: 37024 RVA: 0x001D8CC1 File Offset: 0x001D6EC1
		public void Invoke(int playerId, RunddansMessagesEvent.EType type)
		{
			this.PlayerId = playerId;
			this.Type = type;
			base.Invoke();
		}

		// Token: 0x060090A1 RID: 37025 RVA: 0x001D8CD7 File Offset: 0x001D6ED7
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PlayerId);
			writerStream.Write<RunddansMessagesEvent.EType>(this.Type);
		}

		// Token: 0x060090A2 RID: 37026 RVA: 0x001D8CF3 File Offset: 0x001D6EF3
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PlayerId = readerStream.ReadInt32();
			this.Type = readerStream.ReadEnum<RunddansMessagesEvent.EType>();
		}

		// Token: 0x060090A3 RID: 37027 RVA: 0x001D8D0F File Offset: 0x001D6F0F
		public override void Reset()
		{
			this.PlayerId = 0;
			this.Type = RunddansMessagesEvent.EType.NoRequiredItem;
		}

		// Token: 0x02002A7E RID: 10878
		public enum EType
		{
			// Token: 0x0400F16A RID: 61802
			NoRequiredItem,
			// Token: 0x0400F16B RID: 61803
			NonInteractive
		}
	}
}
