using System;
using EFT.GlobalEvents;

namespace EFT
{
	// Token: 0x02001092 RID: 4242
	public class KarmaNotificationEvent : SyncEventFromServer
	{
		// Token: 0x170013D7 RID: 5079
		// (get) Token: 0x060084A6 RID: 33958 RVA: 0x001D05A9 File Offset: 0x001CE7A9
		// (set) Token: 0x060084A7 RID: 33959 RVA: 0x001D05B1 File Offset: 0x001CE7B1
		public int PlayerId { get; set; }

		// Token: 0x170013D8 RID: 5080
		// (get) Token: 0x060084A8 RID: 33960 RVA: 0x001D05BA File Offset: 0x001CE7BA
		// (set) Token: 0x060084A9 RID: 33961 RVA: 0x001D05C2 File Offset: 0x001CE7C2
		public bool IsPositive { get; set; }

		// Token: 0x060084AA RID: 33962 RVA: 0x001D05CB File Offset: 0x001CE7CB
		public override void Reset()
		{
			this.PlayerId = 0;
			this.IsPositive = false;
		}

		// Token: 0x060084AB RID: 33963 RVA: 0x001D05DB File Offset: 0x001CE7DB
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PlayerId);
			writerStream.Write(this.IsPositive);
		}

		// Token: 0x060084AC RID: 33964 RVA: 0x001D05F7 File Offset: 0x001CE7F7
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PlayerId = readerStream.ReadInt32();
			this.IsPositive = readerStream.ReadBool();
		}

		// Token: 0x060084AD RID: 33965 RVA: 0x001D0613 File Offset: 0x001CE813
		public static void Invoke(int playerId, bool isPositive)
		{
			KarmaNotificationEvent karmaNotificationEvent = GlobalEventHandlerClass.Instance.CreateCommonEvent<KarmaNotificationEvent>();
			karmaNotificationEvent.PlayerId = playerId;
			karmaNotificationEvent.IsPositive = isPositive;
			karmaNotificationEvent.Invoke();
		}
	}
}
