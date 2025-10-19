using System;
using EFT.NextObservedPlayer;

// Token: 0x02001728 RID: 5928
public class GClass2850 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DCD RID: 7629
	// (get) Token: 0x0600BAAE RID: 47790 RVA: 0x001F349D File Offset: 0x001F169D
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ZombieAlert;
		}
	}

	// Token: 0x0600BAAF RID: 47791 RVA: 0x001F34A1 File Offset: 0x001F16A1
	public static ICommandMessage CreateInstance()
	{
		return new GClass2850();
	}

	// Token: 0x0600BAB0 RID: 47792 RVA: 0x001F34A8 File Offset: 0x001F16A8
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteFloat(this.AlertFactor);
	}

	// Token: 0x0600BAB1 RID: 47793 RVA: 0x001F34B6 File Offset: 0x001F16B6
	public void Deserialize(EFTReaderClass reader)
	{
		this.AlertFactor = reader.ReadFloat();
	}

	// Token: 0x0600BAB2 RID: 47794 RVA: 0x001F34C4 File Offset: 0x001F16C4
	public void Dispose()
	{
		this.AlertFactor = 0f;
	}

	// Token: 0x0600BAB3 RID: 47795 RVA: 0x001F34D1 File Offset: 0x001F16D1
	public ICommandMessage CloneCommand()
	{
		GClass2850 command = GClass2902.GetCommand<GClass2850>(this.Type);
		command.AlertFactor = this.AlertFactor;
		return command;
	}

	// Token: 0x040095A2 RID: 38306
	public float AlertFactor;
}
