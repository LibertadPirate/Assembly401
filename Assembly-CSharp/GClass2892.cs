using System;
using EFT.NextObservedPlayer;

// Token: 0x02001752 RID: 5970
public class GClass2892 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DF7 RID: 7671
	// (get) Token: 0x0600BBD4 RID: 48084 RVA: 0x001F4636 File Offset: 0x001F2836
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ZombieMeleeAttack;
		}
	}

	// Token: 0x0600BBD5 RID: 48085 RVA: 0x001F463A File Offset: 0x001F283A
	public static ICommandMessage CreateInstance()
	{
		return new GClass2892();
	}

	// Token: 0x0600BBD6 RID: 48086 RVA: 0x001F4641 File Offset: 0x001F2841
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte(this.AttackVariant);
	}

	// Token: 0x0600BBD7 RID: 48087 RVA: 0x001F464F File Offset: 0x001F284F
	public void Deserialize(EFTReaderClass reader)
	{
		this.AttackVariant = reader.ReadByte();
	}

	// Token: 0x0600BBD8 RID: 48088 RVA: 0x001F465D File Offset: 0x001F285D
	public ICommandMessage CloneCommand()
	{
		GClass2892 command = GClass2902.GetCommand<GClass2892>(this.Type);
		command.AttackVariant = this.AttackVariant;
		return command;
	}

	// Token: 0x0600BBD9 RID: 48089 RVA: 0x001F4676 File Offset: 0x001F2876
	public void Dispose()
	{
		this.AttackVariant = 0;
	}

	// Token: 0x04009638 RID: 38456
	public byte AttackVariant;
}
