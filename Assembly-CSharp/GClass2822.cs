using System;
using EFT.NextObservedPlayer;

// Token: 0x0200170B RID: 5899
public class GClass2822 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600B9E5 RID: 47589 RVA: 0x001F28C7 File Offset: 0x001F0AC7
	public static GClass2822 CreateInstance()
	{
		return new GClass2822();
	}

	// Token: 0x17001DAF RID: 7599
	// (get) Token: 0x0600B9E6 RID: 47590 RVA: 0x001F28CE File Offset: 0x001F0ACE
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.MedEffectStatus;
		}
	}

	// Token: 0x0600B9E7 RID: 47591 RVA: 0x001F28D1 File Offset: 0x001F0AD1
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.EffectAdded);
		writer.WriteString(this.EffectID);
	}

	// Token: 0x0600B9E8 RID: 47592 RVA: 0x001F28EB File Offset: 0x001F0AEB
	public void Deserialize(EFTReaderClass reader)
	{
		this.EffectAdded = reader.ReadBool();
		this.EffectID = reader.ReadString();
	}

	// Token: 0x0600B9E9 RID: 47593 RVA: 0x001F2905 File Offset: 0x001F0B05
	public ICommandMessage CloneCommand()
	{
		GClass2822 command = GClass2902.GetCommand<GClass2822>(this.Type);
		command.EffectAdded = this.EffectAdded;
		command.EffectID = this.EffectID;
		return command;
	}

	// Token: 0x0600B9EA RID: 47594 RVA: 0x001F292A File Offset: 0x001F0B2A
	public void Dispose()
	{
		this.EffectAdded = false;
		this.EffectID = null;
	}

	// Token: 0x0400953E RID: 38206
	public bool EffectAdded;

	// Token: 0x0400953F RID: 38207
	public string EffectID;
}
