using System;
using EFT;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;

// Token: 0x02001713 RID: 5907
public class GClass2830 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DB7 RID: 7607
	// (get) Token: 0x0600BA1D RID: 47645 RVA: 0x001F2C57 File Offset: 0x001F0E57
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SetHands;
		}
	}

	// Token: 0x0600BA1E RID: 47646 RVA: 0x001F2C5B File Offset: 0x001F0E5B
	public static ICommandMessage CreateInstance()
	{
		return new GClass2830();
	}

	// Token: 0x0600BA1F RID: 47647 RVA: 0x0052BEA0 File Offset: 0x0052A0A0
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.HandControllerType);
		writer.WriteBool(this.FastHide);
		writer.WriteBool(this.Armed);
		writer.WriteByte((byte)this.MalfunctionState);
		writer.WriteByte((byte)this.AmmoInChamber);
		writer.WriteFloat(this.DrawAnimationSpeedMultiplier);
		writer.WriteFloat(this.ReloadSpeed);
		writer.WriteBool(this.BipodActive);
		if (this.MalfunctionState != Weapon.EMalfunctionState.None)
		{
			writer.WriteString(this.MalfunctionedAmmo);
		}
		if (this.Item != null)
		{
			writer.WriteBool(true);
			writer.WriteEFTItemDescriptor(this.Item);
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600BA20 RID: 47648 RVA: 0x0052BF48 File Offset: 0x0052A148
	public void Deserialize(EFTReaderClass reader)
	{
		this.HandControllerType = (EHandsControllerType)reader.ReadByte();
		this.FastHide = reader.ReadBool();
		this.Armed = reader.ReadBool();
		this.MalfunctionState = (Weapon.EMalfunctionState)reader.ReadByte();
		this.AmmoInChamber = (int)reader.ReadByte();
		this.DrawAnimationSpeedMultiplier = reader.ReadFloat();
		this.ReloadSpeed = reader.ReadFloat();
		this.BipodActive = reader.ReadBool();
		if (this.MalfunctionState != Weapon.EMalfunctionState.None)
		{
			this.MalfunctionedAmmo = reader.ReadString();
		}
		if (reader.ReadBool())
		{
			this.Item = reader.ReadEFTItemDescriptor();
		}
	}

	// Token: 0x0600BA21 RID: 47649 RVA: 0x0052BFE0 File Offset: 0x0052A1E0
	public ICommandMessage CloneCommand()
	{
		GClass2830 command = GClass2902.GetCommand<GClass2830>(this.Type);
		command.HandControllerType = this.HandControllerType;
		command.Item = this.Item.Clone();
		command.FastHide = this.FastHide;
		command.Armed = this.Armed;
		command.MalfunctionState = this.MalfunctionState;
		command.MalfunctionedAmmo = this.MalfunctionedAmmo;
		command.AmmoInChamber = this.AmmoInChamber;
		command.DrawAnimationSpeedMultiplier = this.DrawAnimationSpeedMultiplier;
		command.ReloadSpeed = this.ReloadSpeed;
		command.BipodActive = this.BipodActive;
		return command;
	}

	// Token: 0x0600BA22 RID: 47650 RVA: 0x0052C078 File Offset: 0x0052A278
	public void Dispose()
	{
		this.HandControllerType = EHandsControllerType.None;
		this.Item = null;
		this.FastHide = false;
		this.Armed = false;
		this.MalfunctionState = Weapon.EMalfunctionState.None;
		this.MalfunctionedAmmo = null;
		this.AmmoInChamber = 0;
		this.DrawAnimationSpeedMultiplier = 0f;
		this.ReloadSpeed = 0f;
		this.BipodActive = false;
	}

	// Token: 0x0400955A RID: 38234
	public static GClass2830 EmptyHandsCommand = new GClass2830
	{
		HandControllerType = EHandsControllerType.Empty
	};

	// Token: 0x0400955B RID: 38235
	public EHandsControllerType HandControllerType;

	// Token: 0x0400955C RID: 38236
	[GAttribute30]
	public InventoryDescriptorClass Item;

	// Token: 0x0400955D RID: 38237
	public bool FastHide;

	// Token: 0x0400955E RID: 38238
	public Weapon.EMalfunctionState MalfunctionState;

	// Token: 0x0400955F RID: 38239
	public string MalfunctionedAmmo;

	// Token: 0x04009560 RID: 38240
	public bool Armed;

	// Token: 0x04009561 RID: 38241
	public int AmmoInChamber;

	// Token: 0x04009562 RID: 38242
	public float DrawAnimationSpeedMultiplier;

	// Token: 0x04009563 RID: 38243
	public float ReloadSpeed;

	// Token: 0x04009564 RID: 38244
	public bool BipodActive;
}
