using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Comfort.Common;

namespace EFT.InventoryLogic
{
	// Token: 0x020018C0 RID: 6336
	public class DogtagComponent : GClass3379
	{
		// Token: 0x0600C60E RID: 50702 RVA: 0x0054E230 File Offset: 0x0054C430
		public DogtagComponent(Item item) : base(item)
		{
			List<ItemAttributeClass> attributes = this.Item.Attributes;
			ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.Nickname);
			itemAttributeClass.Name = EItemAttributeId.Nickname.GetName();
			itemAttributeClass.StringValue = new Func<string>(this.method_0);
			itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(DogtagComponent.Class2288.class2288_0.method_0);
			attributes.Add(itemAttributeClass);
			List<ItemAttributeClass> attributes2 = this.Item.Attributes;
			ItemAttributeClass itemAttributeClass2 = new ItemAttributeClass(EItemAttributeId.Side);
			itemAttributeClass2.Name = EItemAttributeId.Side.GetName();
			itemAttributeClass2.StringValue = new Func<string>(this.method_1);
			itemAttributeClass2.DisplayType = new Func<EItemAttributeDisplayType>(DogtagComponent.Class2288.class2288_0.method_1);
			attributes2.Add(itemAttributeClass2);
			List<ItemAttributeClass> attributes3 = this.Item.Attributes;
			ItemAttributeClass itemAttributeClass3 = new ItemAttributeClass(EItemAttributeId.Level);
			itemAttributeClass3.Name = EItemAttributeId.Level.GetName();
			itemAttributeClass3.StringValue = new Func<string>(this.method_2);
			itemAttributeClass3.DisplayType = new Func<EItemAttributeDisplayType>(DogtagComponent.Class2288.class2288_0.method_2);
			attributes3.Add(itemAttributeClass3);
			List<ItemAttributeClass> attributes4 = this.Item.Attributes;
			ItemAttributeClass itemAttributeClass4 = new ItemAttributeClass(EItemAttributeId.DeathTime);
			itemAttributeClass4.Name = EItemAttributeId.DeathTime.GetName();
			itemAttributeClass4.StringValue = new Func<string>(this.method_3);
			itemAttributeClass4.DisplayType = new Func<EItemAttributeDisplayType>(DogtagComponent.Class2288.class2288_0.method_3);
			attributes4.Add(itemAttributeClass4);
			List<ItemAttributeClass> attributes5 = this.Item.Attributes;
			ItemAttributeClass itemAttributeClass5 = new ItemAttributeClass(EItemAttributeId.Status);
			itemAttributeClass5.Name = EItemAttributeId.Status.GetName();
			itemAttributeClass5.StringValue = new Func<string>(this.method_4);
			itemAttributeClass5.DisplayType = new Func<EItemAttributeDisplayType>(DogtagComponent.Class2288.class2288_0.method_4);
			attributes5.Add(itemAttributeClass5);
			List<ItemAttributeClass> attributes6 = this.Item.Attributes;
			ItemAttributeClass itemAttributeClass6 = new ItemAttributeClass(EItemAttributeId.Weapon);
			itemAttributeClass6.Name = EItemAttributeId.Weapon.GetName();
			itemAttributeClass6.StringValue = new Func<string>(this.method_5);
			itemAttributeClass6.DisplayType = new Func<EItemAttributeDisplayType>(DogtagComponent.Class2288.class2288_0.method_5);
			attributes6.Add(itemAttributeClass6);
		}

		// Token: 0x0600C60F RID: 50703 RVA: 0x001FAD2E File Offset: 0x001F8F2E
		[CompilerGenerated]
		public string method_0()
		{
			return this.Nickname;
		}

		// Token: 0x0600C610 RID: 50704 RVA: 0x001FAD36 File Offset: 0x001F8F36
		[CompilerGenerated]
		public string method_1()
		{
			return this.Side.ToString().Localized(null).ToUpper();
		}

		// Token: 0x0600C611 RID: 50705 RVA: 0x001FAD54 File Offset: 0x001F8F54
		[CompilerGenerated]
		public string method_2()
		{
			return this.Level.ToString();
		}

		// Token: 0x0600C612 RID: 50706 RVA: 0x001FAD61 File Offset: 0x001F8F61
		[CompilerGenerated]
		public string method_3()
		{
			return this.Time.ToString(CultureInfo.CurrentCulture);
		}

		// Token: 0x0600C613 RID: 50707 RVA: 0x0054E4DC File Offset: 0x0054C6DC
		[CompilerGenerated]
		public string method_4()
		{
			string correctedProfileNickname = Singleton<SharedGameSettingsClass>.Instance.Game.Controller.GetCorrectedProfileNickname(this.KillerProfileId, this.KillerName);
			if (this.KillerProfileId == "66f3fad50ec64d74847d049d")
			{
				return this.Status.Localized(null) + correctedProfileNickname.Localized(null);
			}
			return this.Status.Localized(null) + correctedProfileNickname.Transliterate();
		}

		// Token: 0x0600C614 RID: 50708 RVA: 0x001FAD73 File Offset: 0x001F8F73
		[CompilerGenerated]
		public string method_5()
		{
			return this.WeaponName.Localized(null);
		}

		// Token: 0x04009BF7 RID: 39927
		public const string BearDogtagsTemplate = "59f32bb586f774757e1e8442";

		// Token: 0x04009BF8 RID: 39928
		public const string UsecDogtagsTemplate = "59f32c3b86f77472a31742f0";

		// Token: 0x04009BF9 RID: 39929
		public string GroupId;

		// Token: 0x04009BFA RID: 39930
		[GAttribute25]
		public string AccountId = "";

		// Token: 0x04009BFB RID: 39931
		[GAttribute25]
		public string ProfileId = "";

		// Token: 0x04009BFC RID: 39932
		[GAttribute25]
		public string Nickname = "";

		// Token: 0x04009BFD RID: 39933
		[GAttribute25]
		public EPlayerSide Side;

		// Token: 0x04009BFE RID: 39934
		[GAttribute25]
		public int Level;

		// Token: 0x04009BFF RID: 39935
		[GAttribute25]
		public DateTime Time;

		// Token: 0x04009C00 RID: 39936
		[GAttribute25]
		public string Status = "";

		// Token: 0x04009C01 RID: 39937
		[GAttribute25]
		public string KillerAccountId = "";

		// Token: 0x04009C02 RID: 39938
		[GAttribute25]
		public string KillerProfileId = "";

		// Token: 0x04009C03 RID: 39939
		[GAttribute25]
		public string KillerName = "";

		// Token: 0x04009C04 RID: 39940
		[GAttribute25]
		public string WeaponName = "";

		// Token: 0x04009C05 RID: 39941
		[GAttribute25]
		public bool CarriedByGroupMember;

		// Token: 0x020030DE RID: 12510
		[CompilerGenerated]
		[Serializable]
		public class Class2288
		{
			// Token: 0x06013E03 RID: 81411 RVA: 0x0024FD55 File Offset: 0x0024DF55
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E04 RID: 81412 RVA: 0x0024FD58 File Offset: 0x0024DF58
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E05 RID: 81413 RVA: 0x0024FD5B File Offset: 0x0024DF5B
			public EItemAttributeDisplayType method_2()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E06 RID: 81414 RVA: 0x0024FD5E File Offset: 0x0024DF5E
			public EItemAttributeDisplayType method_3()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E07 RID: 81415 RVA: 0x0024FD61 File Offset: 0x0024DF61
			public EItemAttributeDisplayType method_4()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E08 RID: 81416 RVA: 0x0024FD64 File Offset: 0x0024DF64
			public EItemAttributeDisplayType method_5()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x04010955 RID: 67925
			public static readonly DogtagComponent.Class2288 class2288_0 = new DogtagComponent.Class2288();

			// Token: 0x04010956 RID: 67926
			public static Func<EItemAttributeDisplayType> func_0;

			// Token: 0x04010957 RID: 67927
			public static Func<EItemAttributeDisplayType> func_1;

			// Token: 0x04010958 RID: 67928
			public static Func<EItemAttributeDisplayType> func_2;

			// Token: 0x04010959 RID: 67929
			public static Func<EItemAttributeDisplayType> func_3;

			// Token: 0x0401095A RID: 67930
			public static Func<EItemAttributeDisplayType> func_4;

			// Token: 0x0401095B RID: 67931
			public static Func<EItemAttributeDisplayType> func_5;
		}
	}
}
