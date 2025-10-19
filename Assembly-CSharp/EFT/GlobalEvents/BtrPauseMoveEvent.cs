using System;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B85 RID: 7045
	public class BtrPauseMoveEvent : SyncEventFromServer
	{
		// Token: 0x17002482 RID: 9346
		// (get) Token: 0x0600D628 RID: 54824 RVA: 0x00205BFA File Offset: 0x00203DFA
		// (set) Token: 0x0600D629 RID: 54825 RVA: 0x00205C02 File Offset: 0x00203E02
		public bool PauseOn { get; set; }

		// Token: 0x0600D62A RID: 54826 RVA: 0x00205C0B File Offset: 0x00203E0B
		public void Invoke(bool pauseOn)
		{
			this.PauseOn = pauseOn;
			base.Invoke();
		}

		// Token: 0x0600D62B RID: 54827 RVA: 0x00205C1A File Offset: 0x00203E1A
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PauseOn);
		}

		// Token: 0x0600D62C RID: 54828 RVA: 0x00205C29 File Offset: 0x00203E29
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PauseOn = readerStream.ReadBool();
		}

		// Token: 0x0600D62D RID: 54829 RVA: 0x00205C38 File Offset: 0x00203E38
		public override void Reset()
		{
			this.PauseOn = false;
		}
	}
}
