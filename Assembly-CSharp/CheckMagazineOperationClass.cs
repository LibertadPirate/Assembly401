using System;
using Comfort.Common;
using EFT.InventoryLogic;

// Token: 0x02001B0B RID: 6923
public class CheckMagazineOperationClass : BaseInventoryOperationClass
{
	// Token: 0x0600D267 RID: 53863 RVA: 0x00202D59 File Offset: 0x00200F59
	public CheckMagazineOperationClass(ushort id, TraderControllerClass controller, bool checkStatus, int skill, Item item, IInventoryProfileInfo profile) : base(id, controller)
	{
		this.Item_0 = item;
		this.Bool_0 = checkStatus;
		this.Byte_0 = (byte)skill;
		this.IinventoryProfileInfo_0 = profile;
	}

	// Token: 0x0600D268 RID: 53864 RVA: 0x0056CB04 File Offset: 0x0056AD04
	public override void ExecuteInternal(Callback callback)
	{
		MagazineItemClass magazineItemClass = this.Item_0 as MagazineItemClass;
		if (magazineItemClass != null)
		{
			CheckMagazineOperationClass.CheckMagazine(this.TraderControllerClass, magazineItemClass, this.IinventoryProfileInfo_0, this.Bool_0, (int)this.Byte_0, true);
			callback.Succeed();
			return;
		}
		callback.Fail("Trying to check not a magazine: " + this.Item_0.ShortName.Localized(null));
	}

	// Token: 0x0600D269 RID: 53865 RVA: 0x0056CB68 File Offset: 0x0056AD68
	public static void CheckMagazine(TraderControllerClass controller, MagazineItemClass magazine, IInventoryProfileInfo profile, bool status, int skill, bool notify = true)
	{
		if (status)
		{
			if (!profile.IsCheckedMagazines(magazine.Id))
			{
				profile.CheckMagazines(magazine.Id, skill);
				if (notify)
				{
					controller.OnMagazineCheckCall();
				}
			}
			else if (skill > profile.CheckMagazinesValue(magazine.Id))
			{
				profile.CheckMagazines(magazine.Id, skill);
			}
		}
		else if (profile.IsCheckedMagazines(magazine.Id))
		{
			profile.UnCheckMagazines(magazine.Id);
		}
		if (magazine.CurrentAddress != null)
		{
			magazine.RaiseRefreshEvent(false, false);
		}
	}

	// Token: 0x0600D26A RID: 53866 RVA: 0x00202D83 File Offset: 0x00200F83
	public override BaseDescriptorClass ToDescriptor()
	{
		return new CheckMagazineDescriptorClass
		{
			Operation = this,
			ItemId = this.Item_0.Id,
			CheckStatus = this.Bool_0,
			SkillLevel = this.Byte_0
		};
	}

	// Token: 0x0600D26B RID: 53867 RVA: 0x00202DBF File Offset: 0x00200FBF
	public override void Dispose()
	{
	}

	// Token: 0x0600D26C RID: 53868 RVA: 0x00202DC1 File Offset: 0x00200FC1
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException23(this);
	}

	// Token: 0x0400A2D6 RID: 41686
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A2D7 RID: 41687
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A2D8 RID: 41688
	[NonSerialized]
	public byte Byte_0;

	// Token: 0x0400A2D9 RID: 41689
	[NonSerialized]
	public IInventoryProfileInfo IinventoryProfileInfo_0;
}
