using System;
using System.Runtime.CompilerServices;
using EFT.NextObservedPlayer;

// Token: 0x02001716 RID: 5910
public class GClass2833 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DBA RID: 7610
	// (get) Token: 0x0600BA33 RID: 47667 RVA: 0x001F2D06 File Offset: 0x001F0F06
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SetUnderRoofStatus;
		}
	}

	// Token: 0x17001DBB RID: 7611
	// (get) Token: 0x0600BA34 RID: 47668 RVA: 0x001F2D0A File Offset: 0x001F0F0A
	// (set) Token: 0x0600BA35 RID: 47669 RVA: 0x001F2D12 File Offset: 0x001F0F12
	public bool? IsUnderRoof { get; set; }

	// Token: 0x0600BA36 RID: 47670 RVA: 0x001F2D1B File Offset: 0x001F0F1B
	public static ICommandMessage CreateInstance()
	{
		return new GClass2833();
	}

	// Token: 0x0600BA37 RID: 47671 RVA: 0x0052C220 File Offset: 0x0052A420
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.IsUnderRoof != null);
		if (this.IsUnderRoof != null)
		{
			writer.WriteBool(this.IsUnderRoof.Value);
		}
	}

	// Token: 0x0600BA38 RID: 47672 RVA: 0x001F2D22 File Offset: 0x001F0F22
	public void Deserialize(EFTReaderClass reader)
	{
		if (reader.ReadBool())
		{
			this.IsUnderRoof = new bool?(reader.ReadBool());
		}
	}

	// Token: 0x0600BA39 RID: 47673 RVA: 0x001F2D3D File Offset: 0x001F0F3D
	public ICommandMessage CloneCommand()
	{
		GClass2833 command = GClass2902.GetCommand<GClass2833>(this.Type);
		command.IsUnderRoof = this.IsUnderRoof;
		return command;
	}

	// Token: 0x0600BA3A RID: 47674 RVA: 0x0052C268 File Offset: 0x0052A468
	public void Dispose()
	{
		this.IsUnderRoof = null;
	}

	// Token: 0x0400956D RID: 38253
	[CompilerGenerated]
	[NonSerialized]
	public bool? Nullable_0;
}
