using System;
using EFT.NextObservedPlayer;

// Token: 0x02001705 RID: 5893
public class GClass2816 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600B9B9 RID: 47545 RVA: 0x001F25B3 File Offset: 0x001F07B3
	public static GClass2816 CreateInstance()
	{
		return new GClass2816();
	}

	// Token: 0x17001DA8 RID: 7592
	// (get) Token: 0x0600B9BA RID: 47546 RVA: 0x001F25BA File Offset: 0x001F07BA
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.HealthStatus;
		}
	}

	// Token: 0x0600B9BB RID: 47547 RVA: 0x001F25BD File Offset: 0x001F07BD
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.isAlive);
		writer.WriteInt((int)this.HealthStatus);
	}

	// Token: 0x0600B9BC RID: 47548 RVA: 0x001F25D7 File Offset: 0x001F07D7
	public void Deserialize(EFTReaderClass reader)
	{
		this.isAlive = reader.ReadBool();
		this.HealthStatus = (ETagStatus)reader.ReadInt();
	}

	// Token: 0x0600B9BD RID: 47549 RVA: 0x001F25F1 File Offset: 0x001F07F1
	public ICommandMessage CloneCommand()
	{
		GClass2816 command = GClass2902.GetCommand<GClass2816>(this.Type);
		command.isAlive = this.isAlive;
		command.HealthStatus = this.HealthStatus;
		return command;
	}

	// Token: 0x0600B9BE RID: 47550 RVA: 0x001F2616 File Offset: 0x001F0816
	public void Dispose()
	{
		this.isAlive = false;
		this.HealthStatus = (ETagStatus)0;
	}

	// Token: 0x04009532 RID: 38194
	public bool isAlive;

	// Token: 0x04009533 RID: 38195
	public ETagStatus HealthStatus;
}
