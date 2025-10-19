using System;
using EFT.NextObservedPlayer;

// Token: 0x0200173D RID: 5949
public class GClass2871 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DE2 RID: 7650
	// (get) Token: 0x0600BB41 RID: 47937 RVA: 0x001F3D5D File Offset: 0x001F1F5D
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.MeleeAttack;
		}
	}

	// Token: 0x0600BB42 RID: 47938 RVA: 0x001F3D61 File Offset: 0x001F1F61
	public static ICommandMessage CreateInstance()
	{
		return new GClass2871();
	}

	// Token: 0x0600BB43 RID: 47939 RVA: 0x001F3D68 File Offset: 0x001F1F68
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.Fire);
		writer.WriteBool(this.AltFire);
		writer.WriteBool(this.QuickFire);
		writer.WriteFloat(this.MeleeAttackSpeed);
	}

	// Token: 0x0600BB44 RID: 47940 RVA: 0x001F3D9A File Offset: 0x001F1F9A
	public void Deserialize(EFTReaderClass reader)
	{
		this.Fire = reader.ReadBool();
		this.AltFire = reader.ReadBool();
		this.QuickFire = reader.ReadBool();
		this.MeleeAttackSpeed = reader.ReadFloat();
	}

	// Token: 0x0600BB45 RID: 47941 RVA: 0x001F3DCC File Offset: 0x001F1FCC
	public ICommandMessage CloneCommand()
	{
		GClass2871 command = GClass2902.GetCommand<GClass2871>(this.Type);
		command.Fire = this.Fire;
		command.AltFire = this.AltFire;
		command.QuickFire = this.QuickFire;
		command.MeleeAttackSpeed = this.MeleeAttackSpeed;
		return command;
	}

	// Token: 0x0600BB46 RID: 47942 RVA: 0x001F3E09 File Offset: 0x001F2009
	public void Dispose()
	{
		this.Fire = false;
		this.AltFire = false;
		this.QuickFire = false;
		this.MeleeAttackSpeed = 0f;
	}

	// Token: 0x040095D7 RID: 38359
	public bool Fire;

	// Token: 0x040095D8 RID: 38360
	public bool AltFire;

	// Token: 0x040095D9 RID: 38361
	public bool QuickFire;

	// Token: 0x040095DA RID: 38362
	public float MeleeAttackSpeed;

	// Token: 0x040095DB RID: 38363
	public Action ActionOnFireBullet;

	// Token: 0x040095DC RID: 38364
	public Action ActionOnFireEnd;
}
