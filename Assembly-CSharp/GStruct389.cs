using System;

// Token: 0x02001806 RID: 6150
public struct GStruct389
{
	// Token: 0x0600C1C4 RID: 49604 RVA: 0x00540034 File Offset: 0x0053E234
	public bool Equals(GStruct389 other)
	{
		return this.Hash == other.Hash && this.PrimarySlotHash == other.PrimarySlotHash && this.PrimarySlotMagHash == other.PrimarySlotMagHash && this.PrimarySlotChamberHash == other.PrimarySlotChamberHash && this.SecondarySlotHash == other.SecondarySlotHash && this.SecondarySlotMagHash == other.SecondarySlotMagHash && this.SecondarySlotChamberHash == other.SecondarySlotChamberHash && this.PistolSlotHash == other.PistolSlotHash && this.PistolSlotMagHash == other.PistolSlotMagHash && this.PistolSlotChamberHash == other.PistolSlotChamberHash && this.VestSlotHash == other.VestSlotHash && this.BackpackSlotHash == other.BackpackSlotHash && this.SafeContainerSlotHash == other.SafeContainerSlotHash && this.PocketsSlotHash == other.PocketsSlotHash;
	}

	// Token: 0x0600C1C5 RID: 49605 RVA: 0x00540114 File Offset: 0x0053E314
	public override bool Equals(object obj)
	{
		if (obj is GStruct389)
		{
			GStruct389 other = (GStruct389)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x0600C1C6 RID: 49606 RVA: 0x0054013C File Offset: 0x0053E33C
	public override int GetHashCode()
	{
		return ((((((((((((this.Hash * 397 ^ this.PrimarySlotHash) * 397 ^ this.PrimarySlotMagHash) * 397 ^ this.PrimarySlotChamberHash) * 397 ^ this.SecondarySlotHash) * 397 ^ this.SecondarySlotMagHash) * 397 ^ this.SecondarySlotChamberHash) * 397 ^ this.PistolSlotHash) * 397 ^ this.PistolSlotMagHash) * 397 ^ this.PistolSlotChamberHash) * 397 ^ this.VestSlotHash) * 397 ^ this.BackpackSlotHash) * 397 ^ this.SafeContainerSlotHash) * 397 ^ this.PocketsSlotHash;
	}

	// Token: 0x0600C1C7 RID: 49607 RVA: 0x005401F8 File Offset: 0x0053E3F8
	public string GetMismatchedData(GStruct389 other)
	{
		string text = "";
		if (this.Hash != other.Hash)
		{
			text = string.Concat(new string[]
			{
				text,
				"Hash: ",
				this.Hash.ToString(),
				":",
				other.Hash.ToString()
			});
			if (this.PrimarySlotHash != other.PrimarySlotHash)
			{
				text = string.Concat(new string[]
				{
					text,
					" PrimarySlotHash[",
					this.PrimarySlotHash.ToString(),
					":",
					other.PrimarySlotHash.ToString(),
					"] "
				});
			}
			if (this.PrimarySlotMagHash != other.PrimarySlotMagHash)
			{
				text = string.Concat(new string[]
				{
					text,
					" PrimarySlotMagHash[",
					this.PrimarySlotMagHash.ToString(),
					":",
					other.PrimarySlotMagHash.ToString(),
					"] "
				});
			}
			if (this.PrimarySlotChamberHash != other.PrimarySlotChamberHash)
			{
				text = string.Concat(new string[]
				{
					text,
					" PrimarySlotChamberHash[",
					this.PrimarySlotChamberHash.ToString(),
					":",
					other.PrimarySlotChamberHash.ToString(),
					"] "
				});
			}
			if (this.SecondarySlotHash != other.SecondarySlotHash)
			{
				text = string.Concat(new string[]
				{
					text,
					" SecondarySlotHash[",
					this.SecondarySlotHash.ToString(),
					":",
					other.SecondarySlotHash.ToString(),
					"] "
				});
			}
			if (this.SecondarySlotMagHash != other.SecondarySlotMagHash)
			{
				text = string.Concat(new string[]
				{
					text,
					" SecondarySlotMagHash[",
					this.SecondarySlotMagHash.ToString(),
					":",
					other.SecondarySlotMagHash.ToString(),
					"] "
				});
			}
			if (this.SecondarySlotChamberHash != other.SecondarySlotChamberHash)
			{
				text = string.Concat(new string[]
				{
					text,
					" SecondarySlotChamberHash[",
					this.SecondarySlotChamberHash.ToString(),
					":",
					other.SecondarySlotChamberHash.ToString(),
					"] "
				});
			}
			if (this.PistolSlotHash != other.PistolSlotHash)
			{
				text = string.Concat(new string[]
				{
					text,
					" PistolSlotHash[",
					this.PistolSlotHash.ToString(),
					":",
					other.PistolSlotHash.ToString(),
					"] "
				});
			}
			if (this.PistolSlotMagHash != other.PistolSlotMagHash)
			{
				text = string.Concat(new string[]
				{
					text,
					" PistolSlotMagHash[",
					this.PistolSlotMagHash.ToString(),
					":",
					other.PistolSlotMagHash.ToString(),
					"] "
				});
			}
			if (this.PistolSlotChamberHash != other.PistolSlotChamberHash)
			{
				text = string.Concat(new string[]
				{
					text,
					" PistolSlotChamberHash[",
					this.PistolSlotChamberHash.ToString(),
					":",
					other.PistolSlotChamberHash.ToString(),
					"] "
				});
			}
			if (this.VestSlotHash != other.VestSlotHash)
			{
				text = string.Concat(new string[]
				{
					text,
					" VestSlotHash[",
					this.VestSlotHash.ToString(),
					":",
					other.VestSlotHash.ToString(),
					"] "
				});
			}
			if (this.BackpackSlotHash != other.BackpackSlotHash)
			{
				text = string.Concat(new string[]
				{
					text,
					" BackpackSlotHash[",
					this.BackpackSlotHash.ToString(),
					":",
					other.BackpackSlotHash.ToString(),
					"] "
				});
			}
			if (this.SafeContainerSlotHash != other.SafeContainerSlotHash)
			{
				text = string.Concat(new string[]
				{
					text,
					" SafeContainerSlotHash[",
					this.SafeContainerSlotHash.ToString(),
					":",
					other.SafeContainerSlotHash.ToString(),
					"] "
				});
			}
			if (this.PocketsSlotHash != other.PocketsSlotHash)
			{
				text = string.Concat(new string[]
				{
					text,
					" PocketsSlotHash[",
					this.PocketsSlotHash.ToString(),
					":",
					other.PocketsSlotHash.ToString(),
					"] "
				});
			}
			return text;
		}
		return "Hash " + this.Hash.ToString();
	}

	// Token: 0x040099B4 RID: 39348
	public int Hash;

	// Token: 0x040099B5 RID: 39349
	public int PrimarySlotHash;

	// Token: 0x040099B6 RID: 39350
	public int PrimarySlotMagHash;

	// Token: 0x040099B7 RID: 39351
	public int PrimarySlotChamberHash;

	// Token: 0x040099B8 RID: 39352
	public int SecondarySlotHash;

	// Token: 0x040099B9 RID: 39353
	public int SecondarySlotMagHash;

	// Token: 0x040099BA RID: 39354
	public int SecondarySlotChamberHash;

	// Token: 0x040099BB RID: 39355
	public int PistolSlotHash;

	// Token: 0x040099BC RID: 39356
	public int PistolSlotMagHash;

	// Token: 0x040099BD RID: 39357
	public int PistolSlotChamberHash;

	// Token: 0x040099BE RID: 39358
	public int VestSlotHash;

	// Token: 0x040099BF RID: 39359
	public int BackpackSlotHash;

	// Token: 0x040099C0 RID: 39360
	public int SafeContainerSlotHash;

	// Token: 0x040099C1 RID: 39361
	public int PocketsSlotHash;
}
