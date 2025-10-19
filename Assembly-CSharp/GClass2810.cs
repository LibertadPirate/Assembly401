using System;
using EFT.NextObservedPlayer;

// Token: 0x020016FF RID: 5887
public class GClass2810 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600B98E RID: 47502 RVA: 0x001F2263 File Offset: 0x001F0463
	public static GClass2810 CreateInstance()
	{
		return new GClass2810();
	}

	// Token: 0x17001DA2 RID: 7586
	// (get) Token: 0x0600B98F RID: 47503 RVA: 0x001F226A File Offset: 0x001F046A
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.EffectOnPlayer;
		}
	}

	// Token: 0x0600B990 RID: 47504 RVA: 0x001F226E File Offset: 0x001F046E
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.ChangedEffectType);
		writer.WriteBool(this.IsActive);
	}

	// Token: 0x0600B991 RID: 47505 RVA: 0x001F2289 File Offset: 0x001F0489
	public void Deserialize(EFTReaderClass reader)
	{
		this.ChangedEffectType = (GClass2810.EHealthEffectType)reader.ReadByte();
		this.IsActive = reader.ReadBool();
	}

	// Token: 0x0600B992 RID: 47506 RVA: 0x001F22A3 File Offset: 0x001F04A3
	public static bool GetEffectTypeForChange(out GClass2810.EHealthEffectType effectType, IEffect healthEffect)
	{
		effectType = GClass2810.EHealthEffectType.None;
		if (!(healthEffect is GInterface340))
		{
			if (healthEffect is GInterface342)
			{
				effectType = GClass2810.EHealthEffectType.Fracture;
			}
		}
		else
		{
			effectType = GClass2810.EHealthEffectType.HeavyBleeding;
		}
		return effectType > GClass2810.EHealthEffectType.None;
	}

	// Token: 0x0600B993 RID: 47507 RVA: 0x001F22C5 File Offset: 0x001F04C5
	public ICommandMessage CloneCommand()
	{
		GClass2810 command = GClass2902.GetCommand<GClass2810>(this.Type);
		command.ChangedEffectType = this.ChangedEffectType;
		command.IsActive = this.IsActive;
		return command;
	}

	// Token: 0x0600B994 RID: 47508 RVA: 0x001F22EA File Offset: 0x001F04EA
	public void Dispose()
	{
		this.ChangedEffectType = GClass2810.EHealthEffectType.None;
		this.IsActive = false;
	}

	// Token: 0x04009525 RID: 38181
	public GClass2810.EHealthEffectType ChangedEffectType;

	// Token: 0x04009526 RID: 38182
	public bool IsActive;

	// Token: 0x02002F4B RID: 12107
	public enum EHealthEffectType
	{
		// Token: 0x040104FB RID: 66811
		None,
		// Token: 0x040104FC RID: 66812
		HeavyBleeding,
		// Token: 0x040104FD RID: 66813
		Fracture
	}
}
