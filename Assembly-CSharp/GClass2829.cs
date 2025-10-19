using System;
using EFT.NextObservedPlayer;

// Token: 0x02001712 RID: 5906
public class GClass2829 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DB6 RID: 7606
	// (get) Token: 0x0600BA16 RID: 47638 RVA: 0x001F2BD7 File Offset: 0x001F0DD7
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SetAnimationLayerWeight;
		}
	}

	// Token: 0x0600BA17 RID: 47639 RVA: 0x001F2BDB File Offset: 0x001F0DDB
	public static ICommandMessage CreateInstance()
	{
		return new GClass2829();
	}

	// Token: 0x0600BA18 RID: 47640 RVA: 0x001F2BE2 File Offset: 0x001F0DE2
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.LayerIndex);
		writer.WriteFloat(this.Weight);
	}

	// Token: 0x0600BA19 RID: 47641 RVA: 0x001F2BFC File Offset: 0x001F0DFC
	public void Deserialize(EFTReaderClass reader)
	{
		this.LayerIndex = reader.ReadInt();
		this.Weight = reader.ReadFloat();
	}

	// Token: 0x0600BA1A RID: 47642 RVA: 0x001F2C16 File Offset: 0x001F0E16
	public ICommandMessage CloneCommand()
	{
		GClass2829 command = GClass2902.GetCommand<GClass2829>(this.Type);
		command.LayerIndex = this.LayerIndex;
		command.Weight = this.Weight;
		return command;
	}

	// Token: 0x0600BA1B RID: 47643 RVA: 0x001F2C3B File Offset: 0x001F0E3B
	public void Dispose()
	{
		this.LayerIndex = 0;
		this.Weight = 0f;
	}

	// Token: 0x04009558 RID: 38232
	public int LayerIndex;

	// Token: 0x04009559 RID: 38233
	public float Weight;
}
