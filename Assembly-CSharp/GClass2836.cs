using System;
using EFT.NextObservedPlayer;

// Token: 0x02001719 RID: 5913
public class GClass2836 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600BA4A RID: 47690 RVA: 0x001F2EC5 File Offset: 0x001F10C5
	public static GClass2836 CreateInstance()
	{
		return new GClass2836();
	}

	// Token: 0x17001DBE RID: 7614
	// (get) Token: 0x0600BA4B RID: 47691 RVA: 0x001F2ECC File Offset: 0x001F10CC
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SkillParameters;
		}
	}

	// Token: 0x0600BA4C RID: 47692 RVA: 0x0052C284 File Offset: 0x0052A484
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteFloat(this.CovertMovementSpeed);
		writer.WriteFloat(this.CovertMovementLoud);
		writer.WriteFloat(this.CovertMovementSoundVolume);
		writer.WriteFloat(this.CovertMovementEquipment);
		writer.WriteFloat(this.BotSoundCoef);
		writer.WriteBool(this.HeavyVestNoBodyDamageDeflectChance);
		writer.WriteFloat(this.WeaponDurabilityLosOnShotReduce);
		writer.WriteFloat(this.DrawSound);
	}

	// Token: 0x0600BA4D RID: 47693 RVA: 0x0052C2F4 File Offset: 0x0052A4F4
	public void Deserialize(EFTReaderClass reader)
	{
		this.CovertMovementSpeed = reader.ReadFloat();
		this.CovertMovementLoud = reader.ReadFloat();
		this.CovertMovementSoundVolume = reader.ReadFloat();
		this.CovertMovementEquipment = reader.ReadFloat();
		this.BotSoundCoef = reader.ReadFloat();
		this.HeavyVestNoBodyDamageDeflectChance = reader.ReadBool();
		this.WeaponDurabilityLosOnShotReduce = reader.ReadFloat();
		this.DrawSound = reader.ReadFloat();
	}

	// Token: 0x0600BA4E RID: 47694 RVA: 0x0052C364 File Offset: 0x0052A564
	public ICommandMessage CloneCommand()
	{
		GClass2836 command = GClass2902.GetCommand<GClass2836>(this.Type);
		command.CovertMovementSpeed = this.CovertMovementSpeed;
		command.CovertMovementLoud = this.CovertMovementLoud;
		command.CovertMovementSoundVolume = this.CovertMovementSoundVolume;
		command.CovertMovementEquipment = this.CovertMovementEquipment;
		command.BotSoundCoef = this.BotSoundCoef;
		command.HeavyVestNoBodyDamageDeflectChance = this.HeavyVestNoBodyDamageDeflectChance;
		command.WeaponDurabilityLosOnShotReduce = this.WeaponDurabilityLosOnShotReduce;
		command.DrawSound = this.DrawSound;
		return command;
	}

	// Token: 0x0600BA4F RID: 47695 RVA: 0x0052C3DC File Offset: 0x0052A5DC
	public void Dispose()
	{
		this.CovertMovementSpeed = 0f;
		this.CovertMovementLoud = 0f;
		this.CovertMovementSoundVolume = 0f;
		this.CovertMovementEquipment = 0f;
		this.BotSoundCoef = 0f;
		this.HeavyVestNoBodyDamageDeflectChance = false;
		this.WeaponDurabilityLosOnShotReduce = 0f;
		this.DrawSound = 0f;
	}

	// Token: 0x04009573 RID: 38259
	public float CovertMovementSpeed;

	// Token: 0x04009574 RID: 38260
	public float CovertMovementLoud;

	// Token: 0x04009575 RID: 38261
	public float CovertMovementSoundVolume;

	// Token: 0x04009576 RID: 38262
	public float CovertMovementEquipment;

	// Token: 0x04009577 RID: 38263
	public float BotSoundCoef;

	// Token: 0x04009578 RID: 38264
	public bool HeavyVestNoBodyDamageDeflectChance;

	// Token: 0x04009579 RID: 38265
	public float WeaponDurabilityLosOnShotReduce;

	// Token: 0x0400957A RID: 38266
	public float DrawSound;
}
