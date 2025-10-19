using System;
using EFT.NextObservedPlayer;

// Token: 0x02001750 RID: 5968
public class GClass2890 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600BBC6 RID: 48070 RVA: 0x001F4534 File Offset: 0x001F2734
	public static ICommandMessage CreateInstance()
	{
		return new GClass2890();
	}

	// Token: 0x17001DF5 RID: 7669
	// (get) Token: 0x0600BBC7 RID: 48071 RVA: 0x001F453B File Offset: 0x001F273B
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.UnderbarrelRangeValue;
		}
	}

	// Token: 0x0600BBC8 RID: 48072 RVA: 0x001F453F File Offset: 0x001F273F
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.RangeValue);
		writer.WriteInt(this.LastRangeValue);
	}

	// Token: 0x0600BBC9 RID: 48073 RVA: 0x001F4559 File Offset: 0x001F2759
	public void Deserialize(EFTReaderClass reader)
	{
		this.RangeValue = reader.ReadInt();
		this.LastRangeValue = reader.ReadInt();
	}

	// Token: 0x0600BBCA RID: 48074 RVA: 0x001F4573 File Offset: 0x001F2773
	public ICommandMessage CloneCommand()
	{
		GClass2890 command = GClass2902.GetCommand<GClass2890>(this.Type);
		command.RangeValue = this.RangeValue;
		command.LastRangeValue = this.LastRangeValue;
		return command;
	}

	// Token: 0x0600BBCB RID: 48075 RVA: 0x001F4598 File Offset: 0x001F2798
	public void Dispose()
	{
		this.RangeValue = 0;
		this.LastRangeValue = 0;
	}

	// Token: 0x04009634 RID: 38452
	public int RangeValue;

	// Token: 0x04009635 RID: 38453
	public int LastRangeValue;
}
