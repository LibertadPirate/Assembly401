using System;
using System.Runtime.CompilerServices;
using EFT.NextObservedPlayer;

// Token: 0x020016F6 RID: 5878
public class GClass2801 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001D94 RID: 7572
	// (get) Token: 0x0600B947 RID: 47431 RVA: 0x001F1DAA File Offset: 0x001EFFAA
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.BtrGoInInteraction;
		}
	}

	// Token: 0x0600B948 RID: 47432 RVA: 0x001F1DAE File Offset: 0x001EFFAE
	public static GClass2801 CreateInstance()
	{
		return new GClass2801();
	}

	// Token: 0x17001D95 RID: 7573
	// (get) Token: 0x0600B949 RID: 47433 RVA: 0x001F1DB5 File Offset: 0x001EFFB5
	// (set) Token: 0x0600B94A RID: 47434 RVA: 0x001F1DBD File Offset: 0x001EFFBD
	public byte BtrSideId { get; set; }

	// Token: 0x17001D96 RID: 7574
	// (get) Token: 0x0600B94B RID: 47435 RVA: 0x001F1DC6 File Offset: 0x001EFFC6
	// (set) Token: 0x0600B94C RID: 47436 RVA: 0x001F1DCE File Offset: 0x001EFFCE
	public byte BtrSlotId { get; set; }

	// Token: 0x17001D97 RID: 7575
	// (get) Token: 0x0600B94D RID: 47437 RVA: 0x001F1DD7 File Offset: 0x001EFFD7
	// (set) Token: 0x0600B94E RID: 47438 RVA: 0x001F1DDF File Offset: 0x001EFFDF
	public bool Fast { get; set; }

	// Token: 0x0600B94F RID: 47439 RVA: 0x001F1DE8 File Offset: 0x001EFFE8
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte(this.BtrSideId);
		writer.WriteByte(this.BtrSlotId);
		writer.WriteBool(this.Fast);
	}

	// Token: 0x0600B950 RID: 47440 RVA: 0x001F1E0E File Offset: 0x001F000E
	public void Deserialize(EFTReaderClass reader)
	{
		this.BtrSideId = reader.ReadByte();
		this.BtrSlotId = reader.ReadByte();
		this.Fast = reader.ReadBool();
	}

	// Token: 0x0600B951 RID: 47441 RVA: 0x001F1E34 File Offset: 0x001F0034
	public ICommandMessage CloneCommand()
	{
		GClass2801 command = GClass2902.GetCommand<GClass2801>(this.Type);
		command.BtrSideId = this.BtrSideId;
		command.BtrSlotId = this.BtrSlotId;
		command.Fast = this.Fast;
		return command;
	}

	// Token: 0x0600B952 RID: 47442 RVA: 0x001F1E65 File Offset: 0x001F0065
	public void Dispose()
	{
		this.BtrSideId = 0;
		this.BtrSlotId = 0;
		this.Fast = false;
	}

	// Token: 0x0400950D RID: 38157
	[CompilerGenerated]
	[NonSerialized]
	public byte Byte_0;

	// Token: 0x0400950E RID: 38158
	[CompilerGenerated]
	[NonSerialized]
	public byte Byte_1;

	// Token: 0x0400950F RID: 38159
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
