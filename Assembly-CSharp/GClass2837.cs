using System;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x0200171A RID: 5914
public class GClass2837 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600BA51 RID: 47697 RVA: 0x001F2ED7 File Offset: 0x001F10D7
	public static GClass2837 CreateInstance()
	{
		return new GClass2837();
	}

	// Token: 0x17001DBF RID: 7615
	// (get) Token: 0x0600BA52 RID: 47698 RVA: 0x001F2EDE File Offset: 0x001F10DE
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SoundDamageInfo;
		}
	}

	// Token: 0x0600BA53 RID: 47699 RVA: 0x001F2EE2 File Offset: 0x001F10E2
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteFloat(this.Damage);
		writer.WriteInt((int)this.DamageType);
	}

	// Token: 0x0600BA54 RID: 47700 RVA: 0x001F2EFC File Offset: 0x001F10FC
	public void Deserialize(EFTReaderClass reader)
	{
		this.Damage = reader.ReadFloat();
		this.DamageType = (EDamageType)reader.ReadInt();
	}

	// Token: 0x0600BA55 RID: 47701 RVA: 0x001F2F16 File Offset: 0x001F1116
	public ICommandMessage CloneCommand()
	{
		GClass2837 command = GClass2902.GetCommand<GClass2837>(this.Type);
		command.Damage = this.Damage;
		command.DamageType = this.DamageType;
		return command;
	}

	// Token: 0x0600BA56 RID: 47702 RVA: 0x001F2F3B File Offset: 0x001F113B
	public void Dispose()
	{
		this.Damage = 0f;
		this.DamageType = (EDamageType)0;
	}

	// Token: 0x0400957B RID: 38267
	public float Damage;

	// Token: 0x0400957C RID: 38268
	public EDamageType DamageType;
}
