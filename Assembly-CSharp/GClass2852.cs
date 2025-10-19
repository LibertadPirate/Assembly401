using System;
using EFT.NextObservedPlayer;

// Token: 0x0200172A RID: 5930
public class GClass2852 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DCF RID: 7631
	// (get) Token: 0x0600BABC RID: 47804 RVA: 0x001F3518 File Offset: 0x001F1718
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ZombieSetTurnDelta;
		}
	}

	// Token: 0x0600BABD RID: 47805 RVA: 0x001F351C File Offset: 0x001F171C
	public static ICommandMessage CreateInstance()
	{
		return new GClass2852();
	}

	// Token: 0x0600BABE RID: 47806 RVA: 0x001F3523 File Offset: 0x001F1723
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteFloat(this.TurnDeltaAngle);
	}

	// Token: 0x0600BABF RID: 47807 RVA: 0x001F3531 File Offset: 0x001F1731
	public void Deserialize(EFTReaderClass reader)
	{
		this.TurnDeltaAngle = reader.ReadFloat();
	}

	// Token: 0x0600BAC0 RID: 47808 RVA: 0x001F353F File Offset: 0x001F173F
	public void Dispose()
	{
		this.TurnDeltaAngle = 0f;
	}

	// Token: 0x0600BAC1 RID: 47809 RVA: 0x001F354C File Offset: 0x001F174C
	public ICommandMessage CloneCommand()
	{
		GClass2852 command = GClass2902.GetCommand<GClass2852>(this.Type);
		command.TurnDeltaAngle = this.TurnDeltaAngle;
		return command;
	}

	// Token: 0x040095A3 RID: 38307
	public float TurnDeltaAngle;
}
