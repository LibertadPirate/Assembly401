using System;
using CommonAssets.Scripts.Audio.RadioSystem;

namespace EFT.GlobalEvents.AudioEvents
{
	// Token: 0x02001BB2 RID: 7090
	public class BroadcastItemChangedEvent : SyncEventFromServer
	{
		// Token: 0x170024B8 RID: 9400
		// (get) Token: 0x0600D716 RID: 55062 RVA: 0x00206749 File Offset: 0x00204949
		// (set) Token: 0x0600D717 RID: 55063 RVA: 0x00206751 File Offset: 0x00204951
		public ERadioStation RadioStation { get; set; }

		// Token: 0x170024B9 RID: 9401
		// (get) Token: 0x0600D718 RID: 55064 RVA: 0x0020675A File Offset: 0x0020495A
		// (set) Token: 0x0600D719 RID: 55065 RVA: 0x00206762 File Offset: 0x00204962
		public int ClipIndex { get; set; }

		// Token: 0x170024BA RID: 9402
		// (get) Token: 0x0600D71A RID: 55066 RVA: 0x0020676B File Offset: 0x0020496B
		// (set) Token: 0x0600D71B RID: 55067 RVA: 0x00206773 File Offset: 0x00204973
		public EBroadcastItemType ItemType { get; set; }

		// Token: 0x170024BB RID: 9403
		// (get) Token: 0x0600D71C RID: 55068 RVA: 0x0020677C File Offset: 0x0020497C
		// (set) Token: 0x0600D71D RID: 55069 RVA: 0x00206784 File Offset: 0x00204984
		public float CrossfadeDuration { get; set; }

		// Token: 0x0600D71E RID: 55070 RVA: 0x0020678D File Offset: 0x0020498D
		public void Invoke(ERadioStation station, BroadcastItemData broadcastItemData, float crossfadeTime)
		{
			this.RadioStation = station;
			this.ClipIndex = broadcastItemData.clipIndex;
			this.ItemType = broadcastItemData.itemType;
			this.CrossfadeDuration = crossfadeTime;
			base.Invoke();
		}

		// Token: 0x0600D71F RID: 55071 RVA: 0x002067BB File Offset: 0x002049BB
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write((byte)this.RadioStation);
			writerStream.Write(this.ClipIndex);
			writerStream.Write((byte)this.ItemType);
			writerStream.Write(this.CrossfadeDuration);
		}

		// Token: 0x0600D720 RID: 55072 RVA: 0x002067F1 File Offset: 0x002049F1
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.RadioStation = (ERadioStation)readerStream.ReadByte();
			this.ClipIndex = readerStream.ReadInt32();
			this.ItemType = (EBroadcastItemType)readerStream.ReadByte();
			this.CrossfadeDuration = readerStream.ReadFloat();
		}

		// Token: 0x0600D721 RID: 55073 RVA: 0x00206827 File Offset: 0x00204A27
		public override void Reset()
		{
			this.ClipIndex = -1;
			this.ItemType = EBroadcastItemType.None;
			this.ItemType = EBroadcastItemType.None;
			this.CrossfadeDuration = 1f;
		}
	}
}
