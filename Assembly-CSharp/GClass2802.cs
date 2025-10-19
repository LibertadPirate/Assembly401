using System;
using System.Runtime.CompilerServices;
using EFT.NextObservedPlayer;

// Token: 0x020016F7 RID: 5879
public class GClass2802 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001D98 RID: 7576
	// (get) Token: 0x0600B954 RID: 47444 RVA: 0x001F1E84 File Offset: 0x001F0084
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.BtrGoOutInteraction;
		}
	}

	// Token: 0x0600B955 RID: 47445 RVA: 0x001F1E88 File Offset: 0x001F0088
	public static GClass2802 CreateInstance()
	{
		return new GClass2802();
	}

	// Token: 0x17001D99 RID: 7577
	// (get) Token: 0x0600B956 RID: 47446 RVA: 0x001F1E8F File Offset: 0x001F008F
	// (set) Token: 0x0600B957 RID: 47447 RVA: 0x001F1E97 File Offset: 0x001F0097
	public byte BtrSideId { get; set; }

	// Token: 0x17001D9A RID: 7578
	// (get) Token: 0x0600B958 RID: 47448 RVA: 0x001F1EA0 File Offset: 0x001F00A0
	// (set) Token: 0x0600B959 RID: 47449 RVA: 0x001F1EA8 File Offset: 0x001F00A8
	public byte BtrSlotId { get; set; }

	// Token: 0x17001D9B RID: 7579
	// (get) Token: 0x0600B95A RID: 47450 RVA: 0x001F1EB1 File Offset: 0x001F00B1
	// (set) Token: 0x0600B95B RID: 47451 RVA: 0x001F1EB9 File Offset: 0x001F00B9
	public bool Fast { get; set; }

	// Token: 0x0600B95C RID: 47452 RVA: 0x001F1EC2 File Offset: 0x001F00C2
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte(this.BtrSideId);
		writer.WriteByte(this.BtrSlotId);
		writer.WriteBool(this.Fast);
	}

	// Token: 0x0600B95D RID: 47453 RVA: 0x001F1EE8 File Offset: 0x001F00E8
	public void Deserialize(EFTReaderClass reader)
	{
		this.BtrSideId = reader.ReadByte();
		this.BtrSlotId = reader.ReadByte();
		this.Fast = reader.ReadBool();
	}

	// Token: 0x0600B95E RID: 47454 RVA: 0x001F1F0E File Offset: 0x001F010E
	public ICommandMessage CloneCommand()
	{
		GClass2802 command = GClass2902.GetCommand<GClass2802>(this.Type);
		command.BtrSideId = this.BtrSideId;
		command.BtrSlotId = this.BtrSlotId;
		command.Fast = this.Fast;
		return command;
	}

	// Token: 0x0600B95F RID: 47455 RVA: 0x001F1F3F File Offset: 0x001F013F
	public void Dispose()
	{
		this.BtrSideId = 0;
		this.BtrSlotId = 0;
		this.Fast = false;
	}

	// Token: 0x04009510 RID: 38160
	[CompilerGenerated]
	[NonSerialized]
	public byte Byte_0;

	// Token: 0x04009511 RID: 38161
	[CompilerGenerated]
	[NonSerialized]
	public byte Byte_1;

	// Token: 0x04009512 RID: 38162
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
